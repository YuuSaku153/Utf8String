// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8String
    {
        #region LastIndexOfAnyHelper
        /// <summary>
        /// A helper that searches a <see cref="Utf8StringSequence"/> or <see cref="Utf8StringSpan"/> for the last occurrence of any of several search values by matching their last bytes with SIMD and verifying the whole value only at the hit positions.<br/>
        /// 検索値それぞれの末尾バイトを SIMD で照合し、ヒットした位置でのみ検索値全体の一致を確認することで、複数の検索値のいずれかが最後に現れる位置を <see cref="Utf8StringSequence"/> または <see cref="Utf8StringSpan"/> から探索するヘルパー。
        /// </summary>
        internal unsafe readonly ref struct LastIndexOfAnyHelper
        {
            /// <summary>
            /// The minimum number of search values required to build the nibble shuffle tables used through <see cref="_isEnableShuffle"/>.<br/>
            /// <see cref="_isEnableShuffle"/> 経由で使われるニブル用シャッフルテーブルを構築するために必要な検索値の最小数。
            /// </summary>
            private const int ShuffleThreshold = 3;
#if DEBUG
            internal static bool is256Supported = Vector256.IsHardwareAccelerated;
            internal static bool is512Supported = Vector512.IsHardwareAccelerated;
#else
            private static readonly bool is256Supported = Vector256.IsHardwareAccelerated;
            private static readonly bool is512Supported = Vector512.IsHardwareAccelerated;
#endif
            private readonly int _searchValueChunkCount;
            private readonly ref Vector512<byte> _matchedFlags;
            private readonly bool _isEnableShuffle;
            private readonly ref Vector128<byte> _highNibbleTable;
            private readonly ref Vector128<byte> _lowNibbleTable;

            private readonly ReadOnlySpan<byte> _concatenated;
            private readonly ReadOnlySpan<Range> _ranges;
            private readonly ReadOnlySpan<byte> _endBytes;
            private readonly int _maxValuesLength;

            /// <summary>
            /// Gets a value indicating whether the helper has no search value to match against.<br/>
            /// 照合対象となる検索値が存在しないかどうかを示す値を取得する。
            /// </summary>
            /// <value><see langword="true"/> when <see cref="_endBytes"/> is empty, that is when there is no search value; otherwise, <see langword="false"/>. <br/>
            /// <see cref="_endBytes"/> が空、つまり検索値が存在しない場合は <see langword="true"/>。それ以外の場合は <see langword="false"/>。</value>
            public bool IsEmpty => _endBytes.IsEmpty;

            /// <summary>
            /// Initializes a new instance of the <see cref="LastIndexOfAnyHelper"/> struct that searches for the last occurrence of any of the strings described by <paramref name="searchValues"/>, building the nibble shuffle tables from <see cref="ConcatenateUtf8Strings.EndBytes"/> into <paramref name="buffer"/>.<br/>
            /// <paramref name="searchValues"/> が表す文字列のいずれかが最後に現れる位置を探す <see cref="LastIndexOfAnyHelper"/> のインスタンスを初期化し、<see cref="ConcatenateUtf8Strings.EndBytes"/> からニブル用シャッフルテーブルを <paramref name="buffer"/> 内に構築する。
            /// </summary>
            /// <param name="searchValues">The concatenated search values, which supply <see cref="ConcatenateUtf8Strings.EndBytes"/>, <see cref="ConcatenateUtf8Strings.Ranges"/>, <see cref="ConcatenateUtf8Strings.Concatenated"/> and <see cref="ConcatenateUtf8Strings.MaxLength"/>. <br/>
            /// 連結済みの検索値。<see cref="ConcatenateUtf8Strings.EndBytes"/>、<see cref="ConcatenateUtf8Strings.Ranges"/>、<see cref="ConcatenateUtf8Strings.Concatenated"/>、<see cref="ConcatenateUtf8Strings.MaxLength"/> を提供する。</param>
            /// <param name="buffer">The scratch buffer, which must be at least as long as the value returned by <see cref="GetBufferLength"/>. <br/>
            /// 作業用バッファ。<see cref="GetBufferLength"/> が返す長さ以上が必要。</param>
            public LastIndexOfAnyHelper(scoped in ConcatenateUtf8Strings searchValues, scoped in Span<byte> buffer)
            {
                var chunkCount = (searchValues.Count + 7) >> 3;
                var sizeVector = sizeof(Vector512<byte>);
                int alignment = sizeVector - (int)((nint)Unsafe.AsPointer(ref buffer[0]) & (sizeVector - 1));

                _searchValueChunkCount = chunkCount;
                _matchedFlags = ref Unsafe.As<byte, Vector512<byte>>(ref buffer[alignment]);
                _isEnableShuffle = false;
                _highNibbleTable = ref Unsafe.NullRef<Vector128<byte>>();
                _lowNibbleTable = ref Unsafe.NullRef<Vector128<byte>>();

                _concatenated = searchValues.Concatenated;
                _ranges = searchValues.Ranges;
                _endBytes = searchValues.EndBytes;
                _maxValuesLength = searchValues.MaxLength;

                if (_endBytes.Length >= ShuffleThreshold)
                {
                    _isEnableShuffle = true;
                    _highNibbleTable = ref Unsafe.As<byte, Vector128<byte>>(ref buffer[alignment + sizeVector * chunkCount]);
                    _lowNibbleTable = ref Unsafe.As<byte, Vector128<byte>>(ref buffer[alignment + sizeVector * chunkCount + sizeof(Vector128<byte>) * chunkCount]);

                    var tableSpan = stackalloc byte[32];
                    var highTableSpan = &tableSpan[0];
                    var lowTableSpan = &tableSpan[16];

                    for (int chunkIndex = 0; chunkIndex < chunkCount; chunkIndex++)
                    {
                        var remainingCount = Math.Min(8, _endBytes.Length - chunkIndex * 8);
                        var values = _endBytes.Slice(chunkIndex * 8, remainingCount);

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
            /// Initializes a new instance of the <see cref="LastIndexOfAnyHelper"/> struct that searches for the last occurrence of any of the strings described by <paramref name="searchValues"/>, reusing the nibble shuffle tables that <see cref="Utf8SearchValues"/> has already prepared.<br/>
            /// <paramref name="searchValues"/> が表す文字列のいずれかが最後に現れる位置を探す <see cref="LastIndexOfAnyHelper"/> のインスタンスを初期化し、<see cref="Utf8SearchValues"/> が事前に用意したニブル用シャッフルテーブルを再利用する。
            /// </summary>
            /// <param name="searchValues">The prepared search values, which supply <see cref="Utf8SearchValues.EndBytes"/>, <see cref="Utf8SearchValues.Ranges"/>, <see cref="Utf8SearchValues.Concatenated"/>, <see cref="Utf8SearchValues.HighNibbleTableSta"/> and <see cref="Utf8SearchValues.LowNibbleTableSta"/>. <br/>
            /// 事前に用意された検索値。<see cref="Utf8SearchValues.EndBytes"/>、<see cref="Utf8SearchValues.Ranges"/>、<see cref="Utf8SearchValues.Concatenated"/>、<see cref="Utf8SearchValues.HighNibbleTableSta"/>、<see cref="Utf8SearchValues.LowNibbleTableSta"/> を提供する。</param>
            /// <param name="buffer">The scratch buffer, which must be at least as long as the value returned by <see cref="GetBufferLength"/>. <br/>
            /// 作業用バッファ。<see cref="GetBufferLength"/> が返す長さ以上が必要。</param>
            public LastIndexOfAnyHelper(Utf8SearchValues searchValues, scoped in Span<byte> buffer)
            {
                var chunkCount = (searchValues.Count + 7) >> 3;
                var sizeVector = sizeof(Vector512<byte>);
                int alignment = sizeVector - (int)((nint)Unsafe.AsPointer(ref buffer[0]) & (sizeVector - 1));

                _searchValueChunkCount = chunkCount;
                _matchedFlags = ref Unsafe.As<byte, Vector512<byte>>(ref buffer[alignment]);
                _isEnableShuffle = false;
                _highNibbleTable = ref Unsafe.AsRef(in searchValues.HighNibbleTableEnd[0]);
                _lowNibbleTable = ref Unsafe.AsRef(in searchValues.LowNibbleTableEnd[0]);

                _concatenated = searchValues.Concatenated;
                _ranges = searchValues.Ranges;
                _endBytes = searchValues.EndBytes;
                _maxValuesLength = searchValues.MaxLength;

                if (_endBytes.Length >= ShuffleThreshold)
                {
                    _isEnableShuffle = true;
                }
            }

            /// <summary>
            /// Gets the length, in bytes, of the scratch buffer an <see cref="LastIndexOfAnyHelper"/> needs for the given number of search values.<br/>
            /// 検索値の個数に対して <see cref="LastIndexOfAnyHelper"/> が必要とする作業バッファの長さ（バイト単位）を取得する。
            /// </summary>
            /// <param name="searchValuesCount">The number of search values, that is the number of last bytes to match. <br/>
            /// 検索値の個数。照合する末尾バイトの数。</param>
            /// <returns>The required buffer length, covering the per-chunk match flags and, when <paramref name="searchValuesCount"/> holds at least <see cref="ShuffleThreshold"/> values, the nibble shuffle tables. <br/>
            /// 必要なバッファ長。チャンク別の一致フラグ、および <paramref name="searchValuesCount"/> が <see cref="ShuffleThreshold"/> 個以上の場合はニブル用シャッフルテーブルを含む。</returns>
            public static int GetBufferLength(int searchValuesCount)
            {
                int nibbleTableLength = 0;
                var chunkCount = checked(searchValuesCount + 7) >> 3;

                if (searchValuesCount >= ShuffleThreshold)
                {
                    nibbleTableLength = checked(chunkCount * sizeof(Vector128<byte>) * 2);
                }

                return checked((chunkCount + 1) * sizeof(Vector512<byte>) + nibbleTableLength);
            }

            /// <summary>
            /// Scans <paramref name="source"/> 64 bytes at a time, records which search values match at each position into <see cref="_matchedFlags"/>, verifies the whole search value at every hit position and keeps the last position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 64 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最後の位置を保持する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the search value that matched last within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、最後に一致した検索値の検索値集合の中のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private long LastIndexOfAnyVector512(in Utf8StringSequence source, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                long index = 0;
                long lastIndex = -1;
                int lastMatchIndex = -1;
                var remainingTarget = new SequenceReader<byte>(source);
                var pastTarget = remainingTarget;

                while (remainingTarget.Remaining > 0)
                {
                    var unreadSpan = remainingTarget.UnreadSpan;
                    var processLength = Math.Min(unreadSpan.Length, int.MaxValue);
                    var inputVector = Vector512<byte>.Zero;

                    if (processLength >= sizeof(Vector512<byte>))
                    {
                        processLength = sizeof(Vector512<byte>);
                        inputVector = Vector512.LoadUnsafe(in unreadSpan[0]);
                    }
                    else if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector512.Create(Vector256.LoadUnsafe(in unreadSpan[0]));
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector512.Create(Vector128.LoadUnsafe(in unreadSpan[0]));
                    }
                    else
                    {
                        unreadSpan.CopyTo(buffer);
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

                            matchedPositions |= Vector512.GreaterThan(matchedFlags, Vector512<byte>.Zero).ExtractMostSignificantBits();
                            Unsafe.Add(ref _matchedFlags, chunkIndex) = matchedFlags;
                        }
                    }
                    else
                    {
                        var matchedFlags = Vector512<byte>.Zero;
                        var flag = Vector512<byte>.One;
                        for (int i = 0; i < _endBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (pastTarget.Remaining >= length)
                            {
                                var matchBytes = Vector512.Equals(inputVector, Vector512.Create(_endBytes[i]));
                                var matchPosition = Vector512.BitwiseAnd(matchBytes, flag);
                                matchedFlags = Vector512.BitwiseOr(matchedFlags, matchPosition);
                            }
                            flag <<= 1;
                        }
                        _matchedFlags = matchedFlags;
                        matchedPositions |= Vector512.GreaterThan(matchedFlags, Vector512<byte>.Zero).ExtractMostSignificantBits();
                    }

                    matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;

                    while (matchedPositions != 0)
                    {
                        // ターゲット内のヒット位置 を取得
                        int targetIndex = BitOperations.TrailingZeroCount(matchedPositions);

                        for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                        {
                            // その位置で一致した検索値のフラグ を取得
                            ref var matchedFlags = ref Unsafe.Add(ref _matchedFlags, chunkIndex);
                            uint valueFlags = matchedFlags.GetElement(targetIndex);

                            while (valueFlags != 0)
                            {
                                // 検索値配列 (values) の何番目 (0〜7) かを取得
                                int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + chunkIndex * 8;
                                var searchValue = _concatenated[_ranges[valueIndex]];
                                if (searchValue.Length == 1)
                                {
                                    lastMatchIndex = valueIndex;
                                    lastIndex = index + targetIndex;
                                    break;
                                }

                                // 検索値全体と一致するか確認
                                var pastLength = pastTarget.Remaining - remainingTarget.Remaining  + 1 + targetIndex;
                                if (pastLength >= searchValue.Length)
                                {
                                    var sliced = pastTarget;
                                    sliced.Advance(pastLength - searchValue.Length);

                                    if (sliced.IsNext(searchValue))
                                    {
                                        lastMatchIndex = valueIndex;
                                        lastIndex = index + targetIndex - searchValue.Length + 1;
                                        break;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget.Advance(processLength);
                    var pastLen = pastTarget.Remaining - remainingTarget.Remaining;
                    if (pastLen > _maxValuesLength)
                    {
                        pastTarget.Advance(pastLen - _maxValuesLength);
                    }
                }

                matchIndex = lastMatchIndex;
                return lastIndex;
            }

            /// <summary>
            /// Scans <paramref name="source"/> backwards 64 bytes at a time, records which search values match at each position into <see cref="_matchedFlags"/>, and verifies the whole search value at every hit position to return the last position where a search value matches completely.<br/>
            /// <paramref name="source"/> を末尾から 64 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最後の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the search value that matched last within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、最後に一致した検索値の検索値集合の中のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int LastIndexOfAnyVector512(Utf8StringSpan source, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                var remainingTarget = source.AsSpan();
                int index = remainingTarget.Length;

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector512<byte>.Zero;

                    if (processLength >= sizeof(Vector512<byte>))
                    {
                        processLength = sizeof(Vector512<byte>);
                        inputVector = Vector512.LoadUnsafe(in remainingTarget[remainingTarget.Length - processLength]);
                    }
                    else if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector512.Create(Vector256.LoadUnsafe(in remainingTarget[remainingTarget.Length - processLength]));
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector512.Create(Vector128.LoadUnsafe(in remainingTarget[remainingTarget.Length - processLength]));
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
                        inputVector = Vector512.Create(Vector128.LoadUnsafe(in buffer[0]));
                    }

                    index -= processLength;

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

                            matchedPositions |= Vector512.GreaterThan(matchedFlags, Vector512<byte>.Zero).ExtractMostSignificantBits();
                            Unsafe.Add(ref _matchedFlags, chunkIndex) = matchedFlags;
                        }
                    }
                    else
                    {
                        var matchedFlags = Vector512<byte>.Zero;
                        var flag = Vector512<byte>.One;
                        for (int i = 0; i < _endBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector512.Equals(inputVector, Vector512.Create(_endBytes[i]));
                                var matchPosition = Vector512.BitwiseAnd(matchBytes, flag);
                                matchedFlags = Vector512.BitwiseOr(matchedFlags, matchPosition);
                            }
                            flag <<= 1;
                        }
                        _matchedFlags = matchedFlags;
                        matchedPositions |= Vector512.GreaterThan(matchedFlags, Vector512<byte>.Zero).ExtractMostSignificantBits();
                    }

                    matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;

                    while (matchedPositions != 0)
                    {
                        // ターゲット内のヒット位置 を取得
                        int targetIndex = 63 - BitOperations.LeadingZeroCount(matchedPositions);

                        for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                        {
                            // その位置で一致した検索値のフラグ を取得
                            ref var matchedFlags = ref Unsafe.Add(ref _matchedFlags, chunkIndex);
                            uint valueFlags = matchedFlags.GetElement(targetIndex);

                            while (valueFlags != 0)
                            {
                                // 検索値配列 (values) の何番目 (0〜7) かを取得
                                int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + chunkIndex * 8;

                                var searchValue = _concatenated[_ranges[valueIndex]];

                                if (searchValue.Length == 1)
                                {
                                    index += targetIndex;
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var offset = index + targetIndex - searchValue.Length + 1;

                                if (remainingTarget.Length > offset && offset >= 0)
                                {
                                    var sliced = remainingTarget.Slice(offset, searchValue.Length);
                                    if (sliced.SequenceEqual(searchValue))
                                    {
                                        index = offset;
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions ^= 1ul << targetIndex; // 処理した位置ビットを消す
                    }

                    remainingTarget = remainingTarget.Slice(0, remainingTarget.Length - processLength);
                }

                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 32 bytes at a time, records which search values match at each position into the lower half of the <see cref="_matchedFlags"/> slots, verifies the whole search value at every hit position and keeps the last position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 32 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> のスロットの下位側に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最後の位置を保持する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the search value that matched last within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、最後に一致した検索値の検索値集合の中のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private long LastIndexOfAnyVector256(in Utf8StringSequence source, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                long index = 0;
                long lastIndex = -1;
                int lastMatchIndex = -1;
                var remainingTarget = new SequenceReader<byte>(source);
                var pastTarget = remainingTarget;

                while (remainingTarget.Remaining > 0)
                {
                    var unreadSpan = remainingTarget.UnreadSpan;
                    var processLength = Math.Min(unreadSpan.Length, int.MaxValue);
                    var inputVector = Vector256<byte>.Zero;

                    if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector256.LoadUnsafe(in unreadSpan[0]);
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector256.Create(Vector128.LoadUnsafe(in unreadSpan[0]));
                    }
                    else
                    {
                        unreadSpan.CopyTo(buffer);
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

                            matchedPositions |= Vector256.GreaterThan(matchedFlags, Vector256<byte>.Zero).ExtractMostSignificantBits();
                            Unsafe.As<Vector512<byte>, Vector256<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                        }
                    }
                    else
                    {
                        var matchedFlags = Vector256<byte>.Zero;
                        var flag = Vector256<byte>.One;
                        for (int i = 0; i < _endBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (pastTarget.Remaining >= length)
                            {
                                var matchBytes = Vector256.Equals(inputVector, Vector256.Create(_endBytes[i]));
                                var matchPosition = Vector256.BitwiseAnd(matchBytes, flag);
                                matchedFlags = Vector256.BitwiseOr(matchedFlags, matchPosition);
                            }
                            flag <<= 1;
                        }

                        matchedPositions |= Vector256.GreaterThan(matchedFlags, Vector256<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector256<byte>>(ref _matchedFlags) = matchedFlags;
                    }

                    matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;

                    while (matchedPositions != 0)
                    {
                        // ターゲット内のヒット位置 を取得
                        int targetIndex = BitOperations.TrailingZeroCount(matchedPositions);

                        for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                        {
                            // その位置で一致した検索値のフラグ を取得
                            ref var matchedFlags = ref Unsafe.Add(ref _matchedFlags, chunkIndex);
                            uint valueFlags = matchedFlags.GetElement(targetIndex);

                            while (valueFlags != 0)
                            {
                                // 検索値配列 (values) の何番目 (0〜7) かを取得
                                int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + chunkIndex * 8;
                                var searchValue = _concatenated[_ranges[valueIndex]];
                                if (searchValue.Length == 1)
                                {
                                    lastMatchIndex = valueIndex;
                                    lastIndex = index + targetIndex;
                                    break;
                                }

                                // 検索値全体と一致するか確認
                                var pastLength = pastTarget.Remaining - remainingTarget.Remaining + 1 + targetIndex;
                                if (pastLength >= searchValue.Length)
                                {
                                    var sliced = pastTarget;
                                    sliced.Advance(pastLength - searchValue.Length);

                                    if (sliced.IsNext(searchValue))
                                    {
                                        lastMatchIndex = valueIndex;
                                        lastIndex = index + targetIndex - searchValue.Length + 1;
                                        break;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget.Advance(processLength);
                    var pastLen = pastTarget.Remaining - remainingTarget.Remaining;
                    if (pastLen > _maxValuesLength)
                    {
                        pastTarget.Advance(pastLen - _maxValuesLength);
                    }
                }

                matchIndex = lastMatchIndex;
                return lastIndex;
            }

            /// <summary>
            /// Scans <paramref name="source"/> backwards 32 bytes at a time, records which search values match at each position into the lower half of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the last position where a search value matches completely.<br/>
            /// <paramref name="source"/> を末尾から 32 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> のスロットの下位側に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最後の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the search value that matched last within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、最後に一致した検索値の検索値集合の中のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int LastIndexOfAnyVector256(Utf8StringSpan source, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                var remainingTarget = source.AsSpan();
                int index = remainingTarget.Length;

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector256<byte>.Zero;

                    if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector256.LoadUnsafe(in remainingTarget[remainingTarget.Length - processLength]);
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector256.Create(Vector128.LoadUnsafe(in remainingTarget[remainingTarget.Length - processLength]));
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
                        inputVector = Vector256.Create(Vector128.LoadUnsafe(in buffer[0]));
                    }

                    index -= processLength;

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

                            matchedPositions |= Vector256.GreaterThan(matchedFlags, Vector256<byte>.Zero).ExtractMostSignificantBits();
                            Unsafe.As<Vector512<byte>, Vector256<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                        }
                    }
                    else
                    {
                        var matchedFlags = Vector256<byte>.Zero;
                        var flag = Vector256<byte>.One;
                        for (int i = 0; i < _endBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector256.Equals(inputVector, Vector256.Create(_endBytes[i]));
                                var matchPosition = Vector256.BitwiseAnd(matchBytes, flag);
                                matchedFlags = Vector256.BitwiseOr(matchedFlags, matchPosition);
                            }
                            flag <<= 1;
                        }

                        matchedPositions |= Vector256.GreaterThan(matchedFlags, Vector256<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector256<byte>>(ref _matchedFlags) = matchedFlags;
                    }

                    matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;

                    while (matchedPositions != 0)
                    {
                        // ターゲット内のヒット位置 を取得
                        int targetIndex = 63 - BitOperations.LeadingZeroCount(matchedPositions);

                        for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                        {
                            // その位置で一致した検索値のフラグ を取得
                            ref var matchedFlags = ref Unsafe.Add(ref _matchedFlags, chunkIndex);
                            uint valueFlags = matchedFlags.GetElement(targetIndex);

                            while (valueFlags != 0)
                            {
                                // 検索値配列 (values) の何番目 (0〜7) かを取得
                                int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + chunkIndex * 8;

                                var searchValue = _concatenated[_ranges[valueIndex]];

                                if (searchValue.Length == 1)
                                {
                                    index += targetIndex;
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var offset = index + targetIndex - searchValue.Length + 1;

                                if (remainingTarget.Length > offset && offset >= 0)
                                {
                                    var sliced = remainingTarget.Slice(offset, searchValue.Length);
                                    if (sliced.SequenceEqual(searchValue))
                                    {
                                        index = offset;
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions ^= 1ul << targetIndex; // 処理した位置ビットを消す
                    }

                    remainingTarget = remainingTarget.Slice(0, remainingTarget.Length - processLength);
                }

                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 16 bytes at a time, records which search values match at each position into the lower half of the <see cref="_matchedFlags"/> slots, verifies the whole search value at every hit position and keeps the last position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 16 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> のスロットの下位側に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最後の位置を保持する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the search value that matched last within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、最後に一致した検索値の検索値集合の中のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private long LastIndexOfAnyVector128(in Utf8StringSequence source, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                long index = 0;
                long lastIndex = -1;
                int lastMatchIndex = -1;
                var remainingTarget = new SequenceReader<byte>(source);
                var pastTarget = remainingTarget;

                while (remainingTarget.Remaining > 0)
                {
                    var unreadSpan = remainingTarget.UnreadSpan;
                    var processLength = Math.Min(unreadSpan.Length, int.MaxValue);
                    var inputVector = Vector128<byte>.Zero;

                    if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector128.LoadUnsafe(in unreadSpan[0]);
                    }
                    else
                    {
                        unreadSpan.CopyTo(buffer);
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

                            matchedPositions |= Vector128.GreaterThan(matchedFlags, Vector128<byte>.Zero).ExtractMostSignificantBits();
                            Unsafe.As<Vector512<byte>, Vector128<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                        }
                    }
                    else
                    {
                        var matchedFlags = Vector128<byte>.Zero;
                        var flag = Vector128<byte>.One;
                        for (int i = 0; i < _endBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (pastTarget.Remaining >= length)
                            {
                                var matchBytes = Vector128.Equals(inputVector, Vector128.Create(_endBytes[i]));
                                var matchPosition = Vector128.BitwiseAnd(matchBytes, flag);
                                matchedFlags = Vector128.BitwiseOr(matchedFlags, matchPosition);
                            }
                            flag <<= 1;
                        }

                        matchedPositions |= Vector128.GreaterThan(matchedFlags, Vector128<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector128<byte>>(ref _matchedFlags) = matchedFlags;
                    }

                    matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;

                    while (matchedPositions != 0)
                    {
                        // ターゲット内のヒット位置 を取得
                        int targetIndex = BitOperations.TrailingZeroCount(matchedPositions);

                        for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                        {
                            // その位置で一致した検索値のフラグ を取得
                            ref var matchedFlags = ref Unsafe.Add(ref _matchedFlags, chunkIndex);
                            uint valueFlags = matchedFlags.GetElement(targetIndex);

                            while (valueFlags != 0)
                            {
                                // 検索値配列 (values) の何番目 (0〜7) かを取得
                                int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + chunkIndex * 8;
                                var searchValue = _concatenated[_ranges[valueIndex]];
                                if (searchValue.Length == 1)
                                {
                                    lastMatchIndex = valueIndex;
                                    lastIndex = index + targetIndex;
                                    break;
                                }

                                // 検索値全体と一致するか確認
                                var pastLength = pastTarget.Remaining - remainingTarget.Remaining + 1 + targetIndex;
                                if (pastLength >= searchValue.Length)
                                {
                                    var sliced = pastTarget;
                                    sliced.Advance(pastLength - searchValue.Length);

                                    if (sliced.IsNext(searchValue))
                                    {
                                        lastMatchIndex = valueIndex;
                                        lastIndex = index + targetIndex - searchValue.Length + 1;
                                        break;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget.Advance(processLength);
                    var pastLen = pastTarget.Remaining - remainingTarget.Remaining;
                    if (pastLen > _maxValuesLength)
                    {
                        pastTarget.Advance(pastLen - _maxValuesLength);
                    }
                }

                matchIndex = lastMatchIndex;
                return lastIndex;
            }

            /// <summary>
            /// Scans <paramref name="source"/> backwards 16 bytes at a time, records which search values match at each position into the lower half of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the last position where a search value matches completely.<br/>
            /// <paramref name="source"/> を末尾から 16 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> のスロットの下位側に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最後の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the search value that matched last within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、最後に一致した検索値の検索値集合の中のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int LastIndexOfAnyVector128(Utf8StringSpan source,  out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                var remainingTarget = source.AsSpan();
                int index = remainingTarget.Length;

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector128<byte>.Zero;

                    if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector128.LoadUnsafe(in remainingTarget[remainingTarget.Length - processLength]);
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
                        inputVector = Vector128.LoadUnsafe(in buffer[0]);
                    }

                    index -= processLength;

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

                            matchedPositions |= Vector128.GreaterThan(matchedFlags, Vector128<byte>.Zero).ExtractMostSignificantBits();
                            Unsafe.As<Vector512<byte>, Vector128<byte>>(ref Unsafe.Add(ref _matchedFlags, chunkIndex)) = matchedFlags;
                        }
                    }
                    else
                    {
                        var matchedFlags = Vector128<byte>.Zero;
                        var flag = Vector128<byte>.One;
                        for (int i = 0; i < _endBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector128.Equals(inputVector, Vector128.Create(_endBytes[i]));
                                var matchPosition = Vector128.BitwiseAnd(matchBytes, flag);
                                matchedFlags = Vector128.BitwiseOr(matchedFlags, matchPosition);
                            }
                            flag <<= 1;
                        }

                        matchedPositions |= Vector128.GreaterThan(matchedFlags, Vector128<byte>.Zero).ExtractMostSignificantBits();
                        Unsafe.As<Vector512<byte>, Vector128<byte>>(ref _matchedFlags) = matchedFlags;
                    }

                    matchedPositions &= (processLength >= 64 ? 0UL : (1UL << processLength)) - 1;

                    while (matchedPositions != 0)
                    {
                        // ターゲット内のヒット位置 を取得
                        int targetIndex = 63 - BitOperations.LeadingZeroCount(matchedPositions);

                        for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                        {
                            // その位置で一致した検索値のフラグ を取得
                            ref var matchedFlags = ref Unsafe.Add(ref _matchedFlags, chunkIndex);
                            uint valueFlags = matchedFlags.GetElement(targetIndex);

                            while (valueFlags != 0)
                            {
                                // 検索値配列 (values) の何番目 (0〜7) かを取得
                                int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + chunkIndex * 8;

                                var searchValue = _concatenated[_ranges[valueIndex]];

                                if (searchValue.Length == 1)
                                {
                                    index += targetIndex;
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var offset = index + targetIndex - searchValue.Length + 1;

                                if (remainingTarget.Length > offset && offset >= 0)
                                {
                                    var sliced = remainingTarget.Slice(offset, searchValue.Length);
                                    if (sliced.SequenceEqual(searchValue))
                                    {
                                        index = offset;
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions ^= 1ul << targetIndex; // 処理した位置ビットを消す
                    }

                    remainingTarget = remainingTarget.Slice(0, remainingTarget.Length - processLength);
                }

                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Searches <paramref name="source"/> for the last occurrence of any of the search values and reports which search value matched. The <see cref="LastIndexOfAnyVector512(in Utf8StringSequence, out int)"/> path is used when <see cref="is512Supported"/> is set, the <see cref="LastIndexOfAnyVector256(in Utf8StringSequence, out int)"/> path when only <see cref="is256Supported"/> is set, and the <see cref="LastIndexOfAnyVector128(in Utf8StringSequence, out int)"/> path otherwise.<br/>
            /// <paramref name="source"/> 内に検索値のいずれかが最後に現れる位置を探し、どの検索値に一致したかを返す。<see cref="is512Supported"/> が設定されていれば <see cref="LastIndexOfAnyVector512(in Utf8StringSequence, out int)"/> 経路、<see cref="is256Supported"/> のみが設定されていれば <see cref="LastIndexOfAnyVector256(in Utf8StringSequence, out int)"/> 経路、いずれでもなければ <see cref="LastIndexOfAnyVector128(in Utf8StringSequence, out int)"/> 経路を使用する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            public long LastIndexOfAny(in Utf8StringSequence source, out int matchIndex)
            {
                if (is512Supported)
                {
                    return LastIndexOfAnyVector512(source, out matchIndex);
                }
                else if (is256Supported)
                {
                    return LastIndexOfAnyVector256(source, out matchIndex);
                }
                else
                {
                    return LastIndexOfAnyVector128(source, out matchIndex);
                }
            }

            /// <summary>
            /// Searches <paramref name="source"/> for the last occurrence of any of the search values and reports which search value matched. The <see cref="LastIndexOfAnyVector512(Utf8StringSpan, out int)"/> path is used when <see cref="is512Supported"/> is set, the <see cref="LastIndexOfAnyVector256(Utf8StringSpan, out int)"/> path when only <see cref="is256Supported"/> is set, and the <see cref="LastIndexOfAnyVector128(Utf8StringSpan, out int)"/> path otherwise.<br/>
            /// <paramref name="source"/> 内に検索値のいずれかが最後に現れる位置を探し、どの検索値に一致したかを返す。<see cref="is512Supported"/> が設定されていれば <see cref="LastIndexOfAnyVector512(Utf8StringSpan, out int)"/> 経路、<see cref="is256Supported"/> のみが設定されていれば <see cref="LastIndexOfAnyVector256(Utf8StringSpan, out int)"/> 経路、いずれでもなければ <see cref="LastIndexOfAnyVector128(Utf8StringSpan, out int)"/> 経路を使用する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely last, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した最後の位置。一致しなかった場合は -1。</returns>
            public int LastIndexOfAny(Utf8StringSpan source, out int matchIndex)
            {
                if (is512Supported)
                {
                    return LastIndexOfAnyVector512(source, out matchIndex);
                }
                else if (is256Supported)
                {
                    return LastIndexOfAnyVector256(source, out matchIndex);
                }
                else
                {
                    return LastIndexOfAnyVector128(source, out matchIndex);
                }
            }
        }
        #endregion

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long LastIndexOfAny(in Utf8StringSequence source, in ReadOnlySpan<char> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int LastIndexOfAny(Utf8StringSpan source, in ReadOnlySpan<char> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long LastIndexOfAny(in Utf8StringSequence source, in ReadOnlySpan<Rune> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int LastIndexOfAny(Utf8StringSpan source, in ReadOnlySpan<Rune> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long LastIndexOfAny(in Utf8StringSequence source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            for (int i = 0; i < searchValues.Length; i++)
            {
                if (searchValues[i].Length <= 0)
                {
                    matchIndex = i;
                    return source.Length;
                }
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int LastIndexOfAny(Utf8StringSpan source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            for (int i = 0; i < searchValues.Length; i++)
            {
                if (searchValues[i].Length <= 0)
                {
                    matchIndex = i;
                    return source.Length;
                }
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long LastIndexOfAny(in Utf8StringSequence source, in Utf8StringMultiSpan searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int LastIndexOfAny(Utf8StringSpan source, in Utf8StringMultiSpan searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return LastIndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The reusable search values produced by <see cref="Utf8SearchValues"/>. <br/>
        /// <see cref="Utf8SearchValues"/> が生成した再利用可能な検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long LastIndexOfAny(in Utf8StringSequence source, Utf8SearchValues searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = LastIndexOfAnyHelper.GetBufferLength(searchValues.Count);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var helper = new LastIndexOfAnyHelper(searchValues, buffer.Span);
            return helper.LastIndexOfAny(source, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The reusable search values produced by <see cref="Utf8SearchValues"/>. <br/>
        /// <see cref="Utf8SearchValues"/> が生成した再利用可能な検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int LastIndexOfAny(Utf8StringSpan source, Utf8SearchValues searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = LastIndexOfAnyHelper.GetBufferLength(searchValues.Count);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var helper = new LastIndexOfAnyHelper(searchValues, buffer.Span);
            return helper.LastIndexOfAny(source, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values produced by <see cref="ConcatenateUtf8Strings"/>. <br/>
        /// <see cref="ConcatenateUtf8Strings"/> が生成した連結済みの検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long LastIndexOfAny(in Utf8StringSequence source, in ConcatenateUtf8Strings searchValues, out int matchIndex)
        {
            var bufferLength = LastIndexOfAnyHelper.GetBufferLength(searchValues.Count);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var helper = new LastIndexOfAnyHelper(in searchValues, buffer.Span);
            return helper.LastIndexOfAny(source, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the last occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最後に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values produced by <see cref="ConcatenateUtf8Strings"/>. <br/>
        /// <see cref="ConcatenateUtf8Strings"/> が生成した連結済みの検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely last, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した最後の位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int LastIndexOfAny(Utf8StringSpan source, in ConcatenateUtf8Strings searchValues, out int matchIndex)
        {
            var bufferLength = LastIndexOfAnyHelper.GetBufferLength(searchValues.Count);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var helper = new LastIndexOfAnyHelper(in searchValues, buffer.Span);
            return helper.LastIndexOfAny(source, out matchIndex);
        }

    }
}
