using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace YuuSaku.Text
{
    /// <summary>
    /// A helper that advances through a target by SIMD the way <c>AdvanceToAny</c> does, and reports which of the search value candidates matched at the position via <see cref="TryAdvanceToAny(in Span{Byte})"/>.<br/>
    /// SIMD で Span を AdvanceToAny するヘルパー。どの検索値の候補に一致したかを <see cref="TryAdvanceToAny(in Span{Byte})"/> で返すことができる。
    /// </summary>
    internal unsafe ref struct SpanAdvanceToAnyHelper
    {
        private const int ShuffleThreshold = 3;
#if DEBUG
        internal bool is256Supported = Vector256.IsHardwareAccelerated;
        internal bool is512Supported = Vector512.IsHardwareAccelerated;
#else
        private static readonly bool is256Supported = Vector256.IsHardwareAccelerated;
        private static readonly bool is512Supported = Vector512.IsHardwareAccelerated;
#endif
        private readonly int _searchValueChunkCount;
        private readonly ReadOnlySpan<byte> _searchValues;
        private ref Vector512<byte> _matchedFlags;
        private readonly int _targetLength;
        private ReadOnlySpan<byte> _remainingTargetChunk;
        private ReadOnlySpan<byte> _remainingTargetBeforeChunk;
        private int _indexWithinTargetChunk;
        private int _consumedBeforeChunkLoad;
        private int _consumedThroughChunks;
        private int _consumed;
        private ulong _matchedPositions;

        private readonly bool _isEnableShuffle;
        private readonly ref Vector128<byte> _highNibbleTable;
        private readonly ref Vector128<byte> _lowNibbleTable;

        /// <summary>
        /// Current index. <br/>
        /// 現在のインデックス。
        /// </summary>
        public readonly int Position => _consumed;

        /// <summary>
        /// Gets the number of bytes of the target consumed so far, i.e. the index the next byte is read from. <br/>
        /// これまでに消費したターゲットのバイト数。次に読み込まれるバイトのインデックス。
        /// </summary>
        public readonly int Consumed => _consumed;

        /// <summary>
        /// Gets the number of bytes of the target that have not been consumed yet. <br/>
        /// まだ消費していないターゲットのバイト数。
        /// </summary>
        public readonly int Remaining => _targetLength - _consumed;

        /// <summary>
        /// Gets the total length, in bytes, of the target being scanned. <br/>
        /// 走査対象のターゲットの合計バイト数。
        /// </summary>
        public readonly int Length => _targetLength;

        /// <summary>
        /// Initializes a new instance of the <see cref="SpanAdvanceToAnyHelper"/> struct, which scans <paramref name="targetBytes"/> for any of <paramref name="searchValues"/> using <paramref name="workMemory"/> as scratch space.<br/>
        /// <paramref name="workMemory"/> を作業メモリとして、<paramref name="targetBytes"/> の中に <paramref name="searchValues"/> のいずれかが含まれる位置を SIMD で探索するインスタンスを初期化する。
        /// </summary>
        /// <param name="targetBytes">The bytes to search through. <br/>
        /// 探索対象のバイト列。</param>
        /// <param name="searchValues">The candidate bytes to look for. Every group of eight values is handled as one chunk. <br/>
        /// 探索する候補のバイト値。8 個ごとに 1 チャンクとして処理される。</param>
        /// <param name="workMemory">The scratch buffer, which must be at least as long as the value returned by <see cref="GetWorkMemoryLength(in ReadOnlySpan{Byte})"/>. <br/>
        /// 作業用バッファ。<see cref="GetWorkMemoryLength(in ReadOnlySpan{Byte})"/> が返す長さ以上が必要。</param>
        [SkipLocalsInit]
        public SpanAdvanceToAnyHelper(scoped in ReadOnlySpan<byte> targetBytes, scoped in ReadOnlySpan<byte> searchValues, scoped in Span<byte> workMemory)
        {
            var chunkCount = (searchValues.Length + 7) >> 3;
            var sizeVector = sizeof(Vector512<byte>);
            int alignment = sizeVector - (int)(((nint)Unsafe.AsPointer(ref workMemory[0]) + sizeVector) & (sizeVector - 1));

            _searchValueChunkCount = chunkCount;
            _searchValues = searchValues;
            _matchedFlags = ref Unsafe.As<byte, Vector512<byte>>(ref workMemory[alignment]);

            _targetLength = targetBytes.Length;
            _remainingTargetChunk = targetBytes;
            _remainingTargetBeforeChunk = targetBytes;
            _indexWithinTargetChunk = 0;
            _consumedBeforeChunkLoad = 0;
            _consumedThroughChunks = 0;
            _consumed = 0;
            _matchedPositions = 0;

            _isEnableShuffle = false;
            _highNibbleTable = ref Unsafe.NullRef<Vector128<byte>>();
            _lowNibbleTable = ref Unsafe.NullRef<Vector128<byte>>();

            if (searchValues.Length >= ShuffleThreshold)
            {
                _isEnableShuffle = true;
                _highNibbleTable = ref Unsafe.As<byte, Vector128<byte>>(ref workMemory[alignment + sizeVector * chunkCount]);
                _lowNibbleTable = ref Unsafe.As<byte, Vector128<byte>>(ref workMemory[alignment + sizeVector * chunkCount + sizeof(Vector128<byte>) * chunkCount]);

                var tableSpan = stackalloc byte[32];
                var highTableSpan = &tableSpan[0];
                var lowTableSpan = &tableSpan[16];

                for (int chunkIndex = 0; chunkIndex < chunkCount; chunkIndex++)
                {
                    var remainingCount = Math.Min(8, searchValues.Length - chunkIndex * 8);
                    var values = searchValues.Slice(chunkIndex * 8, remainingCount);

                    Unsafe.InitBlock(tableSpan, 0, 32);
                    byte flag = 1;
                    for (int i = 0; i < remainingCount; i++)
                    {
                        highTableSpan[(values[i] & 0xF0) >> 4] |= flag;
                        lowTableSpan[values[i] & 0x0F] |= flag;
                        flag <<= 1;
                    }

                    Unsafe.Add(ref _highNibbleTable, chunkIndex) = Vector128.LoadUnsafe(in highTableSpan[0]);
                    Unsafe.Add(ref _lowNibbleTable, chunkIndex) = Vector128.LoadUnsafe(in lowTableSpan[0]);
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpanAdvanceToAnyHelper"/> struct, which scans <paramref name="targetBytes"/> for any of <paramref name="searchValues"/> using <paramref name="workMemory"/> as scratch space.<br/>
        /// <paramref name="workMemory"/> を作業メモリとして、<paramref name="targetBytes"/> の中に <paramref name="searchValues"/> のいずれかが含まれる位置を SIMD で探索するインスタンスを初期化する。
        /// </summary>
        /// <param name="targetBytes">The bytes to search through. <br/>
        /// 探索対象のバイト列。</param>
        /// <param name="searchValues">The candidate bytes to look for. Every group of eight values is handled as one chunk. <br/>
        /// 探索する候補のバイト値。8 個ごとに 1 チャンクとして処理される。</param>
        /// <param name="workMemory">The scratch buffer, which must be at least as long as the value returned by <see cref="GetWorkMemoryLength(in ReadOnlySpan{Byte})"/>. <br/>
        /// 作業用バッファ。<see cref="GetWorkMemoryLength(in ReadOnlySpan{Byte})"/> が返す長さ以上が必要。</param>
        [SkipLocalsInit]
        public SpanAdvanceToAnyHelper(scoped in ReadOnlySpan<byte> targetBytes, Utf8SearchValues searchValues, scoped in Span<byte> workMemory)
        {
            _searchValues = searchValues.StartBytes;

            var chunkCount = (_searchValues.Length + 7) >> 3;
            var sizeVector = sizeof(Vector512<byte>);
            int alignment = sizeVector - (int)(((nint)Unsafe.AsPointer(ref workMemory[0]) + sizeVector) & (sizeVector - 1));

            _searchValueChunkCount = chunkCount;
            _matchedFlags = ref Unsafe.As<byte, Vector512<byte>>(ref workMemory[alignment]);

            _targetLength = targetBytes.Length;
            _remainingTargetChunk = targetBytes;
            _remainingTargetBeforeChunk = targetBytes;
            _indexWithinTargetChunk = 0;
            _consumedBeforeChunkLoad = 0;
            _consumedThroughChunks = 0;
            _consumed = 0;
            _matchedPositions = 0;

            _isEnableShuffle = false;
            _highNibbleTable = ref Unsafe.AsRef(in searchValues.HighNibbleTable[0]);
            _lowNibbleTable = ref Unsafe.AsRef(in searchValues.LowNibbleTable[0]);

            if (_searchValues.Length >= ShuffleThreshold)
            {
                _isEnableShuffle = true;
            }
        }

        /// <summary>
        /// Returns the minimum size, in bytes, of the work memory required by the <see cref="SpanAdvanceToAnyHelper(in ReadOnlySpan{Byte}, in ReadOnlySpan{Byte}, in Span{Byte})"/> constructor: one <see cref="Vector512{Byte}"/> per group of eight search values plus one extra <see cref="Vector512{Byte}"/> for alignment. When there are at least three search values, two <see cref="Vector128{Byte}"/> nibble tables per group of eight search values are added on top.<br/>
        /// <see cref="SpanAdvanceToAnyHelper(in ReadOnlySpan{Byte}, in ReadOnlySpan{Byte}, in Span{Byte})"/> コンストラクタが必要とする作業メモリの最小サイズ（バイト数）を返す。検索値 8 個ごとに 1 つの <see cref="Vector512{Byte}"/> と、アライメント用に追加の 1 つの <see cref="Vector512{Byte}"/> を確保した長さになる。検索値が 3 個以上の場合は、さらに検索値 8 個ごとに High/Low 2 つの <see cref="Vector128{Byte}"/> ニブルテーブルが加算される。
        /// </summary>
        /// <param name="searchValues">The candidate bytes to look for. <br/>
        /// 探索する候補のバイト値。</param>
        /// <returns>The required work memory length in bytes. <br/>
        /// 必要な作業メモリのバイト数。</returns>
        public static int GetWorkMemoryLength(scoped in ReadOnlySpan<byte> searchValues)
        {
            int nibbleTableLength = 0;
            var chunkCount = checked(searchValues.Length + 7) >> 3;

            if (searchValues.Length >= ShuffleThreshold)
            {
                nibbleTableLength = checked(chunkCount * sizeof(Vector128<byte>) * 2);
            }

            return checked((chunkCount + 1) * sizeof(Vector512<byte>) + nibbleTableLength);
        }

        /// <summary>
        /// Determines whether <paramref name="value"/> is present at the current position without consuming any input.<br/>
        /// 入力を消費せずに、現在位置に <paramref name="value"/> が存在するかどうかを判定する。
        /// </summary>
        /// <param name="value">The byte sequence to compare against the data at the current position. <br/>
        /// 現在位置のデータと比較するバイト列。</param>
        /// <returns><see langword="true"/> if the remaining data starts with <paramref name="value"/>; <see langword="false"/> if it does not match or fewer bytes than <paramref name="value"/> remain. <br/>
        /// 残りのデータが <paramref name="value"/> で始まる場合は <see langword="true"/>。一致しない場合、または残りの長さが <paramref name="value"/> より短い場合は <see langword="false"/>。</returns>
        public readonly bool IsNext(scoped in ReadOnlySpan<byte> value)
        {
            var remainingTarget = _remainingTargetBeforeChunk.Slice(_indexWithinTargetChunk);
            if (remainingTarget.Length >= value.Length)
            {
                return remainingTarget.Slice(0, value.Length).SequenceEqual(value);
            }
            return false;
        }


        /// <summary>
        /// Processes the next match already recorded in <see cref="_matchedPositions"/> inside the current target chunk and writes a flag for every matching search value into <paramref name="resultValues"/>, then updates <see cref="Consumed"/>. When the recorded position is past the end of the target, nothing is written and the remaining bits of <see cref="_matchedPositions"/> are cleared.<br/>
        /// 現在のターゲットチャンク内で <see cref="_matchedPositions"/> に既に記録されている次の一致を処理し、一致した検索値それぞれのフラグを <paramref name="resultValues"/> に書き込んで <see cref="Consumed"/> を更新する。記録された位置がターゲット末尾を超えている場合は何も書き込まず、<see cref="_matchedPositions"/> の残りのビットをクリアする。
        /// </summary>
        /// <param name="resultValues">The output buffer that receives one flag per search value matched at the current position. <br/>
        /// 現在位置で一致した検索値それぞれのフラグを受け取る出力バッファ。</param>
        /// <returns><see langword="true"/> if a recorded position inside the target was consumed; <see langword="false"/> if the recorded position was past the end of the target. <br/>
        /// ターゲット内の記録済み位置を処理した場合は <see langword="true"/>。記録済み位置がターゲット末尾を超えていた場合は <see langword="false"/>。</returns>
        private bool TryAdvanceToPendingMatch(scoped Span<byte> resultValues)
        {
            int targetIndex = BitOperations.TrailingZeroCount(_matchedPositions);

            _consumed = _consumedBeforeChunkLoad + targetIndex;

            if (_consumed < _targetLength)
            {
                _indexWithinTargetChunk = targetIndex;

                for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                {
                    resultValues[chunkIndex] = Unsafe.Add(ref _matchedFlags, chunkIndex).GetElement(targetIndex);
                }

                _matchedPositions &= _matchedPositions - 1; // 処理した位置ビットを消す

                return true;
            }

            _matchedPositions = 0;
            return false;
        }


        /// <summary>
        /// Compares the 64 bytes in <see cref="_remainingTargetChunk"/> against every search value, accumulates a per-position flag into <see cref="_matchedFlags"/> for each chunk of search values, and merges the resulting positions into <see cref="_matchedPositions"/>.<br/>
        /// <see cref="_remainingTargetChunk"/> の 64 バイトを全ての検索値と比較し、検索値のチャンクごとに位置別のフラグを <see cref="_matchedFlags"/> へ蓄積した上で、一致した位置を <see cref="_matchedPositions"/> に反映する。
        /// </summary>
        [SkipLocalsInit]
        private void RecordChunkMatches512()
        {
            var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);

            while (_matchedPositions == 0 && _remainingTargetChunk.Length > 0)
            {
                _consumedBeforeChunkLoad = _consumedThroughChunks;
                _remainingTargetBeforeChunk = _remainingTargetChunk;

                var processLength = _remainingTargetChunk.Length;
                var inputVector = Vector512<byte>.Zero;

                if (processLength >= sizeof(Vector512<byte>))
                {
                    processLength = sizeof(Vector512<byte>);
                    inputVector = Vector512.LoadUnsafe(in _remainingTargetChunk[0]);
                }
                else if (processLength >= sizeof(Vector256<byte>))
                {
                    processLength = sizeof(Vector256<byte>);
                    inputVector = Vector512.Create(Vector256.LoadUnsafe(in _remainingTargetChunk[0]));
                }
                else if (processLength >= sizeof(Vector128<byte>))
                {
                    processLength = sizeof(Vector128<byte>);
                    inputVector = Vector512.Create(Vector128.LoadUnsafe(in _remainingTargetChunk[0]));
                }
                else
                {
                    _remainingTargetChunk.CopyTo(buffer);
                    inputVector = Vector512.Create(Vector128.LoadUnsafe(in buffer[0]));
                }

                if (_isEnableShuffle)
                {
                    var highShuffleMask = Vector512.ShiftRightLogical(inputVector, 4);
                    var lowShuffleMask = inputVector & Vector512.Create((byte)0x0F);

                    for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                    {
                        Vector512<byte> highTable = Vector512.Create(Unsafe.Add(ref _highNibbleTable, chunkIndex));
                        Vector512<byte> lowTable = Vector512.Create(Unsafe.Add(ref _lowNibbleTable, chunkIndex));

                        Vector512<byte> highMask = Vector512.ShuffleNative(highTable, highShuffleMask);
                        Vector512<byte> lowMask = Vector512.ShuffleNative(lowTable, lowShuffleMask);

                        Vector512<byte> matchedFlags = lowMask & highMask;

                        _matchedPositions |= Vector512.GreaterThan(matchedFlags, Vector512<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.Add(ref _matchedFlags, chunkIndex) = matchedFlags;
                    }
                }
                else
                {
                    for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                    {
                        var remainingCount = Math.Min(8, _searchValues.Length - chunkIndex * 8);
                        var values = _searchValues.Slice(chunkIndex * 8, remainingCount);
                        ref var matchedFlags = ref Unsafe.Add(ref _matchedFlags, chunkIndex);

                        matchedFlags = Vector512<byte>.Zero;

                        var flag = Vector512<byte>.One;
                        for (int i = 0; i < remainingCount; i++)
                        {
                            var matchBytes = Vector512.Equals(inputVector, Vector512.Create(values[i]));
                            var matchPosition = Vector512.BitwiseAnd(matchBytes, flag);
                            matchedFlags = Vector512.BitwiseOr(matchedFlags, matchPosition);
                            flag <<= 1;
                        }

                        _matchedPositions |= Vector512.GreaterThan(matchedFlags, Vector512<byte>.Zero).ExtractMostSignificantBits();
                    }
                }

                _matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;
                _consumedThroughChunks += processLength;
                _remainingTargetChunk = _remainingTargetChunk.Slice(processLength);
            }
        }

        /// <summary>
        /// Compares the 32 bytes in <see cref="_remainingTargetChunk"/> against every search value, accumulates a per-position flag into <see cref="_matchedFlags"/> for each chunk of search values, and merges the resulting positions into <see cref="_matchedPositions"/>.<br/>
        /// <see cref="_remainingTargetChunk"/> の 32 バイトを全ての検索値と比較し、検索値のチャンクごとに位置別のフラグを <see cref="_matchedFlags"/> へ蓄積した上で、一致した位置を <see cref="_matchedPositions"/> に反映する。
        /// </summary>
        [SkipLocalsInit]
        private void RecordChunkMatches256()
        {
            var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);

            while (_matchedPositions == 0 && _remainingTargetChunk.Length > 0)
            {
                _consumedBeforeChunkLoad = _consumedThroughChunks;
                _remainingTargetBeforeChunk = _remainingTargetChunk;

                var processLength = _remainingTargetChunk.Length;
                var inputVector = Vector256<byte>.Zero;

                if (processLength >= sizeof(Vector256<byte>))
                {
                    processLength = sizeof(Vector256<byte>);
                    inputVector = Vector256.LoadUnsafe(in _remainingTargetChunk[0]);
                }
                else if (processLength >= sizeof(Vector128<byte>))
                {
                    processLength = sizeof(Vector128<byte>);
                    inputVector = Vector256.Create(Vector128.LoadUnsafe(in _remainingTargetChunk[0]));
                }
                else
                {
                    _remainingTargetChunk.CopyTo(buffer);
                    inputVector = Vector256.Create(Vector128.LoadUnsafe(in buffer[0]));
                }

                if (_isEnableShuffle)
                {
                    var highShuffleMask = Vector256.ShiftRightLogical(inputVector, 4);
                    var lowShuffleMask = inputVector & Vector256.Create((byte)0x0F);

                    for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                    {
                        Vector256<byte> highTable = Vector256.Create(Unsafe.Add(ref _highNibbleTable, chunkIndex));
                        Vector256<byte> lowTable = Vector256.Create(Unsafe.Add(ref _lowNibbleTable, chunkIndex));

                        Vector256<byte> highMask = Vector256.ShuffleNative(highTable, highShuffleMask);
                        Vector256<byte> lowMask = Vector256.ShuffleNative(lowTable, lowShuffleMask);

                        Vector256<byte> matchedFlags = lowMask & highMask;

                        _matchedPositions |= Vector256.GreaterThan(matchedFlags, Vector256<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector256<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                    }
                }
                else
                {
                    for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                    {
                        var remainingCount = Math.Min(8, _searchValues.Length - chunkIndex * 8);
                        var values = _searchValues.Slice(chunkIndex * 8, remainingCount);
                        var matchedFlags = Vector256<byte>.Zero;

                        var flag = Vector256<byte>.One;
                        for (int i = 0; i < remainingCount; i++)
                        {
                            var matchBytes = Vector256.Equals(inputVector, Vector256.Create(values[i]));
                            var matchPosition = Vector256.BitwiseAnd(matchBytes, flag);
                            matchedFlags = Vector256.BitwiseOr(matchedFlags, matchPosition);
                            flag <<= 1;
                        }

                        _matchedPositions |= Vector256.GreaterThan(matchedFlags, Vector256<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector256<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                    }
                }

                _matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;
                _consumedThroughChunks += processLength;
                _remainingTargetChunk = _remainingTargetChunk.Slice(processLength);
            }
        }

        /// <summary>
        /// Compares the 16 bytes in <see cref="_remainingTargetChunk"/> against every search value, accumulates a per-position flag into <see cref="_matchedFlags"/> for each chunk of search values, and merges the resulting positions into <see cref="_matchedPositions"/>. Used whenever neither <see cref="Vector512{Byte}"/> nor <see cref="Vector256{Byte}"/> is used, i.e. when they are not hardware accelerated or the remaining target is short enough.<br/>
        /// <see cref="_remainingTargetChunk"/> の 16 バイトを全ての検索値と比較し、検索値のチャンクごとに位置別のフラグを <see cref="_matchedFlags"/> へ蓄積した上で、一致した位置を <see cref="_matchedPositions"/> に反映する。<see cref="Vector512{Byte}"/> と <see cref="Vector256{Byte}"/> のどちらも使われない場合、つまりハードウェアアクセラレーションが無効か、残りのターゲットが十分に短い場合に使用される。
        /// </summary>
        [SkipLocalsInit]
        private void RecordChunkMatches128()
        {
            var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);

            while (_matchedPositions == 0 && _remainingTargetChunk.Length > 0)
            {
                _consumedBeforeChunkLoad = _consumedThroughChunks;
                _remainingTargetBeforeChunk = _remainingTargetChunk;

                var processLength = _remainingTargetChunk.Length;
                var inputVector = Vector128<byte>.Zero;

                if (processLength >= sizeof(Vector128<byte>))
                {
                    processLength = sizeof(Vector128<byte>);
                    inputVector = Vector128.LoadUnsafe(in _remainingTargetChunk[0]);
                }
                else
                {
                    _remainingTargetChunk.CopyTo(buffer);
                    inputVector = Vector128.LoadUnsafe(in buffer[0]);
                }

                if (_isEnableShuffle)
                {
                    var highShuffleMask = Vector128.ShiftRightLogical(inputVector, 4);
                    var lowShuffleMask = inputVector & Vector128.Create((byte)0x0F);

                    for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                    {
                        Vector128<byte> highTable = Unsafe.Add(ref _highNibbleTable, chunkIndex);
                        Vector128<byte> lowTable = Unsafe.Add(ref _lowNibbleTable, chunkIndex);

                        Vector128<byte> highMask = Vector128.ShuffleNative(highTable, highShuffleMask);
                        Vector128<byte> lowMask = Vector128.ShuffleNative(lowTable, lowShuffleMask);

                        Vector128<byte> matchedFlags = lowMask & highMask;

                        _matchedPositions |= Vector128.GreaterThan(matchedFlags, Vector128<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector128<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                    }
                }
                else
                {
                    for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                    {
                        var remainingCount = Math.Min(8, _searchValues.Length - chunkIndex * 8);
                        var values = _searchValues.Slice(chunkIndex * 8, remainingCount);
                        var matchedFlags = Vector128<byte>.Zero;

                        var flag = Vector128<byte>.One;
                        for (int i = 0; i < remainingCount; i++)
                        {
                            var matchBytes = Vector128.Equals(inputVector, Vector128.Create(values[i]));
                            var matchPosition = Vector128.BitwiseAnd(matchBytes, flag);
                            matchedFlags = Vector128.BitwiseOr(matchedFlags, matchPosition);
                            flag <<= 1;
                        }

                        _matchedPositions |= Vector128.GreaterThan(matchedFlags, Vector128<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector128<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                    }
                }

                _matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;
                _consumedThroughChunks += processLength;
                _remainingTargetChunk = _remainingTargetChunk.Slice(processLength);
            }
        }

        /// <summary>
        /// Compares the all bytes in <see cref="_remainingTargetChunk"/> against every search value, accumulates a per-position flag into <see cref="_matchedFlags"/> for each chunk of search values, and merges the resulting positions into <see cref="_matchedPositions"/>.<br/>
        /// <see cref="_remainingTargetChunk"/> の 全バイトを全ての検索値と比較し、検索値のチャンクごとに位置別のフラグを <see cref="_matchedFlags"/> へ蓄積した上で、一致した位置を <see cref="_matchedPositions"/> に反映する。
        /// </summary>
        [SkipLocalsInit]
        private void RecordChunkMatchesScalar()
        {
            var buffer = (stackalloc byte[sizeof(ulong)]);

            while (_matchedPositions == 0 && _remainingTargetChunk.Length > 0)
            {
                _consumedBeforeChunkLoad = _consumedThroughChunks;
                _remainingTargetBeforeChunk = _remainingTargetChunk;

                var processLength = _remainingTargetChunk.Length;
                ulong input = 0;

                if (processLength >= sizeof(ulong))
                {
                    processLength = sizeof(ulong);
                    input = Unsafe.ReadUnaligned<ulong>(ref MemoryMarshal.GetReference(_remainingTargetChunk));
                }
                else if(processLength >= sizeof(uint))
                {
                    processLength = sizeof(uint);
                    input = Unsafe.ReadUnaligned<uint>(ref MemoryMarshal.GetReference(_remainingTargetChunk));
                }
                else
                {
                    _remainingTargetChunk.CopyTo(buffer);
                    input = BinaryPrimitives.ReadUInt64LittleEndian(buffer);
                }

                if (!BitConverter.IsLittleEndian)
                {
                    input = BinaryPrimitives.ReverseEndianness(input);
                }

                for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                {
                    var remainingCount = Math.Min(8, _searchValues.Length - chunkIndex * 8);
                    var values = _searchValues.Slice(chunkIndex * 8, remainingCount);
                    ref var matchedFlags = ref Unsafe.As<Vector512<byte>, ulong>(ref Unsafe.Add(ref _matchedFlags, chunkIndex));

                    matchedFlags = 0;
                    ulong flags = 0;
                    for (int i = 0; i < remainingCount; i++)
                    {
                        ulong m = input ^ (0x0101010101010101UL * values[i]);
                        var matchBytes = (m - 0x0101010101010101UL) & ~m & 0x8080808080808080UL;
                        flags |= matchBytes;
                        matchedFlags = matchedFlags | (matchBytes >> (7 - i));
                    }

                    // 各バイトのMSB（0x80）だけを抽出
                    flags &= 0x8080_8080_8080_8080UL;

                    // マジックナンバーを掛けて、各バイトのMSBを最上位バイト（ビット56〜63）に集める
                    flags *= 0x0002_0408_1020_4081UL;

                    // 最上位バイトを右シフトして下位8ビットに持ってくる
                    flags >>= 56;

                    _matchedPositions |= flags;
                }

                _matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;
                _consumedThroughChunks += processLength;
                _remainingTargetChunk = _remainingTargetChunk.Slice(processLength);
            }
        }

        /// <summary>
        /// Advances to the next byte of the target that matches any of the search values. <paramref name="resultValues"/> then receives a bit for every search value that matches at the matched position, whose index is available from <see cref="Consumed"/>.<br/>
        /// ターゲット内で検索値のいずれかに一致する次の位置まで進める。<paramref name="resultValues"/> は、一致した位置でマッチした検索値それぞれのビットが設定される。一致した位置は <see cref="Consumed"/> から取得できる。<see cref="IsNext(in ReadOnlySpan{Byte})"/> を使うと、その位置以降の追加の先読みができる。
        /// </summary>
        /// <param name="resultValues">The output buffer that receives one flag per search value matched at the current position. <br/>
        /// 現在位置で一致した検索値それぞれのフラグを受け取る出力バッファ。</param>
        /// <returns><see langword="true"/> if a byte matching one of the search values was found; <see langword="false"/> if the end of the target has been reached. <br/>
        /// 検索値のいずれかに一致するバイトが見つかった場合は <see langword="true"/>。ターゲットの末尾に達した場合は <see langword="false"/>。</returns>
        public bool TryAdvanceToAny(scoped in Span<byte> resultValues)
        {
            if (_matchedPositions == 0)
            {
                if (_remainingTargetChunk.Length < 24 && _searchValues.Length <= 5)
                {
                    RecordChunkMatchesScalar();
                }
                else if (is512Supported)
                {
                    RecordChunkMatches512();
                }
                else if (is256Supported)
                {
                    RecordChunkMatches256();
                }
                else
                {
                    RecordChunkMatches128();
                }
            }

            if (_matchedPositions != 0 && TryAdvanceToPendingMatch(resultValues))
            {
                return true;
            }

            _consumed = _targetLength;
            _indexWithinTargetChunk = _remainingTargetBeforeChunk.Length;

            return false;
        }

    }

}
