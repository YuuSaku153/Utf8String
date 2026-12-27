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
    public static partial class Utf8StringMemoryExpansions
    {
        /// <summary>
        /// Removes all leading whitespace characters from the UTF-8 string.<br/>
        /// UTF-8 文字列の先頭の空白文字をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimStart(in this Utf8StringMemory source)
        {
            return source.TrimStart(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringMemory if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringMemory の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimString">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimStart(in this Utf8StringMemory source, in Utf8StringMemory trimString)
        {
            return source.TrimStartSingle(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringMemory if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringMemory の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimString">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimStart(in this Utf8StringMemory source, scoped in Utf8StringSpan trimString)
        {
            return source.TrimStartSingle(trimString);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified strings from the Utf8StringMemory.<br/>
        /// Utf8StringMemory から指定された文字列の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 削除を行う Utf8StringMemory。</param>
        /// <param name="trimStrings">The strings to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory with leading matching strings removed. / 先頭の一致する文字列が削除された Utf8StringMemory。</returns>
        [SkipLocalsInit]
        public static Utf8StringMemory TrimStart(in this Utf8StringMemory source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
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
            return source.TrimStartMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Removes all leading bytes that match any value in the specified span from the Utf8StringMemory.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての先頭バイトを Utf8StringMemory から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory instance to trim. / トリムする Utf8StringMemory インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the start. / 先頭から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringMemory with leading matching bytes removed. / 先頭の一致するバイトが削除された Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimStart(in this Utf8StringMemory source, scoped in ReadOnlySpan<byte> trimBytes)
        {
            return source.AsMemory().TrimStart(trimBytes);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified characters from the Utf8StringMemory.<br/>
        /// Utf8StringMemory から指定された文字の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 削除を行う Utf8StringMemory。</param>
        /// <param name="trimChars">The characters to remove from the start. / 先頭から削除する文字。</param>
        /// <returns>The trimmed Utf8StringMemory with leading matching characters removed. / 先頭の一致する文字が削除された Utf8StringMemory。</returns>
        [SkipLocalsInit]
        public static Utf8StringMemory TrimStart(in this Utf8StringMemory source, params scoped ReadOnlySpan<char> trimChars)
        {
            var maxByteCount = Encoding.UTF8.GetMaxByteCount(trimChars.Length);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(trimChars.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(trimChars, ref bytesArray, ref lengthOfBytesArray);
            return source.TrimStartMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified runes from the Utf8StringMemory.<br/>
        /// Utf8StringMemory から指定された文字（Rune）の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 削除を行う Utf8StringMemory。</param>
        /// <param name="trimRunes">The runes to remove from the start. / 先頭から削除する文字（Rune）。</param>
        /// <returns>The trimmed Utf8StringMemory with leading matching runes removed. / 先頭の一致する文字が削除された Utf8StringMemory。</returns>
        [SkipLocalsInit]
        public static Utf8StringMemory TrimStart(in this Utf8StringMemory source, params scoped ReadOnlySpan<Rune> trimRunes)
        {
            var maxByteCount = checked(trimRunes.Length * 4);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(trimRunes.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(trimRunes, ref bytesArray, ref lengthOfBytesArray);
            return source.TrimStartMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringMemory if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringMemory の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimBytesArray">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        private static Utf8StringMemory TrimStartSingle(this Utf8StringMemory source, scoped in ReadOnlySpan<byte> trimBytesArray)
        {
            if (source.Length <= 0 || trimBytesArray.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimBytesArray.Length)
            {
                return source;
            }

            var span = source._source.Span;

            while (span.Length >= trimBytesArray.Length && span.Slice(0, trimBytesArray.Length).SequenceEqual(trimBytesArray))
            {
                source = source.Slice(trimBytesArray.Length);
                span = span.Slice(trimBytesArray.Length);
            }
            return source;
        }

        /// <summary>
        /// Removes all occurrences of any of the specified strings from the start of the Utf8StringMemory.<br/>
        /// Utf8StringMemory の先頭から、指定されたいずれかの文字列の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to remove from. / 削除を行う Utf8StringMemory。</param>
        /// <param name="trimBytesArray">An array containing multiple strings concatenated in a single row to be removed from the start. / 先頭から削除する複数の文字列が1列に連なった配列。</param>
        /// <param name="bytesArrayLength">The length of each string contained in trimBytesArray. / trimBytesArray に含まれる各文字列の長さ。</param>
        /// <returns>The Utf8StringMemory with matching strings removed from the start. / 先頭の一致する文字列が削除された Utf8StringMemory。</returns>
        [SkipLocalsInit]
        private static Utf8StringMemory TrimStartMulti(this Utf8StringMemory source, scoped ReadOnlySpan<byte> trimBytesArray, scoped ReadOnlySpan<int> bytesArrayLength)
        {
            if (source.Length <= 0 || bytesArrayLength.Length <= 0)
            {
                return source;
            }

            using var buffer = new BytesAllocator(trimBytesArray.Length, stackalloc byte[128]);
            var startBytes = buffer.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;
            var span = source._source.Span;
            var found = true;

            foreach (var length in bytesArrayLength)
            {
                startBytes[startBytesLen] = trimBytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            startBytes = startBytes.Slice(0, startBytesLen);

            while (found && span.Length > 0 && span.Slice(0, 1).IndexOfAny(startBytes) == 0)
            {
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
                            source = source.Slice(length);
                            span = span.Slice(length);
                            found = true;
                            break;
                        }
                    }
                }
            }
            return source;
        }

        /// <summary>
        /// Removes all leading bytes that match any byte in the specified search values from the current Utf8StringMemory instance.<br/>
        /// 指定された検索値に含まれるバイトの先頭からの一致をすべて削除します。<br/>
        /// </summary>
        /// <param name="source">The Utf8StringMemory instance to trim. <br/>
        /// 先頭を削除対象とする Utf8StringMemory インスタンス。</param>
        /// <param name="trimValues">The Utf8SearchValues containing bytes to remove from the start. <br/>
        /// 先頭から削除するバイトを含む Utf8SearchValues。</param>
        /// <returns>A new Utf8StringMemory instance with leading bytes removed. <br/>
        /// 先頭バイトが削除された新しい Utf8StringMemory インスタンス。</returns>
        public static Utf8StringMemory TrimStart(this Utf8StringMemory source, Utf8SearchValues trimValues)
        {
            if (source.Length <= 0)
            {
                return source;
            }

            var searchBytes = trimValues.SearchBytes;
            var bytesArray = trimValues.BytesArray;
            var lengthOfBytesArray = trimValues.LengthOfBytesArray;
            var trimBytesPos = 0;
            var span = source._source.Span;
            var found = true;

            while (found && span.Length > 0 && span.Slice(0, 1).IndexOfAny(searchBytes) == 0)
            {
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
                            source = source.Slice(length);
                            span = span.Slice(length);
                            found = true;
                            break;
                        }
                    }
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
        [Obsolete("Do not use this overload. Use TrimStart(Utf8StringSpan trimString) instead.", true)]
        public static Utf8StringMemory TrimStart(this Utf8StringMemory source, string unicodeString)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimStart(ReadOnlySpan<Utf8StringMemory> trimStrings) instead.", true)]
        public static Utf8StringMemory TrimStart(this Utf8StringMemory source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
