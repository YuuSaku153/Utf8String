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
        /// <summary>
        /// Returns the last byte of <paramref name="source"/> by slicing the sequence down to its final byte and
        /// reading that byte from the first span of the slice.<br/>
        /// シーケンスを最後の 1 バイトまで切り詰め、そのスライス先頭のスパンから読み取ることで
        /// <paramref name="source"/> の末尾バイトを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to read. It must not be empty.<br/>
        /// 読み取る対象の UTF-8 データ。空であってはならない。</param>
        /// <returns>The last byte of <paramref name="source"/>.<br/>
        /// <paramref name="source"/> の末尾バイト。</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="source"/> is empty, because the
        /// start offset given to <see cref="ReadOnlySequence{T}.Slice(long)"/> is then -1.<br/>
        /// <paramref name="source"/> が空の場合、<see cref="ReadOnlySequence{T}.Slice(long)"/> に渡す開始オフセットが
        /// -1 になるためスローされます。</exception>
        [SkipLocalsInit]
        private static byte GetSequenceLastValue(in Utf8StringSequence source)
        {
            var sequence = source.AsSequence().Slice(source.Length - 1);
            return sequence.FirstSpan[0];
        }

        /// <summary>
        /// Compares the last byte of <paramref name="source"/>, read by <see cref="GetSequenceLastValue"/>, with every
        /// byte of <paramref name="searchValues"/> and returns the index of the first entry that holds the same
        /// byte.<br/>
        /// <see cref="GetSequenceLastValue"/> で読み取った <paramref name="source"/> の末尾バイトを
        /// <paramref name="searchValues"/> の各バイトと比較し、同じバイトを持つ最初の要素のインデックスを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to test. Only its last byte is read.<br/>
        /// 判定対象の UTF-8 データ。末尾バイトのみが読み込まれる。</param>
        /// <param name="searchValues">The last byte of every search value.<br/>
        /// 各検索値の末尾バイト。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the first entry whose byte equals the last
        /// byte of <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.<br/>
        /// <paramref name="source"/> の末尾バイトと等しいバイトを持つ最初の要素の、<paramref name="searchValues"/>
        /// 内のインデックス。<paramref name="source"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int EndsWithAny(in Utf8StringSequence source, in ReadOnlySpan<byte> searchValues)
        {
            if (!source.IsEmpty)
            {
                var sequence = source.AsSequence().Slice(source.Length - 1);
                byte lastByte = sequence.FirstSpan[0];
                return searchValues.IndexOf(lastByte);
            }

            return -1;
        }

        /// <summary>
        /// Encodes every <see cref="char"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built
        /// by <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> and returns the
        /// index of the longest encoded search value that matches the end of <paramref name="source"/>. The search
        /// values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="char"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="char"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="char"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="EncoderFallbackException">Thrown when a <see cref="char"/> of
        /// <paramref name="searchValues"/> cannot be encoded as UTF-8.<br/>
        /// <paramref name="searchValues"/> の <see cref="char"/> を UTF-8 にエンコードできない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(in Utf8StringSequence source, in ReadOnlySpan<char> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Encodes every <see cref="Rune"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built
        /// by <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> and
        /// returns the index of the longest encoded search value that matches the end of
        /// <paramref name="source"/>. The search values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="Rune"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="Rune"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="Rune"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="ArgumentException">Thrown when a <see cref="Rune"/> of
        /// <paramref name="searchValues"/> is not a valid Unicode scalar value.<br/>
        /// <paramref name="searchValues"/> の <see cref="Rune"/> が有効な Unicode スカラー値でない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(in Utf8StringSequence source, in ReadOnlySpan<Rune> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes of every <see cref="Utf8StringMemory"/> of <paramref name="searchValues"/> into a
        /// temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// and returns the index of the longest search value that matches the end of <paramref name="source"/>. The
        /// search values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// を使って <paramref name="searchValues"/> の各 <see cref="Utf8StringMemory"/> の UTF-8 バイトを一時バッファに
        /// コピーし、<paramref name="source"/> の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから
        /// 比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values as <see cref="Utf8StringMemory"/> entries.<br/>
        /// <see cref="Utf8StringMemory"/> として保持された検索値。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched. It is 0 when the matched search value is empty.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。一致した検索値が空の
        /// 場合は 0。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.EndsWith(string)"/>, so when no longer search value matches, the index of an empty search
        /// value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.EndsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(in Utf8StringSequence source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(in source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes held by <paramref name="searchValues"/> into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> and returns the index of the
        /// longest search value that matches the end of <paramref name="source"/>. The search values are compared from
        /// the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> が保持する UTF-8 バイトを一時バッファにコピーし、<paramref name="source"/>
        /// の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The container of the search values.<br/>
        /// 検索値のコンテナ。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched. <see cref="Utf8StringMultiSpan"/> rejects empty search
        /// values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。<see cref="Utf8StringMultiSpan"/> は空の検索値を許可しないため、ここで長さ 0 の
        /// 一致は発生しない。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(in Utf8StringSequence source, scoped in Utf8StringMultiSpan searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(in source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Broadcasts the last byte of <paramref name="source"/>, read by <see cref="GetSequenceLastValue"/>, into a
        /// <see cref="Vector128{T}"/> to test every <see cref="Utf8SearchValues.EndBytes"/> entry at once, then
        /// verifies the whole search value taken from <see cref="Utf8SearchValues.Concatenated"/> using
        /// <see cref="Utf8SearchValues.Ranges"/>, and returns the index of the longest search value that matches the
        /// end of <paramref name="source"/>. Only the last <see cref="Utf8SearchValues.MaxLength"/> bytes of
        /// <paramref name="source"/> are kept for the comparison and the candidate lengths are compared from the
        /// longest one.<br/>
        /// <see cref="GetSequenceLastValue"/> で読み取った <paramref name="source"/> の末尾バイトを
        /// <see cref="Vector128{T}"/> に複製してすべての <see cref="Utf8SearchValues.EndBytes"/> を一度に検証し、
        /// ヒットした位置では <see cref="Utf8SearchValues.Ranges"/> を使って
        /// <see cref="Utf8SearchValues.Concatenated"/> から検索値全体の一致を確認し、<paramref name="source"/> の末尾に
        /// 一致する最長の検索値のインデックスを返す。比較に使うのは <paramref name="source"/> の末尾
        /// <see cref="Utf8SearchValues.MaxLength"/> バイトまでで、候補の長さは長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The prepared search values, which supply
        /// <see cref="Utf8SearchValues.EndBytes"/>, <see cref="Utf8SearchValues.Ranges"/> and
        /// <see cref="Utf8SearchValues.Concatenated"/>.<br/>
        /// 事前に用意された検索値。<see cref="Utf8SearchValues.EndBytes"/>、
        /// <see cref="Utf8SearchValues.Ranges"/>、<see cref="Utf8SearchValues.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.
        /// <see cref="Utf8SearchValues"/> rejects empty search values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// <paramref name="source"/> が空、または一致しなかった場合は -1。<see cref="Utf8SearchValues"/> は空の検索値を
        /// 許可しないため、ここで長さ 0 の一致は発生しない。</returns>
        [SkipLocalsInit]
        internal static int EndsWithAny(in Utf8StringSequence source, Utf8SearchValues searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var endBytes = searchValues.EndBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(endBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;
            var sequence = source.AsSequence().Slice(source.Length - Math.Min(source.Length, searchValues.MaxLength));

            if (sequence.Length > 0)
            {
                var lastByte = GetSequenceLastValue(sequence);
                var target = Vector128.Create(lastByte);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    endBytes.Slice(i, Math.Min(16, endBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, endBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.EndsWith と
                    // 同じく常に一致とみなすため、長さ 0 の候補は SIMD の結果に関係なく候補に入れる。
                    matchPositions[i] = length == 0 ? (byte)1 : matchPositions[i];
                }

                do
                {
                    next = int.MinValue;

                    for (int i = 0; i < matchPositions.Length; i++)
                    {
                        if (matchPositions[i] != 0)
                        {
                            var length = ranges[i].End.Value - ranges[i].Start.Value;

                            if (max == length)
                            {
                                if (length <= 1)
                                {
                                    matchLength = length;
                                    return i;
                                }

                                if (sequence.Length >= length)
                                {
                                    var searchValue = searchValues.Concatenated[ranges[i]];
                                    if (sequence.Slice(sequence.Length - length, length).SequenceEqual(searchValue))
                                    {
                                        matchLength = length;
                                        return i;
                                    }
                                }
                            }
                            else if (max > length)
                            {
                                next = Math.Max(next, length);
                            }
                        }
                    }

                    max = next;
                }
                while (next != int.MinValue);
            }
            else
            {
                // source が空のときは SIMD を実行しないが、空の検索値は string.EndsWith と同じく一致する。
                for (int i = 0; i < ranges.Length; i++)
                {
                    if (ranges[i].End.Value - ranges[i].Start.Value == 0)
                    {
                        matchLength = 0;
                        return i;
                    }
                }
            }

            matchLength = -1;
            return -1;
        }

        /// <summary>
        /// Broadcasts the last byte of <paramref name="source"/>, read by <see cref="GetSequenceLastValue"/>, into a
        /// <see cref="Vector128{T}"/> to test every <see cref="ConcatenateUtf8Strings.EndBytes"/> entry at once, then
        /// verifies the whole search value taken from <see cref="ConcatenateUtf8Strings.Concatenated"/> using
        /// <see cref="ConcatenateUtf8Strings.Ranges"/>, and returns the index of the longest search value that matches
        /// the end of <paramref name="source"/>. Only the last <see cref="ConcatenateUtf8Strings.MaxLength"/> bytes of
        /// <paramref name="source"/> are kept for the comparison and the candidate lengths are compared from the
        /// longest one.<br/>
        /// <see cref="GetSequenceLastValue"/> で読み取った <paramref name="source"/> の末尾バイトを
        /// <see cref="Vector128{T}"/> に複製してすべての <see cref="ConcatenateUtf8Strings.EndBytes"/> を一度に検証し、
        /// ヒットした位置では <see cref="ConcatenateUtf8Strings.Ranges"/> を使って
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/> の検索値全体の一致を確認し、<paramref name="source"/> の
        /// 末尾に一致する最長の検索値のインデックスを返す。比較に使うのは <paramref name="source"/> の末尾
        /// <see cref="ConcatenateUtf8Strings.MaxLength"/> バイトまでで、候補の長さは長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values, which supply
        /// <see cref="ConcatenateUtf8Strings.EndBytes"/>, <see cref="ConcatenateUtf8Strings.Ranges"/> and
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/>.<br/>
        /// 連結済みの検索値。<see cref="ConcatenateUtf8Strings.EndBytes"/>、
        /// <see cref="ConcatenateUtf8Strings.Ranges"/>、<see cref="ConcatenateUtf8Strings.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched. It is 0 when the matched search value is empty.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。一致した検索値が空の
        /// 場合は 0。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.EndsWith(string)"/>, so when no longer search value matches, the index of an empty search
        /// value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.EndsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        [SkipLocalsInit]
        internal static int EndsWithAny(in Utf8StringSequence source, in ConcatenateUtf8Strings searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var endBytes = searchValues.EndBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(endBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;
            var sequence = source.AsSequence().Slice(source.Length - Math.Min(source.Length, searchValues.MaxLength));

            if (sequence.Length > 0)
            {
                var lastByte = GetSequenceLastValue(sequence);
                var target = Vector128.Create(lastByte);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    endBytes.Slice(i, Math.Min(16, endBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, endBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.EndsWith と
                    // 同じく常に一致とみなすため、長さ 0 の候補は SIMD の結果に関係なく候補に入れる。
                    matchPositions[i] = length == 0 ? (byte)1 : matchPositions[i];
                }

                do
                {
                    next = int.MinValue;

                    for (int i = 0; i < matchPositions.Length; i++)
                    {
                        if (matchPositions[i] != 0)
                        {
                            var length = ranges[i].End.Value - ranges[i].Start.Value;

                            if (max == length)
                            {
                                if (length <= 1)
                                {
                                    matchLength = length;
                                    return i;
                                }

                                if (sequence.Length >= length)
                                {
                                    var searchValue = searchValues.Concatenated[ranges[i]];
                                    if (sequence.Slice(sequence.Length - length, length).SequenceEqual(searchValue))
                                    {
                                        matchLength = length;
                                        return i;
                                    }
                                }
                            }
                            else if (max > length)
                            {
                                next = Math.Max(next, length);
                            }
                        }
                    }

                    max = next;
                }
                while (next != int.MinValue);
            }
            else
            {
                // source が空のときは SIMD を実行しないが、空の検索値は string.EndsWith と同じく一致する。
                for (int i = 0; i < ranges.Length; i++)
                {
                    if (ranges[i].End.Value - ranges[i].Start.Value == 0)
                    {
                        matchLength = 0;
                        return i;
                    }
                }
            }

            matchLength = -1;
            return -1;
        }

        /// <summary>
        /// Compares the last byte of <paramref name="source"/> with every byte of
        /// <paramref name="searchValues"/> and returns the index of the first entry that holds the same byte.<br/>
        /// <paramref name="source"/> の末尾バイトを <paramref name="searchValues"/> の各バイトと比較し、同じバイトを
        /// 持つ最初の要素のインデックスを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to test. Only its last byte is read.<br/>
        /// 判定対象の UTF-8 データ。末尾バイトのみが読み込まれる。</param>
        /// <param name="searchValues">The last byte of every search value.<br/>
        /// 各検索値の末尾バイト。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the first entry whose byte equals the last
        /// byte of <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.<br/>
        /// <paramref name="source"/> の末尾バイトと等しいバイトを持つ最初の要素の、<paramref name="searchValues"/>
        /// 内のインデックス。<paramref name="source"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int EndsWithAny(Utf8StringSpan source, in ReadOnlySpan<byte> searchValues)
        {
            if (!source.IsEmpty)
            {
                byte lastByte = source[^1];
                return searchValues.IndexOf(lastByte);
            }

            return -1;
        }

        /// <summary>
        /// Encodes every <see cref="char"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built
        /// by <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> and returns the
        /// index of the longest encoded search value that matches the end of <paramref name="source"/>. The search
        /// values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="char"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="char"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="char"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="EncoderFallbackException">Thrown when a <see cref="char"/> of
        /// <paramref name="searchValues"/> cannot be encoded as UTF-8.<br/>
        /// <paramref name="searchValues"/> の <see cref="char"/> を UTF-8 にエンコードできない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(Utf8StringSpan source, in ReadOnlySpan<char> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Encodes every <see cref="Rune"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built
        /// by <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> and
        /// returns the index of the longest encoded search value that matches the end of
        /// <paramref name="source"/>. The search values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="Rune"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="Rune"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="Rune"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="ArgumentException">Thrown when a <see cref="Rune"/> of
        /// <paramref name="searchValues"/> is not a valid Unicode scalar value.<br/>
        /// <paramref name="searchValues"/> の <see cref="Rune"/> が有効な Unicode スカラー値でない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(Utf8StringSpan source, in ReadOnlySpan<Rune> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes of every <see cref="Utf8StringMemory"/> of <paramref name="searchValues"/> into a
        /// temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// and returns the index of the longest search value that matches the end of <paramref name="source"/>. The
        /// search values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// を使って <paramref name="searchValues"/> の各 <see cref="Utf8StringMemory"/> の UTF-8 バイトを一時バッファに
        /// コピーし、<paramref name="source"/> の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから
        /// 比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values as <see cref="Utf8StringMemory"/> entries.<br/>
        /// <see cref="Utf8StringMemory"/> として保持された検索値。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched. It is 0 when the matched search value is empty.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。一致した検索値が空の
        /// 場合は 0。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.EndsWith(string)"/>, so when no longer search value matches, the index of an empty search
        /// value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.EndsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(Utf8StringSpan source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes held by <paramref name="searchValues"/> into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> and returns the index of the
        /// longest search value that matches the end of <paramref name="source"/>. The search values are compared from
        /// the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> が保持する UTF-8 バイトを一時バッファにコピーし、<paramref name="source"/>
        /// の末尾に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The container of the search values.<br/>
        /// 検索値のコンテナ。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched. <see cref="Utf8StringMultiSpan"/> rejects empty search
        /// values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。<see cref="Utf8StringMultiSpan"/> は空の検索値を許可しないため、ここで長さ 0 の
        /// 一致は発生しない。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int EndsWithAny(Utf8StringSpan source, scoped in Utf8StringMultiSpan searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return EndsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Broadcasts the last byte of <paramref name="source"/> into a <see cref="Vector128{T}"/> to test every
        /// <see cref="Utf8SearchValues.EndBytes"/> entry at once, then verifies the whole search value taken from
        /// <see cref="Utf8SearchValues.Concatenated"/> using <see cref="Utf8SearchValues.Ranges"/>, and returns the
        /// index of the longest search value that matches the end of <paramref name="source"/>. The candidate lengths
        /// are compared from the longest one.<br/>
        /// <paramref name="source"/> の末尾バイトを <see cref="Vector128{T}"/> に複製してすべての
        /// <see cref="Utf8SearchValues.EndBytes"/> を一度に検証し、ヒットした位置では
        /// <see cref="Utf8SearchValues.Ranges"/> を使って <see cref="Utf8SearchValues.Concatenated"/> から検索値全体の
        /// 一致を確認し、<paramref name="source"/> の末尾に一致する最長の検索値のインデックスを返す。候補の長さは
        /// 長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The prepared search values, which supply
        /// <see cref="Utf8SearchValues.EndBytes"/>, <see cref="Utf8SearchValues.Ranges"/> and
        /// <see cref="Utf8SearchValues.Concatenated"/>.<br/>
        /// 事前に用意された検索値。<see cref="Utf8SearchValues.EndBytes"/>、
        /// <see cref="Utf8SearchValues.Ranges"/>、<see cref="Utf8SearchValues.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.
        /// <see cref="Utf8SearchValues"/> rejects empty search values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// <paramref name="source"/> が空、または一致しなかった場合は -1。<see cref="Utf8SearchValues"/> は空の検索値を
        /// 許可しないため、ここで長さ 0 の一致は発生しない。</returns>
        [SkipLocalsInit]
        internal static int EndsWithAny(Utf8StringSpan source, Utf8SearchValues searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var endBytes = searchValues.EndBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(endBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;

            if (source.Length > 0)
            {
                var target = Vector128.Create(source[^1]);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    endBytes.Slice(i, Math.Min(16, endBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, endBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.EndsWith と
                    // 同じく常に一致とみなすため、長さ 0 の候補は SIMD の結果に関係なく候補に入れる。
                    matchPositions[i] = length == 0 ? (byte)1 : matchPositions[i];
                }

                do
                {
                    next = int.MinValue;

                    for (int i = 0; i < matchPositions.Length; i++)
                    {
                        if (matchPositions[i] != 0)
                        {
                            var length = ranges[i].End.Value - ranges[i].Start.Value;

                            if (max == length)
                            {
                                if (length <= 1)
                                {
                                    matchLength = length;
                                    return i;
                                }

                                if (source.Length >= length)
                                {
                                    var searchValue = searchValues.Concatenated[ranges[i]];
                                    if (source.Slice(source.Length - length, length).SequenceEqual(searchValue))
                                    {
                                        matchLength = length;
                                        return i;
                                    }
                                }
                            }
                            else if (max > length)
                            {
                                next = Math.Max(next, length);
                            }
                        }
                    }

                    max = next;
                }
                while (next != int.MinValue);
            }
            else
            {
                // source が空のときは SIMD を実行しないが、空の検索値は string.EndsWith と同じく一致する。
                for (int i = 0; i < ranges.Length; i++)
                {
                    if (ranges[i].End.Value - ranges[i].Start.Value == 0)
                    {
                        matchLength = 0;
                        return i;
                    }
                }
            }

            matchLength = -1;
            return -1;
        }

        /// <summary>
        /// Broadcasts the last byte of <paramref name="source"/> into a <see cref="Vector128{T}"/> to test every
        /// <see cref="ConcatenateUtf8Strings.EndBytes"/> entry at once, then verifies the whole search value taken from
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/> using <see cref="ConcatenateUtf8Strings.Ranges"/>, and
        /// returns the index of the longest search value that matches the end of <paramref name="source"/>. The
        /// candidate lengths are compared from the longest one.<br/>
        /// <paramref name="source"/> の末尾バイトを <see cref="Vector128{T}"/> に複製してすべての
        /// <see cref="ConcatenateUtf8Strings.EndBytes"/> を一度に検証し、ヒットした位置では
        /// <see cref="ConcatenateUtf8Strings.Ranges"/> を使って
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/> の検索値全体の一致を確認し、<paramref name="source"/> の
        /// 末尾に一致する最長の検索値のインデックスを返す。候補の長さは長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values, which supply
        /// <see cref="ConcatenateUtf8Strings.EndBytes"/>, <see cref="ConcatenateUtf8Strings.Ranges"/> and
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/>.<br/>
        /// 連結済みの検索値。<see cref="ConcatenateUtf8Strings.EndBytes"/>、
        /// <see cref="ConcatenateUtf8Strings.Ranges"/>、<see cref="ConcatenateUtf8Strings.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched. It is 0 when the matched search value is empty.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。一致した検索値が空の
        /// 場合は 0。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the end of
        /// <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.EndsWith(string)"/>, so when no longer search value matches, the index of an empty search
        /// value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の末尾に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.EndsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        [SkipLocalsInit]
        internal static int EndsWithAny(Utf8StringSpan source, in ConcatenateUtf8Strings searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var endBytes = searchValues.EndBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(endBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;

            if (source.Length > 0)
            {
                var target = Vector128.Create(source[^1]);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    endBytes.Slice(i, Math.Min(16, endBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, endBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.EndsWith と
                    // 同じく常に一致とみなすため、長さ 0 の候補は SIMD の結果に関係なく候補に入れる。
                    matchPositions[i] = length == 0 ? (byte)1 : matchPositions[i];
                }

                do
                {
                    next = int.MinValue;

                    for (int i = 0; i < matchPositions.Length; i++)
                    {
                        if (matchPositions[i] != 0)
                        {
                            var length = ranges[i].End.Value - ranges[i].Start.Value;

                            if (max == length)
                            {
                                if (length <= 1)
                                {
                                    matchLength = length;
                                    return i;
                                }

                                if (source.Length >= length)
                                {
                                    var searchValue = searchValues.Concatenated[ranges[i]];
                                    if (source.Slice(source.Length - length, length).SequenceEqual(searchValue))
                                    {
                                        matchLength = length;
                                        return i;
                                    }
                                }
                            }
                            else if (max > length)
                            {
                                next = Math.Max(next, length);
                            }
                        }
                    }

                    max = next;
                }
                while (next != int.MinValue);
            }
            else
            {
                // source が空のときは SIMD を実行しないが、空の検索値は string.EndsWith と同じく一致する。
                for (int i = 0; i < ranges.Length; i++)
                {
                    if (ranges[i].End.Value - ranges[i].Start.Value == 0)
                    {
                        matchLength = 0;
                        return i;
                    }
                }
            }

            matchLength = -1;
            return -1;
        }

    }
}

