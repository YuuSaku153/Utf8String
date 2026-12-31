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
        /// Compares the first byte of <paramref name="source"/> with every byte of <paramref name="searchValues"/> and
        /// returns the index of the first entry that holds the same byte.<br/>
        /// <paramref name="source"/> の先頭バイトを <paramref name="searchValues"/> の各バイトと比較し、同じバイトを
        /// 持つ最初の要素のインデックスを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to test. Only its first byte is read.<br/>
        /// 判定対象の UTF-8 データ。先頭バイトのみが読み込まれる。</param>
        /// <param name="searchValues">The first byte of every search value.<br/>
        /// 各検索値の先頭バイト。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the first entry whose byte equals the first
        /// byte of <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.<br/>
        /// <paramref name="source"/> の先頭バイトと等しいバイトを持つ最初の要素の、<paramref name="searchValues"/>
        /// 内のインデックス。<paramref name="source"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int StartsWithAny(in Utf8StringSequence source, in ReadOnlySpan<byte> searchValues)
        {
            var firstSpan = source.FirstSpan;

            if (firstSpan.Length > 0)
            {
                return searchValues.IndexOf(firstSpan[0]);
            }
            else
            {
                var reader = new SequenceReader<byte>(source);
                if (reader.TryPeek(out var firstByte))
                {
                    return searchValues.IndexOf(firstByte);
                }
            }

            return -1;
        }
        
        /// <summary>
        /// Encodes every <see cref="char"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> and returns the index of
        /// the longest encoded search value that matches the start of <paramref name="source"/>. The search values are
        /// compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="char"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="char"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="char"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="EncoderFallbackException">Thrown when a <see cref="char"/> of
        /// <paramref name="searchValues"/> cannot be encoded as UTF-8.<br/>
        /// <paramref name="searchValues"/> の <see cref="char"/> を UTF-8 にエンコードできない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(in Utf8StringSequence source, in ReadOnlySpan<char> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Encodes every <see cref="Rune"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> and returns
        /// the index of the longest encoded search value that matches the start of <paramref name="source"/>. The search
        /// values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="Rune"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="Rune"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="Rune"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="ArgumentException">Thrown when a <see cref="Rune"/> of <paramref name="searchValues"/> is
        /// not a valid Unicode scalar value.<br/>
        /// <paramref name="searchValues"/> の <see cref="Rune"/> が有効な Unicode スカラー値でない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(in Utf8StringSequence source, in ReadOnlySpan<Rune> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes of every <see cref="Utf8StringMemory"/> of <paramref name="searchValues"/> into a
        /// temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// and returns the index of the longest search value that matches the start of <paramref name="source"/>. The
        /// search values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// を使って <paramref name="searchValues"/> の各 <see cref="Utf8StringMemory"/> の UTF-8 バイトを一時バッファに
        /// コピーし、<paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから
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
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.StartsWith(string)"/>, so when no longer search value matches, the index of an empty
        /// search value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.StartsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(in Utf8StringSequence source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(in source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes held by <paramref name="searchValues"/> into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> and returns the index of the
        /// longest search value that matches the start of <paramref name="source"/>. The search values are compared from
        /// the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> が保持する UTF-8 バイトを一時バッファにコピーし、
        /// <paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The container of the search values.<br/>
        /// 検索値のコンテナ。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched. <see cref="Utf8StringMultiSpan"/> rejects empty
        /// search values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。<see cref="Utf8StringMultiSpan"/> は空の検索値を許可しないため、ここで長さ 0 の
        /// 一致は発生しない。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(in Utf8StringSequence source, scoped in Utf8StringMultiSpan searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(in source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Broadcasts the first byte of <paramref name="source"/> into a <see cref="Vector128{T}"/> to test every
        /// <see cref="Utf8SearchValues.StartBytes"/> entry at once, then verifies the whole search value taken from
        /// <see cref="Utf8SearchValues.Concatenated"/> using <see cref="Utf8SearchValues.Ranges"/>, and returns the index
        /// of the longest search value that matches the start of <paramref name="source"/>. The candidate lengths are
        /// compared from the longest one.<br/>
        /// <paramref name="source"/> の先頭バイトを <see cref="Vector128{T}"/> に複製してすべての
        /// <see cref="Utf8SearchValues.StartBytes"/> を一度に検証し、ヒットした位置では
        /// <see cref="Utf8SearchValues.Ranges"/> を使って <see cref="Utf8SearchValues.Concatenated"/> から検索値全体の
        /// 一致を確認し、<paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。候補の長さは
        /// 長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The prepared search values, which supply
        /// <see cref="Utf8SearchValues.StartBytes"/>, <see cref="Utf8SearchValues.Ranges"/> and
        /// <see cref="Utf8SearchValues.Concatenated"/>.<br/>
        /// 事前に用意された検索値。<see cref="Utf8SearchValues.StartBytes"/>、
        /// <see cref="Utf8SearchValues.Ranges"/>、<see cref="Utf8SearchValues.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.
        /// <see cref="Utf8SearchValues"/> rejects empty search values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// <paramref name="source"/> が空、または一致しなかった場合は -1。<see cref="Utf8SearchValues"/> は空の検索値を
        /// 許可しないため、ここで長さ 0 の一致は発生しない。</returns>
        [SkipLocalsInit]
        internal static int StartsWithAny(in Utf8StringSequence source, Utf8SearchValues searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var startBytes = searchValues.StartBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(startBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;
            var reader = new SequenceReader<byte>(source);

            if (reader.TryPeek(out var t))
            {
                var target = Vector128.Create(t);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    startBytes.Slice(i, Math.Min(16, startBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, startBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.StartsWith と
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

                                var searchValue = searchValues.Concatenated[ranges[i]];
                                if (reader.IsNext(searchValue))
                                {
                                    matchLength = searchValue.Length;
                                    return i;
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
                // source が空のときは SIMD を実行しないが、空の検索値は string.StartsWith と同じく一致する。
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
        /// Broadcasts the first byte of <paramref name="source"/> into a <see cref="Vector128{T}"/> to test every
        /// <see cref="ConcatenateUtf8Strings.StartBytes"/> entry at once, then verifies the whole search value taken from
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/> using <see cref="ConcatenateUtf8Strings.Ranges"/> through a
        /// <see cref="SequenceReader{T}"/>, and returns the index of the longest search value that matches the start of
        /// <paramref name="source"/>. The candidate lengths are compared from the longest one.<br/>
        /// <paramref name="source"/> の先頭バイトを <see cref="Vector128{T}"/> に複製してすべての
        /// <see cref="ConcatenateUtf8Strings.StartBytes"/> を一度に検証し、ヒットした位置では
        /// <see cref="SequenceReader{T}"/> を使って <see cref="ConcatenateUtf8Strings.Ranges"/> から
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/> の検索値全体の一致を確認し、<paramref name="source"/> の
        /// 先頭に一致する最長の検索値のインデックスを返す。候補の長さは長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values, which supply
        /// <see cref="ConcatenateUtf8Strings.StartBytes"/>, <see cref="ConcatenateUtf8Strings.Ranges"/> and
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/>.<br/>
        /// 連結済みの検索値。<see cref="ConcatenateUtf8Strings.StartBytes"/>、
        /// <see cref="ConcatenateUtf8Strings.Ranges"/>、<see cref="ConcatenateUtf8Strings.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched. It is 0 when the matched search value is empty.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。一致した検索値が空の
        /// 場合は 0。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.StartsWith(string)"/>, so when no longer search value matches, the index of an empty
        /// search value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.StartsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        [SkipLocalsInit]
        internal static int StartsWithAny(in Utf8StringSequence source, in ConcatenateUtf8Strings searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var startBytes = searchValues.StartBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(startBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;
            var reader = new SequenceReader<byte>(source);

            if (reader.TryPeek(out var t))
            {
                var target = Vector128.Create(t);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    startBytes.Slice(i, Math.Min(16, startBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, startBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.StartsWith と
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

                                var searchValue = searchValues.Concatenated[ranges[i]];
                                if (reader.IsNext(searchValue))
                                {
                                    matchLength = searchValue.Length;
                                    return i;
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
                // source が空のときは SIMD を実行しないが、空の検索値は string.StartsWith と同じく一致する。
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
        /// Compares the first byte of <paramref name="source"/> with every byte of <paramref name="searchValues"/> and
        /// returns the index of the first entry that holds the same byte.<br/>
        /// <paramref name="source"/> の先頭バイトを <paramref name="searchValues"/> の各バイトと比較し、同じバイトを
        /// 持つ最初の要素のインデックスを返す。
        /// </summary>
        /// <param name="source">The UTF-8 data to test. Only its first byte is read.<br/>
        /// 判定対象の UTF-8 データ。先頭バイトのみが読み込まれる。</param>
        /// <param name="searchValues">The first byte of every search value.<br/>
        /// 各検索値の先頭バイト。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the first entry whose byte equals the first
        /// byte of <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.<br/>
        /// <paramref name="source"/> の先頭バイトと等しいバイトを持つ最初の要素の、<paramref name="searchValues"/>
        /// 内のインデックス。<paramref name="source"/> が空、または一致しなかった場合は -1。</returns>
        [SkipLocalsInit]
        internal static int StartsWithAny(Utf8StringSpan source, in ReadOnlySpan<byte> searchValues)
        {
            if (source.Length > 0)
            {
                return searchValues.IndexOf(source[0]);
            }

            return -1;
        }

        /// <summary>
        /// Encodes every <see cref="char"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> and returns the index of
        /// the longest encoded search value that matches the start of <paramref name="source"/>. The search values are
        /// compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{char}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="char"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="char"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="char"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="EncoderFallbackException">Thrown when a <see cref="char"/> of
        /// <paramref name="searchValues"/> cannot be encoded as UTF-8.<br/>
        /// <paramref name="searchValues"/> の <see cref="char"/> を UTF-8 にエンコードできない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(Utf8StringSpan source, in ReadOnlySpan<char> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Encodes every <see cref="Rune"/> of <paramref name="searchValues"/> as UTF-8 into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> and returns
        /// the index of the longest encoded search value that matches the start of <paramref name="source"/>. The search
        /// values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> の各 <see cref="Rune"/> を UTF-8 にエンコードして一時バッファに格納し、
        /// <paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values, one <see cref="Rune"/> per entry.<br/>
        /// 検索値。各要素は 1 つの <see cref="Rune"/>。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the encoded search values
        /// exceeds <see cref="int.MaxValue"/>.<br/>
        /// エンコードされた検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        /// <exception cref="ArgumentException">Thrown when a <see cref="Rune"/> of <paramref name="searchValues"/> is
        /// not a valid Unicode scalar value.<br/>
        /// <paramref name="searchValues"/> の <see cref="Rune"/> が有効な Unicode スカラー値でない場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(Utf8StringSpan source, in ReadOnlySpan<Rune> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes of every <see cref="Utf8StringMemory"/> of <paramref name="searchValues"/> into a
        /// temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// and returns the index of the longest search value that matches the start of <paramref name="source"/>. The
        /// search values are compared from the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory}, Span{byte})"/>
        /// を使って <paramref name="searchValues"/> の各 <see cref="Utf8StringMemory"/> の UTF-8 バイトを一時バッファに
        /// コピーし、<paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから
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
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.StartsWith(string)"/>, so when no longer search value matches, the index of an empty
        /// search value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.StartsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(Utf8StringSpan source, in ReadOnlySpan<Utf8StringMemory> searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Copies the UTF-8 bytes held by <paramref name="searchValues"/> into a temporary buffer built by
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> and returns the index of the
        /// longest search value that matches the start of <paramref name="source"/>. The search values are compared from
        /// the longest one.<br/>
        /// <see cref="ConcatenateUtf8Strings.Create(in Utf8StringMultiSpan, Span{byte})"/> を使って
        /// <paramref name="searchValues"/> が保持する UTF-8 バイトを一時バッファにコピーし、
        /// <paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。検索値は長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The container of the search values.<br/>
        /// 検索値のコンテナ。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched. <see cref="Utf8StringMultiSpan"/> rejects empty
        /// search values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。<see cref="Utf8StringMultiSpan"/> は空の検索値を許可しないため、ここで長さ 0 の
        /// 一致は発生しない。</returns>
        /// <exception cref="OverflowException">Thrown when the buffer length required by the search values exceeds
        /// <see cref="int.MaxValue"/>.<br/>
        /// 検索値に必要なバッファ長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        [SkipLocalsInit]
        internal static int StartsWithAny(Utf8StringSpan source, scoped in Utf8StringMultiSpan searchValues, out int matchLength)
        {
            var bufferLength = Text.ConcatenateUtf8Strings.GetBufferLength(in searchValues);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = Text.ConcatenateUtf8Strings.Create(in searchValues, buffer.Span);
            return StartsWithAny(source, in concatenate, out matchLength);
        }

        /// <summary>
        /// Broadcasts the first byte of <paramref name="source"/> into a <see cref="Vector128{T}"/> to test every
        /// <see cref="Utf8SearchValues.StartBytes"/> entry at once, then verifies the whole search value taken from
        /// <see cref="Utf8SearchValues.Concatenated"/> using <see cref="Utf8SearchValues.Ranges"/>, and returns the index
        /// of the longest search value that matches the start of <paramref name="source"/>. The candidate lengths are
        /// compared from the longest one.<br/>
        /// <paramref name="source"/> の先頭バイトを <see cref="Vector128{T}"/> に複製してすべての
        /// <see cref="Utf8SearchValues.StartBytes"/> を一度に検証し、ヒットした位置では
        /// <see cref="Utf8SearchValues.Ranges"/> を使って <see cref="Utf8SearchValues.Concatenated"/> から検索値全体の
        /// 一致を確認し、<paramref name="source"/> の先頭に一致する最長の検索値のインデックスを返す。候補の長さは
        /// 長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The prepared search values, which supply
        /// <see cref="Utf8SearchValues.StartBytes"/>, <see cref="Utf8SearchValues.Ranges"/> and
        /// <see cref="Utf8SearchValues.Concatenated"/>.<br/>
        /// 事前に用意された検索値。<see cref="Utf8SearchValues.StartBytes"/>、
        /// <see cref="Utf8SearchValues.Ranges"/>、<see cref="Utf8SearchValues.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if <paramref name="source"/> is empty or nothing matched.
        /// <see cref="Utf8SearchValues"/> rejects empty search values, so a zero-length match cannot occur here.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// <paramref name="source"/> が空、または一致しなかった場合は -1。<see cref="Utf8SearchValues"/> は空の検索値を
        /// 許可しないため、ここで長さ 0 の一致は発生しない。</returns>
        [SkipLocalsInit]
        internal static int StartsWithAny(Utf8StringSpan source, Utf8SearchValues searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var startBytes = searchValues.StartBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(startBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;

            if (source.Length > 0)
            {
                var target = Vector128.Create(source[0]);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    startBytes.Slice(i, Math.Min(16, startBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, startBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.StartsWith と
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

                                    if (source.Slice(0, length).Equals(searchValue))
                                    {
                                        matchLength = searchValue.Length;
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
                // source が空のときは SIMD を実行しないが、空の検索値は string.StartsWith と同じく一致する。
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
        /// Broadcasts the first byte of <paramref name="source"/> into a <see cref="Vector128{T}"/> to test every
        /// <see cref="ConcatenateUtf8Strings.StartBytes"/> entry at once, then verifies the whole search value taken from
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/> with <see cref="ConcatenateUtf8Strings.Ranges"/>, and
        /// returns the index of the longest search value that matches the start of <paramref name="source"/>. The
        /// candidate lengths are compared from the longest one.<br/>
        /// <paramref name="source"/> の先頭バイトを <see cref="Vector128{T}"/> に複製してすべての
        /// <see cref="ConcatenateUtf8Strings.StartBytes"/> を一度に検証し、ヒットした位置では
        /// <see cref="ConcatenateUtf8Strings.Ranges"/> を使って
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/> の検索値全体の一致を確認し、<paramref name="source"/> の
        /// 先頭に一致する最長の検索値のインデックスを返す。候補の長さは長いものから比較される。
        /// </summary>
        /// <param name="source">The UTF-8 data to test.<br/>
        /// 判定対象の UTF-8 データ。</param>
        /// <param name="searchValues">The concatenated search values, which supply
        /// <see cref="ConcatenateUtf8Strings.StartBytes"/>, <see cref="ConcatenateUtf8Strings.Ranges"/> and
        /// <see cref="ConcatenateUtf8Strings.Concatenated"/>.<br/>
        /// 連結済みの検索値。<see cref="ConcatenateUtf8Strings.StartBytes"/>、
        /// <see cref="ConcatenateUtf8Strings.Ranges"/>、<see cref="ConcatenateUtf8Strings.Concatenated"/> を提供する。</param>
        /// <param name="matchLength">When this method returns, the length, in bytes, of the matched search value, or
        /// -1 if nothing matched. It is 0 when the matched search value is empty.<br/>
        /// このメソッドが返るとき、一致した検索値の長さ（バイト単位）。一致しなかった場合は -1。一致した検索値が空の
        /// 場合は 0。</param>
        /// <returns>The index, within <paramref name="searchValues"/>, of the longest search value matching the start
        /// of <paramref name="source"/>, or -1 if nothing matched. An empty search value always matches, exactly like
        /// <see cref="string.StartsWith(string)"/>, so when no longer search value matches, the index of an empty
        /// search value is returned with a <paramref name="matchLength"/> of 0; the lowest such index is used.<br/>
        /// <paramref name="source"/> の先頭に一致する最長の検索値の、<paramref name="searchValues"/> 内のインデックス。
        /// 一致しなかった場合は -1。空の検索値は <see cref="string.StartsWith(string)"/> と同じく常に一致すると
        /// みなすため、より長い検索値がひとつも一致しなかった場合は空の検索値のインデックスを
        /// <paramref name="matchLength"/> が 0 で返す。空の検索値が複数ある場合は最も小さいインデックスを返す。</returns>
        [SkipLocalsInit]
        internal static int StartsWithAny(Utf8StringSpan source, in ConcatenateUtf8Strings searchValues, out int matchLength)
        {
            var buffer = (stackalloc byte[16]);
            var startBytes = searchValues.StartBytes;
            var ranges = searchValues.Ranges;
            using var buffer2 = new BytesAllocator(startBytes.Length + 15, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var matchPositions = buffer2.Span;

            if (source.Length > 0)
            {
                var target = Vector128.Create(source[0]);
                int max = int.MinValue;
                int next = int.MinValue;

                for (int i = 0; i < ranges.Length; i += 16)
                {
                    startBytes.Slice(i, Math.Min(16, startBytes.Length - i)).CopyTo(buffer);
                    var searchVector = Vector128.LoadUnsafe(in buffer[0]);
                    var ans = Vector128.Equals(searchVector, target);
                    ans.CopyTo(matchPositions.Slice(i, 16));
                }

                matchPositions = matchPositions.Slice(0, startBytes.Length);

                for (int i = 0; i < ranges.Length; i++)
                {
                    var length = ranges[i].End.Value - ranges[i].Start.Value;
                    max = Math.Max(max, length);
                    // 空の検索値には先頭バイトがないので matchPositions を信用できない。string.StartsWith と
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

                                    if (source.Slice(0, length).Equals(searchValue))
                                    {
                                        matchLength = searchValue.Length;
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
                // source が空のときは SIMD を実行しないが、空の検索値は string.StartsWith と同じく一致する。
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

