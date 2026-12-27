// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Removes all trailing whitespace characters from the end of the UTF-8 string.<br/>
        /// UTF-8 文字列の末尾からすべての空白文字を削除します。
        /// </summary>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source)
        {
            return source.TrimEnd(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSpan if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSpan の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, scoped in Utf8StringMemory trimString)
        {
            return source.TrimEndSingle(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSpan if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSpan の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, scoped in Utf8StringSpan trimString)
        {
            return source.TrimEndSingle(trimString);
        }

        /// <summary>
        /// Removes the specified UTF-8 strings from the end of the Utf8StringSpan if it ends with any of those strings.<br/>
        /// 指定された UTF-8 文字列のいずれかで終わる場合、Utf8StringSpan の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimStrings">The strings to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
        {
            long maxByteCountLong = 0;
            for (int i = 0; i < trimStrings.Length; i++)
            {
                maxByteCountLong += trimStrings[i].Length;
            }
            var maxByteCount = checked((int)maxByteCountLong);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(trimStrings.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateUtf8Strings(trimStrings, ref bytesArray, ref lengthOfBytesArray);
            return source.TrimEndMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Removes all trailing bytes that match any value in the specified span from the Utf8StringSpan.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての末尾バイトを Utf8StringSpan から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to trim. / トリムする Utf8StringSpan インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the end. / 末尾から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringSpan with trailing matching bytes removed. / 末尾の一致するバイトが削除された Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, scoped in ReadOnlySpan<byte> trimBytes)
        {
            return source._source.TrimEnd(trimBytes);
        }

        /// <summary>
        /// Removes the specified set of characters from the end of the Utf8StringSpan.<br/>
        /// 指定された文字セットを Utf8StringSpan の末尾から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimChars">The characters to remove from the end. / 末尾から削除する文字。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, params scoped ReadOnlySpan<char> trimChars)
        {
            var maxByteCount = Encoding.UTF8.GetMaxByteCount(trimChars.Length);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(trimChars.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(trimChars, ref bytesArray, ref lengthOfBytesArray);
            return source.TrimEndMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Trims all trailing characters that are contained in the specified array of Rune values from the end of the Utf8StringSpan.<br/>
        /// Utf8StringSpan の末尾から、指定された Rune 値の配列に含まれるすべての文字を切り取ります。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimRunes">The runes to remove from the end. / 末尾から削除する Rune。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, params scoped ReadOnlySpan<Rune> trimRunes)
        {
            var maxByteCount = checked(trimRunes.Length * 4);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(trimRunes.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(trimRunes, ref bytesArray, ref lengthOfBytesArray);
            return source.TrimEndMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSpan if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSpan の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimBytesArray">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        private static Utf8StringSpan TrimEndSingle(this Utf8StringSpan source, scoped in ReadOnlySpan<byte> trimBytesArray)
        {
            if (source.Length <= 0 || trimBytesArray.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimBytesArray.Length)
            {
                return source;
            }

            var start = source.Length - trimBytesArray.Length;

            while (source.Slice(start, trimBytesArray.Length).SequenceEqual(trimBytesArray))
            {
                source = source.Slice(0, start);
                start = source.Length - trimBytesArray.Length;

                if (start < 0)
                {
                    return source;
                }
            }
            return source;
        }

        /// <summary>
        /// Removes all occurrences of any of the specified strings from the end of the Utf8StringSpan.<br/>
        /// Utf8StringSpan の末尾から、指定されたいずれかの文字列の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 削除を行う Utf8StringSpan。</param>
        /// <param name="trimBytesArray">An array containing multiple strings concatenated in a single column to be removed from the end. / 末尾から削除する複数の文字列が 1 列に連なった配列。</param>
        /// <param name="bytesArrayLength">The length of each string contained in trimBytesArray. / trimBytesArray に含まれる各文字列の長さ。</param>
        /// <returns>The Utf8StringSpan with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringSpan。</returns>
        [SkipLocalsInit]
        private static Utf8StringSpan TrimEndMulti(this Utf8StringSpan source, scoped ReadOnlySpan<byte> trimBytesArray, scoped ReadOnlySpan<int> bytesArrayLength)
        {
            if (source.Length <= 0 || bytesArrayLength.Length <= 0)
            {
                return source;
            }

            using var buffer = new BytesAllocator(trimBytesArray.Length, stackalloc byte[128]);
            var startBytes = buffer.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;
            var span = source._source;
            var consumed = 0;
            var index = 0;
            var last = 0;
            var found = true;

            foreach (var length in bytesArrayLength)
            {
                startBytes[startBytesLen] = trimBytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            startBytes = startBytes.Slice(0, startBytesLen);

            while ((index = span.IndexOfAny(startBytes)) >= 0)
            {
                span = span.Slice(index);
                consumed += index;
                found = false;
                trimBytesPos = 0;

                foreach (var length in bytesArrayLength)
                {
                    if (span.Length >= length)
                    {
                        var charcter = trimBytesArray.Slice(trimBytesPos, length);
                        trimBytesPos += length;

                        if (span.Slice(0, length).SequenceEqual(charcter))
                        {
                            if (index != 0)
                            {
                                last = consumed;
                            }

                            span = span.Slice(length);
                            consumed += length;
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    span = span.Slice(1);
                    consumed += 1;
                    continue;
                }

                if (span.IsEmpty)
                {
                    return source.Slice(0, last);
                }
            }
            return source;
        }

        /// <summary>
        /// Removes all occurrences of any of the specified search values from the end of the Utf8StringSpan.<br/>
        /// Utf8StringSpan の末尾から、指定された検索値のいずれかの出現をすべて削除します。<br/>
        /// This method uses optimized search values for efficient trimming operations.<br/>
        /// このメソッドは、効率的な切り詰め操作のために最適化された検索値を使用します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 削除を行う Utf8StringSpan。</param>
        /// <param name="trimValues">The search values containing the strings to remove from the end. / 末尾から削除する文字列を含む検索値。</param>
        /// <returns>The Utf8StringSpan with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringSpan。</returns>
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, Utf8SearchValues trimValues)
        {
            if (source.Length <= 0)
            {
                return source;
            }

            var searchBytes = trimValues.SearchBytes;
            var bytesArray = trimValues.BytesArray;
            var lengthOfBytesArray = trimValues.LengthOfBytesArray;
            var trimBytesPos = 0;
            var span = source._source;
            var consumed = 0;
            var index = 0;
            var last = 0;
            var found = true;

            while ((index = span.IndexOfAny(searchBytes)) >= 0)
            {
                span = span.Slice(index);
                consumed += index;
                found = false;
                trimBytesPos = 0;

                foreach (var length in lengthOfBytesArray)
                {
                    if (span.Length >= length)
                    {
                        var charcter = bytesArray.Slice(trimBytesPos, length);
                        trimBytesPos += length;

                        if (span.Slice(0, length).SequenceEqual(charcter))
                        {
                            if (index != 0)
                            {
                                last = consumed;
                            }

                            span = span.Slice(length);
                            consumed += length;
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    span = span.Slice(1);
                    consumed += 1;
                    continue;
                }

                if (span.IsEmpty)
                {
                    return source.Slice(0, last);
                }
            }
            return source;
        }


        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimEnd(Utf8StringSpan trimString) instead.", true)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, string unicodeString)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimEnd(ReadOnlySpan<Utf8StringMemory> trimStrings) instead.", true)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
