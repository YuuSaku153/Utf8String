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
        #region IndexOfAnyHelper
        /// <summary>
        /// A helper that searches a <see cref="Utf8StringSpan"/> for the first occurrence of any of several search values by matching their first bytes with SIMD and verifying the whole value only at the hit positions.<br/>
        /// 検索値それぞれの先頭バイトを SIMD で照合し、ヒットした位置でのみ検索値全体の一致を確認することで、複数の検索値のいずれかが最初に現れる位置を <see cref="Utf8StringSpan"/> から探索するヘルパー。
        /// </summary>
        internal unsafe readonly ref struct IndexOfAnyHelper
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
            private readonly ReadOnlySpan<byte> _startBytes;

            public bool IsEmpty => _startBytes.IsEmpty;

            /// <summary>
            /// Initializes a new instance of the <see cref="IndexOfAnyHelper"/> struct that searches for any of the strings described by <paramref name="searchValues"/>, building the nibble shuffle tables from <see cref="ConcatenateUtf8Strings.StartBytes"/> into <paramref name="buffer"/>.<br/>
            /// <paramref name="searchValues"/> が表す文字列のいずれかを探す <see cref="IndexOfAnyHelper"/> のインスタンスを初期化し、<see cref="ConcatenateUtf8Strings.StartBytes"/> からニブル用シャッフルテーブルを <paramref name="buffer"/> 内に構築する。
            /// </summary>
            /// <param name="searchValues">The concatenated search values, which supply <see cref="ConcatenateUtf8Strings.StartBytes"/>, <see cref="ConcatenateUtf8Strings.Ranges"/> and <see cref="ConcatenateUtf8Strings.Concatenated"/>. <br/>
            /// 連結済みの検索値。<see cref="ConcatenateUtf8Strings.StartBytes"/>、<see cref="ConcatenateUtf8Strings.Ranges"/>、<see cref="ConcatenateUtf8Strings.Concatenated"/> を提供する。</param>
            /// <param name="buffer">The scratch buffer, which must be at least as long as the value returned by <see cref="GetBufferLength"/>. <br/>
            /// 作業用バッファ。<see cref="GetBufferLength"/> が返す長さ以上が必要。</param>
            public IndexOfAnyHelper(scoped in ConcatenateUtf8Strings searchValues, scoped in Span<byte> buffer)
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
                _startBytes = searchValues.StartBytes;

                if (searchValues.Count >= ShuffleThreshold)
                {
                    _isEnableShuffle = true;
                    _highNibbleTable = ref Unsafe.As<byte, Vector128<byte>>(ref buffer[alignment + sizeVector * chunkCount]);
                    _lowNibbleTable = ref Unsafe.As<byte, Vector128<byte>>(ref buffer[alignment + sizeVector * chunkCount + sizeof(Vector128<byte>) * chunkCount]);

                    var tableSpan = stackalloc byte[32];
                    var highTableSpan = &tableSpan[0];
                    var lowTableSpan = &tableSpan[16];

                    for (int chunkIndex = 0; chunkIndex < chunkCount; chunkIndex++)
                    {
                        var remainingCount = Math.Min(8, searchValues.Count - chunkIndex * 8);
                        var values = _startBytes.Slice(chunkIndex * 8, remainingCount);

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
            /// Initializes a new instance of the <see cref="IndexOfAnyHelper"/> struct that searches for any of the strings described by <paramref name="searchValues"/>, reusing the nibble shuffle tables that <see cref="Utf8SearchValues"/> has already prepared.<br/>
            /// <paramref name="searchValues"/> が表す文字列のいずれかを探す <see cref="IndexOfAnyHelper"/> のインスタンスを初期化し、<see cref="Utf8SearchValues"/> が事前に用意したニブル用シャッフルテーブルを再利用する。
            /// </summary>
            /// <param name="searchValues">The prepared search values, which supply <see cref="Utf8SearchValues.StartBytes"/>, <see cref="Utf8SearchValues.Ranges"/>, <see cref="Utf8SearchValues.Concatenated"/>, <see cref="Utf8SearchValues.HighNibbleTableSta"/> and <see cref="Utf8SearchValues.LowNibbleTableSta"/>. <br/>
            /// 事前に用意された検索値。<see cref="Utf8SearchValues.StartBytes"/>、<see cref="Utf8SearchValues.Ranges"/>、<see cref="Utf8SearchValues.Concatenated"/>、<see cref="Utf8SearchValues.HighNibbleTableSta"/>、<see cref="Utf8SearchValues.LowNibbleTableSta"/> を提供する。</param>
            /// <param name="buffer">The scratch buffer, which must be at least as long as the value returned by <see cref="GetBufferLength"/>. <br/>
            /// 作業用バッファ。<see cref="GetBufferLength"/> が返す長さ以上が必要。</param>
            public IndexOfAnyHelper(Utf8SearchValues searchValues, scoped in Span<byte> buffer)
            {
                var chunkCount = (searchValues.Count + 7) >> 3;
                var sizeVector = sizeof(Vector512<byte>);
                int alignment = sizeVector - (int)((nint)Unsafe.AsPointer(ref buffer[0]) & (sizeVector - 1));

                _searchValueChunkCount = chunkCount;
                _matchedFlags = ref Unsafe.As<byte, Vector512<byte>>(ref buffer[alignment]);
                _isEnableShuffle = false;
                _highNibbleTable = ref Unsafe.AsRef(in searchValues.HighNibbleTableSta[0]);
                _lowNibbleTable = ref Unsafe.AsRef(in searchValues.LowNibbleTableSta[0]);

                _concatenated = searchValues.Concatenated;
                _ranges = searchValues.Ranges;
                _startBytes = searchValues.StartBytes;

                if (searchValues.Count >= ShuffleThreshold)
                {
                    _isEnableShuffle = true;
                }
            }

            /// <summary>
            /// Gets the length, in bytes, of the scratch buffer an <see cref="IndexOfAnyHelper"/> needs for the given first bytes of the search values.<br/>
            /// 検索値の先頭バイトに対して <see cref="IndexOfAnyHelper"/> が必要とする作業バッファの長さ（バイト単位）を取得する。
            /// </summary>
            /// <param name="searchValuesCount">The first byte of every search length of value. <br/>
            /// 全ての検索値の先頭バイトの長さ。</param>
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
            /// Scans <paramref name="source"/> 64 bytes at a time, records which search values match at each position into <see cref="_matchedFlags"/>, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 64 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the System.Buffers.SequenceReader`1.Sequence.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private long IndexOfAnyVector512(in Utf8StringSequence source, out Utf8StringSequence readSequence, out Utf8StringSequence unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                long index = 0;
                var remainingTarget = new SequenceReader<byte>(source);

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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Remaining >= length)
                            {
                                var matchBytes = Vector512.Equals(inputVector, Vector512.Create(_startBytes[i]));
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
                                    readSequence = source.Slice(0, source.GetPosition(targetIndex, remainingTarget.Position));
                                    unreadSequence = source.Slice(source.GetPosition(targetIndex + 1, remainingTarget.Position));
                                    matchIndex = valueIndex;
                                    return index + targetIndex;
                                }

                                var sliced = remainingTarget;
                                sliced.Advance(targetIndex);

                                if (sliced.IsNext(searchValue))
                                {
                                    readSequence = source.Slice(0, source.GetPosition(targetIndex, remainingTarget.Position));
                                    unreadSequence = source.Slice(source.GetPosition(targetIndex + searchValue.Length, remainingTarget.Position));
                                    matchIndex = valueIndex;
                                    return index + targetIndex;
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget.Advance(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 64 bytes at a time, records which search values match at each position into <see cref="_matchedFlags"/>, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 64 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringMemory.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int IndexOfAnyVector512(in Utf8StringMemory source, out Utf8StringMemory readSequence, out Utf8StringMemory unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                int index = 0;
                var remainingTarget = source.AsSpan();

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector512<byte>.Zero;

                    if (processLength >= sizeof(Vector512<byte>))
                    {
                        processLength = sizeof(Vector512<byte>);
                        inputVector = Vector512.LoadUnsafe(in remainingTarget[0]);
                    }
                    else if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector512.Create(Vector256.LoadUnsafe(in remainingTarget[0]));
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector512.Create(Vector128.LoadUnsafe(in remainingTarget[0]));
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector512.Equals(inputVector, Vector512.Create(_startBytes[i]));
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
                                    index += targetIndex;
                                    readSequence = source.Slice(0, index);
                                    unreadSequence = source.Slice(index + 1);
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var sliced = remainingTarget.Slice(targetIndex);

                                if (sliced.Length >= searchValue.Length)
                                {
                                    if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                    {
                                        index += targetIndex;
                                        readSequence = source.Slice(0, index);
                                        unreadSequence = source.Slice(index + searchValue.Length);
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget = remainingTarget.Slice(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 64 bytes at a time, records which search values match at each position into <see cref="_matchedFlags"/>, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 64 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringSpan.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int IndexOfAnyVector512(Utf8StringSpan source, out Utf8StringSpan readSequence, out Utf8StringSpan unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                int index = 0;
                var remainingTarget = source.AsSpan();

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector512<byte>.Zero;

                    if (processLength >= sizeof(Vector512<byte>))
                    {
                        processLength = sizeof(Vector512<byte>);
                        inputVector = Vector512.LoadUnsafe(in remainingTarget[0]);
                    }
                    else if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector512.Create(Vector256.LoadUnsafe(in remainingTarget[0]));
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector512.Create(Vector128.LoadUnsafe(in remainingTarget[0]));
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector512.Equals(inputVector, Vector512.Create(_startBytes[i]));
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
                                    index += targetIndex;
                                    readSequence = source.Slice(0, index);
                                    unreadSequence = source.Slice(index + 1);
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var sliced = remainingTarget.Slice(targetIndex);

                                if (sliced.Length >= searchValue.Length)
                                {
                                    if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                    {
                                        index += targetIndex;
                                        readSequence = source.Slice(0, index);
                                        unreadSequence = source.Slice(index + searchValue.Length);
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget = remainingTarget.Slice(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 32 bytes at a time, records which search values match at each position into the lower half of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 32 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> の下位ハーフに記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the System.Buffers.SequenceReader`1.Sequence.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private long IndexOfAnyVector256(in Utf8StringSequence source, out Utf8StringSequence readSequence, out Utf8StringSequence unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                long index = 0;
                var remainingTarget = new SequenceReader<byte>(source);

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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Remaining >= length)
                            {
                                var matchBytes = Vector256.Equals(inputVector, Vector256.Create(_startBytes[i]));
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
                                    readSequence = source.Slice(0, source.GetPosition(targetIndex, remainingTarget.Position));
                                    unreadSequence = source.Slice(source.GetPosition(targetIndex + 1, remainingTarget.Position));
                                    matchIndex = valueIndex;
                                    return index + targetIndex;
                                }

                                var sliced = remainingTarget;
                                sliced.Advance(targetIndex);

                                if (sliced.IsNext(searchValue))
                                {
                                    readSequence = source.Slice(0, source.GetPosition(targetIndex, remainingTarget.Position));
                                    unreadSequence = source.Slice(source.GetPosition(targetIndex + searchValue.Length, remainingTarget.Position));
                                    matchIndex = valueIndex;
                                    return index + targetIndex;
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget.Advance(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 32 bytes at a time, records which search values match at each position into the lower half of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 32 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> の下位ハーフに記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringMemory.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int IndexOfAnyVector256(in Utf8StringMemory source, out Utf8StringMemory readSequence, out Utf8StringMemory unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                int index = 0;
                var remainingTarget = source.AsSpan();

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector256<byte>.Zero;

                    if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector256.LoadUnsafe(in remainingTarget[0]);
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector256.Create(Vector128.LoadUnsafe(in remainingTarget[0]));
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector256.Equals(inputVector, Vector256.Create(_startBytes[i]));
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
                                    index += targetIndex;
                                    readSequence = source.Slice(0, index);
                                    unreadSequence = source.Slice(index + 1);
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var sliced = remainingTarget.Slice(targetIndex);

                                if (sliced.Length >= searchValue.Length)
                                {
                                    if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                    {
                                        index += targetIndex;
                                        readSequence = source.Slice(0, index);
                                        unreadSequence = source.Slice(index + searchValue.Length);
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget = remainingTarget.Slice(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 32 bytes at a time, records which search values match at each position into the lower half of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 32 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> の下位ハーフに記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringSpan.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int IndexOfAnyVector256(Utf8StringSpan source, out Utf8StringSpan readSequence, out Utf8StringSpan unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                int index = 0;
                var remainingTarget = source.AsSpan();

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector256<byte>.Zero;

                    if (processLength >= sizeof(Vector256<byte>))
                    {
                        processLength = sizeof(Vector256<byte>);
                        inputVector = Vector256.LoadUnsafe(in remainingTarget[0]);
                    }
                    else if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector256.Create(Vector128.LoadUnsafe(in remainingTarget[0]));
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector256.Equals(inputVector, Vector256.Create(_startBytes[i]));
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
                                    index += targetIndex;
                                    readSequence = source.Slice(0, index);
                                    unreadSequence = source.Slice(index + 1);
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var sliced = remainingTarget.Slice(targetIndex);

                                if (sliced.Length >= searchValue.Length)
                                {
                                    if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                    {
                                        index += targetIndex;
                                        readSequence = source.Slice(0, index);
                                        unreadSequence = source.Slice(index + searchValue.Length);
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget = remainingTarget.Slice(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 16 bytes at a time, records which search values match at each position into the lower part of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 16 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> の下位部分に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the System.Buffers.SequenceReader`1.Sequence.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private long IndexOfAnyVector128(in Utf8StringSequence source, out Utf8StringSequence readSequence, out Utf8StringSequence unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                long index = 0;
                var remainingTarget = new SequenceReader<byte>(source);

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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Remaining >= length)
                            {
                                var matchBytes = Vector128.Equals(inputVector, Vector128.Create(_startBytes[i]));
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
                                    readSequence = source.Slice(0, source.GetPosition(targetIndex, remainingTarget.Position));
                                    unreadSequence = source.Slice(source.GetPosition(targetIndex + 1, remainingTarget.Position));
                                    matchIndex = valueIndex;
                                    return index + targetIndex;
                                }

                                var sliced = remainingTarget;
                                sliced.Advance(targetIndex);

                                if (sliced.IsNext(searchValue))
                                {
                                    readSequence = source.Slice(0, source.GetPosition(targetIndex, remainingTarget.Position));
                                    unreadSequence = source.Slice(source.GetPosition(targetIndex + searchValue.Length, remainingTarget.Position));
                                    matchIndex = valueIndex;
                                    return index + targetIndex;
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget.Advance(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 16 bytes at a time, records which search values match at each position into the lower part of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 16 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> の下位部分に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringMemory.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int IndexOfAnyVector128(in Utf8StringMemory source, out Utf8StringMemory readSequence, out Utf8StringMemory unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                int index = 0;
                var remainingTarget = source.AsSpan();

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector128<byte>.Zero;

                    if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector128.LoadUnsafe(in remainingTarget[0]);
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector128.Equals(inputVector, Vector128.Create(_startBytes[i]));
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
                                    index += targetIndex;
                                    readSequence = source.Slice(0, index);
                                    unreadSequence = source.Slice(index + 1);
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var sliced = remainingTarget.Slice(targetIndex);

                                if (sliced.Length >= searchValue.Length)
                                {
                                    if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                    {
                                        index += targetIndex;
                                        readSequence = source.Slice(0, index);
                                        unreadSequence = source.Slice(index + searchValue.Length);
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget = remainingTarget.Slice(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 16 bytes at a time, records which search values match at each position into the lower part of the <see cref="_matchedFlags"/> slots, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を 16 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> の下位部分に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringSpan.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int IndexOfAnyVector128(Utf8StringSpan source, out Utf8StringSpan readSequence, out Utf8StringSpan unreadSequence, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(Vector128<byte>)]);
                ulong matchedPositions = 0;
                int index = 0;
                var remainingTarget = source.AsSpan();

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    var inputVector = Vector128<byte>.Zero;

                    if (processLength >= sizeof(Vector128<byte>))
                    {
                        processLength = sizeof(Vector128<byte>);
                        inputVector = Vector128.LoadUnsafe(in remainingTarget[0]);
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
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
                        for (int i = 0; i < _startBytes.Length; i++)
                        {
                            var length = _ranges[i].End.Value - _ranges[i].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                var matchBytes = Vector128.Equals(inputVector, Vector128.Create(_startBytes[i]));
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
                                    index += targetIndex;
                                    readSequence = source.Slice(0, index);
                                    unreadSequence = source.Slice(index + 1);
                                    matchIndex = valueIndex;
                                    return index;
                                }

                                var sliced = remainingTarget.Slice(targetIndex);

                                if (sliced.Length >= searchValue.Length)
                                {
                                    if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                    {
                                        index += targetIndex;
                                        readSequence = source.Slice(0, index);
                                        unreadSequence = source.Slice(index + searchValue.Length);
                                        matchIndex = valueIndex;
                                        return index;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget = remainingTarget.Slice(processLength);
                }

                readSequence = source;
                unreadSequence = default;
                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Scans <paramref name="source"/> 8 bytes at a time with the SWAR zero-free byte comparison technique, records which search values match at each position into <see cref="_matchedFlags"/>, and verifies the whole search value at every hit position to return the first position where a search value matches completely.<br/>
            /// <paramref name="source"/> を SWAR によるゼロフリーバイト比較で 8 バイトずつ走査し、各位置でどの検索値に一致したかを <see cref="_matchedFlags"/> に記録した上で、ヒットした位置では検索値全体の一致を確認し、完全に一致した最初の位置を返す。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            [SkipLocalsInit]
            private int IndexOfAnyScalar(Utf8StringSpan source, out int matchIndex)
            {
                var buffer = (stackalloc byte[sizeof(ulong)]);
                ulong matchedPositions = 0;
                int index = 0;
                var remainingTarget = source.AsSpan();

                while (remainingTarget.Length > 0)
                {
                    var processLength = remainingTarget.Length;
                    ulong input = 0;

                    if (processLength >= sizeof(ulong))
                    {
                        processLength = sizeof(ulong);
                        input = Unsafe.ReadUnaligned<ulong>(ref MemoryMarshal.GetReference(remainingTarget));
                    }
                    else if (processLength >= sizeof(uint))
                    {
                        processLength = sizeof(uint);
                        input = Unsafe.ReadUnaligned<uint>(ref MemoryMarshal.GetReference(remainingTarget));
                    }
                    else
                    {
                        remainingTarget.CopyTo(buffer);
                        input = BinaryPrimitives.ReadUInt64LittleEndian(buffer);
                    }

                    if (!BitConverter.IsLittleEndian)
                    {
                        input = BinaryPrimitives.ReverseEndianness(input);
                    }

                    for (int chunkIndex = 0; chunkIndex < _searchValueChunkCount; chunkIndex++)
                    {
                        var remainingCount = Math.Min(8, _startBytes.Length - chunkIndex * 8);
                        var values = _startBytes.Slice(chunkIndex * 8, remainingCount);
                        ref var matchedFlags = ref Unsafe.As<Vector512<byte>, ulong>(ref Unsafe.Add(ref _matchedFlags, chunkIndex));

                        matchedFlags = 0;
                        ulong flags = 0;
                        for (int i = 0; i < remainingCount; i++)
                        {
                            int valueIndex = i + chunkIndex * 8;
                            var length = _ranges[valueIndex].End.Value - _ranges[valueIndex].Start.Value;
                            if (remainingTarget.Length >= length)
                            {
                                ulong m = input ^ (0x0101010101010101UL * values[i]);
                                var matchBytes = (m - 0x0101010101010101UL) & ~m & 0x8080808080808080UL;
                                flags |= matchBytes;
                                matchedFlags = matchedFlags | (matchBytes >> (7 - i));
                            }
                        }

                        // 各バイトのMSB（0x80）だけを抽出
                        flags &= 0x8080_8080_8080_8080UL;

                        // マジックナンバーを掛けて、各バイトのMSBを最上位バイト（ビット56〜63）に集める
                        flags *= 0x0002_0408_1020_4081UL;

                        // 最上位バイトを右シフトして下位8ビットに持ってくる
                        flags >>= 56;

                        matchedPositions |= flags;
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
                                    matchIndex = valueIndex;
                                    return index + targetIndex;
                                }

                                var sliced = remainingTarget.Slice(targetIndex);

                                if (sliced.Length >= searchValue.Length)
                                {
                                    if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                    {
                                        matchIndex = valueIndex;
                                        return index + targetIndex;
                                    }
                                }

                                valueFlags &= valueFlags - 1; // 処理した最下位ビットを消す
                            }
                        }

                        matchedPositions &= matchedPositions - 1; // 処理した位置ビットを消す
                    }

                    index += processLength;
                    remainingTarget = remainingTarget.Slice(processLength);
                }

                matchIndex = -1;
                return -1;
            }

            /// <summary>
            /// Searches <paramref name="source"/> for the first occurrence of any of the search values and reports which search value matched. The <see cref="IndexOfAnyVector512(in Utf8StringSequence, out Utf8StringSequence, out Utf8StringSequence, out int)"/> path is used when <see cref="is512Supported"/> is set, the <see cref="IndexOfAnyVector256(in Utf8StringSequence, out Utf8StringSequence, out Utf8StringSequence, out int)"/> path when only <see cref="is256Supported"/> is set, and the <see cref="IndexOfAnyVector128(in Utf8StringSequence, out Utf8StringSequence, out Utf8StringSequence, out int)"/> path otherwise.<br/>
            /// <paramref name="source"/> 内に検索値のいずれかが最初に現れる位置を探し、どの検索値に一致したかを返す。<see cref="is512Supported"/> が設定されていれば <see cref="IndexOfAnyVector512(in Utf8StringSequence, out Utf8StringSequence, out Utf8StringSequence, out int)"/> 経路、<see cref="is256Supported"/> のみが設定されていれば <see cref="IndexOfAnyVector256(in Utf8StringSequence, out Utf8StringSequence, out Utf8StringSequence, out int)"/> 経路、いずれでもなければ <see cref="IndexOfAnyVector128(in Utf8StringSequence, out Utf8StringSequence, out Utf8StringSequence, out int)"/> 経路を使用する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringSequence.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            public long IndexOfAny(in Utf8StringSequence source, out Utf8StringSequence readSequence, out Utf8StringSequence unreadSequence, out int matchIndex)
            {
                if (is512Supported)
                {
                    return IndexOfAnyVector512(source, out readSequence, out unreadSequence, out matchIndex);
                }
                else if (is256Supported)
                {
                    return IndexOfAnyVector256(source, out readSequence, out unreadSequence, out matchIndex);
                }
                else
                {
                    return IndexOfAnyVector128(source, out readSequence, out unreadSequence, out matchIndex);
                }
            }

            /// <summary>
            /// Searches <paramref name="source"/> for the first occurrence of any of the search values and reports which search value matched. The <see cref="IndexOfAnyVector512(in Utf8StringMemory, out Utf8StringMemory, out Utf8StringMemory, out int)"/> path is used when <see cref="is512Supported"/> is set, the <see cref="IndexOfAnyVector256(in Utf8StringMemory, out Utf8StringMemory, out Utf8StringMemory, out int)"/> path when only <see cref="is256Supported"/> is set, and the <see cref="IndexOfAnyVector128(in Utf8StringMemory, out Utf8StringMemory, out Utf8StringMemory, out int)"/> path otherwise.<br/>
            /// <paramref name="source"/> 内に検索値のいずれかが最初に現れる位置を探し、どの検索値に一致したかを返す。<see cref="is512Supported"/> が設定されていれば <see cref="IndexOfAnyVector512(in Utf8StringMemory, out Utf8StringMemory, out Utf8StringMemory, out int)"/> 経路、<see cref="is256Supported"/> のみが設定されていれば <see cref="IndexOfAnyVector256(in Utf8StringMemory, out Utf8StringMemory, out Utf8StringMemory, out int)"/> 経路、いずれでもなければ <see cref="IndexOfAnyVector128(in Utf8StringMemory, out Utf8StringMemory, out Utf8StringMemory, out int)"/> 経路を使用する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringSequence.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            public long IndexOfAny(in Utf8StringMemory source, out Utf8StringMemory readSequence, out Utf8StringMemory unreadSequence, out int matchIndex)
            {
                if (is512Supported)
                {
                    return IndexOfAnyVector512(source, out readSequence, out unreadSequence, out matchIndex);
                }
                else if (is256Supported)
                {
                    return IndexOfAnyVector256(source, out readSequence, out unreadSequence, out matchIndex);
                }
                else
                {
                    return IndexOfAnyVector128(source, out readSequence, out unreadSequence, out matchIndex);
                }
            }

            /// <summary>
            /// Searches <paramref name="source"/> for the first occurrence of any of the search values and reports which search value matched. The <see cref="IndexOfAnyVector512(Utf8StringSpan, out Utf8StringSpan, out Utf8StringSpan, out int)"/> path is used when <see cref="is512Supported"/> is set, the <see cref="IndexOfAnyVector256(Utf8StringSpan, out Utf8StringSpan, out Utf8StringSpan, out int)"/> path when only <see cref="is256Supported"/> is set, and the <see cref="IndexOfAnyVector128(Utf8StringSpan, out Utf8StringSpan, out Utf8StringSpan, out int)"/> path otherwise.<br/>
            /// <paramref name="source"/> 内に検索値のいずれかが最初に現れる位置を探し、どの検索値に一致したかを返す。<see cref="is512Supported"/> が設定されていれば <see cref="IndexOfAnyVector512(Utf8StringSpan, out Utf8StringSpan, out Utf8StringSpan, out int)"/> 経路、<see cref="is256Supported"/> のみが設定されていれば <see cref="IndexOfAnyVector256(Utf8StringSpan, out Utf8StringSpan, out Utf8StringSpan, out int)"/> 経路、いずれでもなければ <see cref="IndexOfAnyVector128(Utf8StringSpan, out Utf8StringSpan, out Utf8StringSpan, out int)"/> 経路を使用する。
            /// </summary>
            /// <param name="source">The UTF-8 data to search. <br/>
            /// 探索対象の UTF-8 データ。</param>
            /// <param name="readSequence">When the method returns, contains the data read.</param>
            /// <param name="unreadSequence">The unread portion of the Utf8StringSpan.</param>
            /// <param name="matchIndex">When this method returns, the index of the matched search value within the search values, or -1 if nothing matched. <br/>
            /// このメソッドが返るとき、検索値集合の中の一致した検索値のインデックス。一致しなかった場合は -1。</param>
            /// <returns>The index, within <paramref name="source"/>, at which a search value matches completely, or -1 if nothing matched. <br/>
            /// <paramref name="source"/> 内で検索値が完全に一致した位置。一致しなかった場合は -1。</returns>
            public int IndexOfAny(Utf8StringSpan source, out Utf8StringSpan readSequence, out Utf8StringSpan unreadSequence, out int matchIndex)
            {
                if (is512Supported)
                {
                    return IndexOfAnyVector512(source, out readSequence, out unreadSequence, out matchIndex);
                }
                else if (is256Supported)
                {
                    return IndexOfAnyVector256(source, out readSequence, out unreadSequence, out matchIndex);
                }
                else
                {
                    return IndexOfAnyVector128(source, out readSequence, out unreadSequence, out matchIndex);
                }
            }
        }
        #endregion

        #region SplitAny用
        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定されたバイト値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The ReadOnlySpan to search. / 検索対象の ReadOnlySpan。</param>
        /// <param name="searchValues">The byte values to search for. / 検索するバイト値。</param>
        /// <param name="readSequence">When the method returns, contains the data read.</param>
        /// <param name="unreadSequence">The unread portion of the System.Buffers.SequenceReader`1.Sequence.</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        internal static long IndexOfAny(in Utf8StringSequence source, scoped ReadOnlySpan<byte> searchValues, out Utf8StringSequence readSequence, out Utf8StringSequence unreadSequence)
        {
            var reader = new SequenceReader<byte>(source);

            while (!reader.End)
            {
                var span = reader.UnreadSpan;
                var index = span.IndexOfAny(searchValues);

                if (index >= 0)
                {
                    readSequence = source.Slice(0, source.GetPosition(index, reader.Position));
                    unreadSequence = source.Slice(source.GetPosition(1 + index, reader.Position));
                    return reader.Consumed + index;
                }

                reader.Advance(span.Length);
            }

            readSequence = source;
            unreadSequence = default;
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定されたバイト値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The ReadOnlySpan to search. / 検索対象の ReadOnlySpan。</param>
        /// <param name="searchValues">The byte values to search for. / 検索するバイト値。</param>
        /// <param name="readSequence">When the method returns, contains the data read.</param>
        /// <param name="unreadSequence">The unread portion of the System.Buffers.SequenceReader`1.Sequence.</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        internal static long IndexOfAny(in Utf8StringSequence source, SearchValues<byte> searchValues, out Utf8StringSequence readSequence, out Utf8StringSequence unreadSequence)
        {
            var reader = new SequenceReader<byte>(source);

            if (reader.TryAdvanceToAny(searchValues, advancePastDelimiter: false))
            {
                readSequence = source.Slice(0, reader.Position);
                unreadSequence = source.Slice(source.GetPosition(1, reader.Position));
                return reader.Consumed;
            }
            readSequence = source;
            unreadSequence = default;
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定されたバイト値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The ReadOnlySpan to search. / 検索対象の ReadOnlySpan。</param>
        /// <param name="searchValues">The byte values to search for. / 検索するバイト値。</param>
        /// <param name="readSequence">When the method returns, contains the data read.</param>
        /// <param name="unreadSequence">The unread portion of the System.Buffers.SequenceReader`1.Sequence.</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        internal static long IndexOfAny(in Utf8StringMemory source, scoped ReadOnlySpan<byte> searchValues, out Utf8StringMemory readSequence, out Utf8StringMemory unreadSequence)
        {
            var index = source.Span.IndexOfAny(searchValues);
            if (index >= 0)
            {
                readSequence = source.Slice(0, index);
                unreadSequence = source.Slice(index + 1);
                return index;
            }
            readSequence = source;
            unreadSequence = default;
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定されたバイト値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The ReadOnlySpan to search. / 検索対象の ReadOnlySpan。</param>
        /// <param name="searchValues">The byte values to search for. / 検索するバイト値。</param>
        /// <param name="readSequence">When the method returns, contains the data read.</param>
        /// <param name="unreadSequence">The unread portion of the System.Buffers.SequenceReader`1.Sequence.</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        internal static long IndexOfAny(in Utf8StringMemory source, SearchValues<byte> searchValues, out Utf8StringMemory readSequence, out Utf8StringMemory unreadSequence)
        {
            var index = source.AsSpan().IndexOfAny(searchValues);
            if (index >= 0)
            {
                readSequence = source.Slice(0, index);
                unreadSequence = source.Slice(index + 1);
                return index;
            }
            readSequence = source;
            unreadSequence = default;
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定されたバイト値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The ReadOnlySpan to search. / 検索対象の ReadOnlySpan。</param>
        /// <param name="searchValues">The byte values to search for. / 検索するバイト値。</param>
        /// <param name="readSequence">When the method returns, contains the data read.</param>
        /// <param name="unreadSequence">The unread portion of the Utf8StringSpan.</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        internal static int IndexOfAny(Utf8StringSpan source, scoped ReadOnlySpan<byte> searchValues, out Utf8StringSpan readSequence, out Utf8StringSpan unreadSequence)
        {
            var index = source.AsSpan().IndexOfAny(searchValues);
            if (index >= 0)
            {
                readSequence = source.Slice(0, index);
                unreadSequence = source.Slice(index + 1);
                return index;
            }
            readSequence = source;
            unreadSequence = default;
            return -1;
        }
        #endregion

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long IndexOfAny(in Utf8StringSequence source, in ReadOnlySpan<char> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return IndexOfAny(in source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int IndexOfAny(Utf8StringSpan source, in ReadOnlySpan<char> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return IndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long IndexOfAny(in Utf8StringSequence source, in ReadOnlySpan<Rune> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return IndexOfAny(in source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int IndexOfAny(Utf8StringSpan source, in ReadOnlySpan<Rune> searchValues, out int matchIndex)
        {
            if (searchValues.Length <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return IndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long IndexOfAny(in Utf8StringSequence source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchIndex)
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
                    return 0;
                }
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return IndexOfAny(in source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The character values to search for. / 検索する文字値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int IndexOfAny(Utf8StringSpan source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchIndex)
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
                    return 0;
                }
            }

            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return IndexOfAny(source, in concatenate, out matchIndex);
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The reusable search values produced by <see cref="Utf8SearchValues"/>. <br/>
        /// <see cref="Utf8SearchValues"/> が生成した再利用可能な検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long IndexOfAny(in Utf8StringSequence source, Utf8SearchValues searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            if (source.Length >= 32 || searchValues.Count > 16)
            {
                var bufferLength = IndexOfAnyHelper.GetBufferLength(searchValues.Count);
                using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
                var helper = new IndexOfAnyHelper(searchValues, buffer.Span);
                return helper.IndexOfAny(source, out _, out _, out matchIndex);
            }
            else
            {
                var buffer = (stackalloc byte[(int)source.Length]);
                source.CopyTo(buffer);
                return IndexOfAnyShort(buffer, searchValues, out matchIndex);
            }
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The reusable search values produced by <see cref="Utf8SearchValues"/>. <br/>
        /// <see cref="Utf8SearchValues"/> が生成した再利用可能な検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int IndexOfAny(Utf8StringSpan source, Utf8SearchValues searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            if (source.Length >= 32 || searchValues.Count > 16)
            {
                var bufferLength = IndexOfAnyHelper.GetBufferLength(searchValues.Count);
                using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
                var helper = new IndexOfAnyHelper(searchValues, buffer.Span);
                return helper.IndexOfAny(source, out _, out _, out matchIndex);
            }
            else
            {
                return IndexOfAnyShort(source, searchValues, out matchIndex);
            }
        }

        [SkipLocalsInit]
        private static int IndexOfAnyShort(Utf8StringSpan source, Utf8SearchValues searchValues, out int matchIndex)
        {
            var buffer = (stackalloc byte[16]);
            var startBytes = searchValues.StartBytes;
            startBytes.Slice(0, searchValues.Count).CopyTo(buffer);
            var searchVector = Vector128.LoadUnsafe(in buffer[0]);

            for (int j = 0; j < source.Length; j++)
            {
                var target = Vector128.Create(source[j]);

                var ans = Vector128.Equals(searchVector, target);

                if (!Vector128.EqualsAll(ans, Vector128<byte>.Zero))
                {
                    for (int k = 0; k < searchValues.Count; k++)
                    {
                        if (ans.GetElement(k) != 0)
                        {
                            var searchValue = searchValues.Concatenated[searchValues.Ranges[k]];

                            if (searchValue.Length == 1)
                            {
                                matchIndex = k;
                                return j;
                            }

                            var sliced = source.Slice(j);

                            if (sliced.Length >= searchValue.Length)
                            {
                                if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                {
                                    matchIndex = k;
                                    return j;
                                }
                            }
                        }
                    }
                }
            }

            matchIndex = -1;
            return -1;
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings in <paramref name="searchValues"/> and reports which string matched. The strings are concatenated into a scratch buffer by <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{Byte})"/> before the search starts.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> のいずれかの文字列が最初に現れる位置を探し、どの文字列に一致したかを返す。探索の前に <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{Byte})"/> により検索値を作業バッファへ連結する。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The strings to look for. <br/>
        /// 探索する文字列の集合。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long IndexOfAny(in Utf8StringSequence source, scoped in Utf8StringMultiSpan searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            if (source.Length >= 64)
            {
                var bufferLength1 = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
                var bufferLength2 = IndexOfAnyHelper.GetBufferLength(searchValues.Count);
                using var buffer = new BytesAllocator(bufferLength1 + bufferLength2, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
                var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer.Span.Slice(0, bufferLength1));
                var helper = new IndexOfAnyHelper(concatenate, buffer.Span.Slice(bufferLength1));
                return helper.IndexOfAny(source, out _, out _, out matchIndex);
            }
            else
            {
                var buffer = (stackalloc byte[(int)source.Length]);
                source.CopyTo(buffer);
                return IndexOfAnyShort(buffer, searchValues, out matchIndex);
            }
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings in <paramref name="searchValues"/> and reports which string matched. The strings are concatenated into a scratch buffer by <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{Byte})"/> before the search starts.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> のいずれかの文字列が最初に現れる位置を探し、どの文字列に一致したかを返す。探索の前に <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{Byte})"/> により検索値を作業バッファへ連結する。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The strings to look for. <br/>
        /// 探索する文字列の集合。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int IndexOfAny(Utf8StringSpan source, scoped in Utf8StringMultiSpan searchValues, out int matchIndex)
        {
            if (searchValues.Count <= 0)
            {
                matchIndex = -1;
                return -1;
            }

            if (source.Length >= 64)
            {
                var bufferLength1 = ConcatenateUtf8Strings.GetBufferLength(in searchValues);
                using var buffer1 = new BytesAllocator(bufferLength1, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
                var concatenate = ConcatenateUtf8Strings.Create(in searchValues, buffer1.Span);
                var bufferLength2 = IndexOfAnyHelper.GetBufferLength(searchValues.Count);
                using var buffer2 = new BytesAllocator(bufferLength2, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
                var helper = new IndexOfAnyHelper(concatenate, buffer2.Span);
                return helper.IndexOfAny(source, out _, out _, out matchIndex);
            }
            else
            {
                return IndexOfAnyShort(source, searchValues, out matchIndex);
            }
        }

        [SkipLocalsInit]
        private static int IndexOfAnyShort(Utf8StringSpan source, scoped in Utf8StringMultiSpan searchValues, out int matchIndex)
        {
            var searchVector = Vector128.LoadUnsafe(in searchValues.StartBytes[0]);

            for (int j = 0; j < source.Length; j++)
            {
                var target = Vector128.Create(source[j]);

                var ans = Vector128.Equals(searchVector, target);

                if (!Vector128.EqualsAll(ans, Vector128<byte>.Zero))
                {
                    for (int k = 0; k < searchValues.Count; k++)
                    {
                        if (ans.GetElement(k) != 0)
                        {
                            var searchValue = searchValues[k];

                            if (searchValue.Length == 1)
                            {
                                matchIndex = k;
                                return j;
                            }

                            var sliced = source.Slice(j);

                            if (sliced.Length >= searchValue.Length)
                            {
                                if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                {
                                    matchIndex = k;
                                    return j;
                                }
                            }
                        }
                    }
                }
            }

            matchIndex = -1;
            return -1;
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values produced by <see cref="ConcatenateUtf8Strings"/>. <br/>
        /// <see cref="ConcatenateUtf8Strings"/> が生成した連結済みの検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static long IndexOfAny(in Utf8StringSequence source, in ConcatenateUtf8Strings searchValues, out int matchIndex)
        {
            if (source.Length >= 64 || searchValues.Count > 16)
            {
                var bufferLength = IndexOfAnyHelper.GetBufferLength(searchValues.Count);
                using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
                var helper = new IndexOfAnyHelper(searchValues, buffer.Span);
                return helper.IndexOfAny(source, out _, out _, out matchIndex);
            }
            else
            {
                var buffer = (stackalloc byte[(int)source.Length]);
                source.CopyTo(buffer);
                return IndexOfAnyShort(buffer, searchValues, out matchIndex);
            }
        }

        /// <summary>
        /// Searches <paramref name="source"/> for the first occurrence of any of the strings held by <paramref name="searchValues"/> and reports which string matched.<br/>
        /// <paramref name="source"/> 内に <paramref name="searchValues"/> が保持する文字列のいずれかが最初に現れる位置を探し、どの文字列に一致したかを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 探索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values produced by <see cref="ConcatenateUtf8Strings"/>. <br/>
        /// <see cref="ConcatenateUtf8Strings"/> が生成した連結済みの検索値。</param>
        /// <param name="matchIndex">When this method returns, the index of the matched string within <paramref name="searchValues"/>, or -1 if nothing matched. <br/>
        /// このメソッドが返るとき、<paramref name="searchValues"/> 内の一致した文字列のインデックス。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="source"/>, at which a string from <paramref name="searchValues"/> matches completely, or -1 if <paramref name="searchValues"/> is empty or nothing matched. <br/>
        /// <paramref name="source"/> 内で <paramref name="searchValues"/> の文字列が完全に一致した位置。<paramref name="searchValues"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int IndexOfAny(Utf8StringSpan source, in ConcatenateUtf8Strings searchValues, out int matchIndex)
        {
            if (source.Length >= 64 || searchValues.Count > 16)
            {
                var bufferLength = IndexOfAnyHelper.GetBufferLength(searchValues.Count);
                using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
                var helper = new IndexOfAnyHelper(searchValues, buffer.Span);
                return helper.IndexOfAny(source, out _, out _, out matchIndex);
            }
            else
            {
                return IndexOfAnyShort(source, searchValues, out matchIndex);
            }
        }

        [SkipLocalsInit]
        private static int IndexOfAnyShort(Utf8StringSpan source, in ConcatenateUtf8Strings searchValues, out int matchIndex)
        {
            var buffer = (stackalloc byte[16]);
            var startBytes = searchValues.StartBytes;
            startBytes.Slice(0, searchValues.Count).CopyTo(buffer);
            var searchVector = Vector128.LoadUnsafe(in buffer[0]);

            for (int j = 0; j < source.Length; j++)
            {
                var target = Vector128.Create(source[j]);

                var ans = Vector128.Equals(searchVector, target);

                if (!Vector128.EqualsAll(ans, Vector128<byte>.Zero))
                {
                    for (int k = 0; k < searchValues.Count; k++)
                    {
                        if (ans.GetElement(k) != 0)
                        {
                            var searchValue = searchValues.Concatenated[searchValues.Ranges[k]];

                            if (searchValue.Length == 1)
                            {
                                matchIndex = k;
                                return j;
                            }

                            var sliced = source.Slice(j);

                            if (sliced.Length >= searchValue.Length)
                            {
                                if (sliced.Slice(0, searchValue.Length).SequenceEqual(searchValue))
                                {
                                    matchIndex = k;
                                    return j;
                                }
                            }
                        }
                    }
                }
            }

            matchIndex = -1;
            return -1;
        }

    }
}

