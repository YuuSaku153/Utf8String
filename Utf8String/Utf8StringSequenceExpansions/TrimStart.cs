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
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Removes all leading whitespace characters from the UTF-8 string.<br/>
        /// UTF-8 文字列の先頭の空白文字をすべて削除します。
        /// </summary>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source)
        {
            return source.TrimStart(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringSequence if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringSequence の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source, scoped in Utf8StringMemory trimString)
        {
            return source.TrimStartSingle(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringSequence if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringSequence の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source, scoped in Utf8StringSpan trimString)
        {
            return source.TrimStartSingle(trimString);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified strings from the Utf8StringSequence.<br/>
        /// Utf8StringSequence から指定された文字列の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimStrings">The strings to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence with leading matching strings removed. / 先頭の一致する文字列が削除された Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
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
        /// Removes all leading bytes that match any value in the specified span from the Utf8StringSequence.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての先頭バイトを Utf8StringSequence から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence instance to trim. / トリムする Utf8StringSequence インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the start. / 先頭から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringSequence with leading matching bytes removed. / 先頭の一致するバイトが削除された Utf8StringSequence。</returns>
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source, scoped in ReadOnlySpan<byte> trimBytes)
        {
            var reader = new SequenceReader<byte>(source);

            while (!reader.End)
            {
                var span = reader.UnreadSpan;
                var trim = span.TrimStart(trimBytes);

                if (trim.Length > 0)
                {
                    return source.Slice(reader.Consumed + (span.Length - trim.Length));
                }

                reader.Advance(span.Length);
            }
            return source.Slice(reader.Consumed);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified characters from the Utf8StringSequence.<br/>
        /// Utf8StringSequence から指定された文字の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimChars">The characters to remove from the start. / 先頭から削除する文字。</param>
        /// <returns>The trimmed Utf8StringSequence with leading matching characters removed. / 先頭の一致する文字が削除された Utf8StringSequence。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source, params scoped ReadOnlySpan<char> trimChars)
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
        /// Removes all leading occurrences of the specified runes from the Utf8StringSequence.<br/>
        /// Utf8StringSequence から指定された文字（Rune）の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimRunes">The runes to remove from the start. / 先頭から削除する文字（Rune）。</param>
        /// <returns>The trimmed Utf8StringSequence with leading matching runes removed. / 先頭の一致する文字が削除された Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source, params scoped ReadOnlySpan<Rune> trimRunes)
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
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringSequence if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringSequence の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimBytesArray">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        private static Utf8StringSequence TrimStartSingle(in this Utf8StringSequence source, scoped in ReadOnlySpan<byte> trimBytesArray)
        {
            if (source.Length <= 0 || trimBytesArray.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimBytesArray.Length)
            {
                return source;
            }

            var reader = new SequenceReader<byte>(source);

            while (reader.UnreadSequence.Length >= trimBytesArray.Length && reader.IsNext(trimBytesArray))
            {
                reader.Advance(trimBytesArray.Length);
            }

            return source.Slice(reader.Consumed);
        }

        /// <summary>
        /// Removes all occurrences of any of the specified strings from the start of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の先頭から、指定されたいずれかの文字列の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to remove from. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimBytesArray">An array containing multiple strings concatenated in a single row to be removed from the start. / 先頭から削除する複数の文字列が1列に連なった配列。</param>
        /// <param name="bytesArrayLength">The length of each string contained in trimBytesArray. / trimBytesArray に含まれる各文字列の長さ。</param>
        /// <returns>The Utf8StringSequence with matching strings removed from the start. / 先頭の一致する文字列が削除された Utf8StringSequence。</returns>
        [SkipLocalsInit]
        private static Utf8StringSequence TrimStartMulti(in this Utf8StringSequence source, scoped ReadOnlySpan<byte> trimBytesArray, scoped ReadOnlySpan<int> bytesArrayLength)
        {
            if (source.Length <= 0 || bytesArrayLength.Length <= 0)
            {
                return source;
            }

            using var buffer = new BytesAllocator(trimBytesArray.Length, stackalloc byte[128]);
            var startBytes = buffer.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;
            var reader = new SequenceReader<byte>(source);
            var found = true;

            foreach (var length in bytesArrayLength)
            {
                startBytes[startBytesLen] = trimBytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            startBytes = startBytes.Slice(0, startBytesLen);

            while (found && !reader.End)
            {
                found = false;
                trimBytesPos = 0;

                var span = reader.UnreadSpan;
                var index = span.Slice(0, 1).IndexOfAny(startBytes);

                if (index >= 0)
                {
                    var unreadSequence = reader.UnreadSequence;

                    foreach (var length in bytesArrayLength)
                    {
                        if (unreadSequence.Length >= length)
                        {
                            var charcter = trimBytesArray.Slice(trimBytesPos, length);
                            trimBytesPos += length;

                            if (reader.IsNext(charcter))
                            {
                                reader.Advance(length);
                                found = true;
                                break;
                            }
                        }
                    }
                }
            }

            return source.Slice(reader.Consumed);
        }

        /// <summary>
        /// Removes all leading bytes that match any byte in the specified search values from the current Utf8StringSequence instance.<br/>
        /// 指定された検索値に含まれるバイトの先頭からの一致をすべて削除します。<br/>
        /// </summary>
        /// <param name="source">The Utf8StringSequence instance to trim. <br/>
        /// 先頭を削除対象とする Utf8StringSequence インスタンス。</param>
        /// <param name="trimValues">The Utf8SearchValues containing bytes to remove from the start. <br/>
        /// 先頭から削除するバイトを含む Utf8SearchValues。</param>
        /// <returns>A new Utf8StringSequence instance with leading bytes removed. <br/>
        /// 先頭バイトが削除された新しい Utf8StringSequence インスタンス。</returns>
        public static Utf8StringSequence TrimStart(in this Utf8StringSequence source, Utf8SearchValues trimValues)
        {
            if (source.Length <= 0)
            {
                return source;
            }

            var trimBytesPos = 0;
            var searchBytes = trimValues.SearchBytes;
            var bytesArray = trimValues.BytesArray;
            var lengthOfBytesArray = trimValues.LengthOfBytesArray;
            var reader = new SequenceReader<byte>(source);
            var found = true;

            while (found && !reader.End)
            {
                found = false;
                trimBytesPos = 0;

                var span = reader.UnreadSpan;
                var index = span.Slice(0, 1).IndexOfAny(searchBytes);

                if (index >= 0)
                {
                    var unreadSequence = reader.UnreadSequence;

                    foreach (var length in lengthOfBytesArray)
                    {
                        if (unreadSequence.Length >= length)
                        {
                            var charcter = bytesArray.Slice(trimBytesPos, length);
                            trimBytesPos += length;

                            if (reader.IsNext(charcter))
                            {
                                reader.Advance(length);
                                found = true;
                                break;
                            }
                        }
                    }
                }
            }

            return source.Slice(reader.Consumed);
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimStart(Utf8StringSpan trimString) instead.", true)]
        public static Utf8StringSequence TrimStart(this Utf8StringSequence source, string unicodeString)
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
        public static Utf8StringSequence TrimStart(this Utf8StringSequence source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
