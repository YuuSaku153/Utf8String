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
        /// Removes all trailing whitespace characters from the end of the UTF-8 string.<br/>
        /// UTF-8 文字列の末尾からすべての空白文字を削除します。
        /// </summary>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source)
        {
            return source.TrimEnd(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSequence if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, scoped in Utf8StringMemory trimString)
        {
            return source.TrimEndSingle(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSequence if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, scoped in Utf8StringSpan trimString)
        {
            return source.TrimEndSingle(trimString);
        }

        /// <summary>
        /// Removes the specified UTF-8 strings from the end of the Utf8StringSequence if it ends with any of those strings.<br/>
        /// 指定された UTF-8 文字列のいずれかで終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimStrings">The strings to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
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
        /// Removes all trailing bytes that match any value in the specified span from the Utf8StringSequence.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての末尾バイトを Utf8StringSequence から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence instance to trim. / トリムする Utf8StringSequence インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the end. / 末尾から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringSequence with trailing matching bytes removed. / 末尾の一致するバイトが削除された Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, scoped in ReadOnlySpan<byte> trimBytes)
        {
            using var buffer = new IntsAllocator(trimBytes.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var lengthOfBytesArray = buffer.Span;
            lengthOfBytesArray.Fill(1);
            return source.TrimEndMulti(trimBytes, lengthOfBytesArray);
        }

        /// <summary>
        /// Removes the specified set of characters from the end of the Utf8StringSequence.<br/>
        /// 指定された文字セットを Utf8StringSequence の末尾から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimChars">The characters to remove from the end. / 末尾から削除する文字。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, params scoped ReadOnlySpan<char> trimChars)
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
        /// Trims all trailing characters that are contained in the specified array of Rune values from the end of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の末尾から、指定された Rune 値の配列に含まれるすべての文字を切り取ります。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimRunes">The runes to remove from the end. / 末尾から削除する Rune。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, params scoped ReadOnlySpan<Rune> trimRunes)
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
        /// Removes the specified UTF-8 string from the end of the Utf8StringSequence if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimBytesArray">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        private static Utf8StringSequence TrimEndSingle(in this Utf8StringSequence source, scoped in ReadOnlySpan<byte> trimBytesArray)
        {
            if (source.Length <= 0 || trimBytesArray.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimBytesArray.Length)
            {
                return source;
            }

            long last = 0;
            var reader = new SequenceReader<byte>(source);
            ReadOnlySequence<byte> before;

            while (reader.TryReadTo(out before, trimBytesArray, advancePastDelimiter: false))
            {
                if (before.Length != 0)
                {
                    last = reader.Consumed;
                }

                reader.Advance(trimBytesArray.Length);

                if (reader.End)
                {
                    return source.Slice(0, last);
                }
            }
            return source;
        }

        /// <summary>
        /// Removes all occurrences of any of the specified strings from the end of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の末尾から、指定されたいずれかの文字列の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimBytesArray">An array containing multiple strings concatenated in a single column to be removed from the end. / 末尾から削除する複数の文字列が 1 列に連なった配列。</param>
        /// <param name="bytesArrayLength">The length of each string contained in trimBytesArray. / trimBytesArray に含まれる各文字列の長さ。</param>
        /// <returns>The Utf8StringSequence with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringSequence。</returns>
        [SkipLocalsInit]
        private static Utf8StringSequence TrimEndMulti(in this Utf8StringSequence source, scoped in ReadOnlySpan<byte> trimBytesArray, scoped in ReadOnlySpan<int> bytesArrayLength)
        {
            if (source.Length <= 0 || bytesArrayLength.Length <= 0)
            {
                return source;
            }

            var maxLength = -1;
            foreach (var length in bytesArrayLength)
            {
                maxLength = Math.Max(maxLength, length);
            }

            using var buffer = new BytesAllocator(trimBytesArray.Length, stackalloc byte[128]);
            var startBytes = buffer.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;
            var reader = new SequenceReader<byte>(source);
            long last = 0;
            var found = true;
            ReadOnlySequence<byte> before;

            foreach (var length in bytesArrayLength)
            {
                startBytes[startBytesLen] = trimBytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            startBytes = startBytes.Slice(0, startBytesLen);


            while (reader.TryReadToAny(out before, startBytes, advancePastDelimiter: false))
            {
                found = false;
                trimBytesPos = 0;

                foreach (var length in bytesArrayLength)
                {
                    if (reader.Remaining >= length)
                    {
                        var charcter = trimBytesArray.Slice(trimBytesPos, length);
                        trimBytesPos += length;

                        if (reader.IsNext(charcter))
                        {
                            if (before.Length != 0)
                            {
                                last = reader.Consumed;
                            }

                            reader.Advance(length);
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    reader.Advance(1);
                    continue;
                }

                if (reader.End)
                {
                    return source.Slice(0, last);
                }
            }

            return source;
        }

        /// <summary>
        /// Removes all occurrences of any of the specified search values from the end of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の末尾から、指定された検索値のいずれかの出現をすべて削除します。<br/>
        /// This method uses optimized search values for efficient trimming operations.<br/>
        /// このメソッドは、効率的な切り詰め操作のために最適化された検索値を使用します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimValues">The search values containing the strings to remove from the end. / 末尾から削除する文字列を含む検索値。</param>
        /// <returns>The Utf8StringSequence with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringSequence。</returns>
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, Utf8SearchValues trimValues)
        {
            if (source.Length <= 0)
            {
                return source;
            }

            var maxLength = -1;
            foreach (var length in trimValues.LengthOfBytesArray)
            {
                maxLength = Math.Max(maxLength, length);
            }

            var trimBytesPos = 0;
            var searchBytes = trimValues.SearchBytes;
            var bytesArray = trimValues.BytesArray;
            var lengthOfBytesArray = trimValues.LengthOfBytesArray;
            var reader = new SequenceReader<byte>(source);
            long last = 0;
            var found = true;
            ReadOnlySequence<byte> before;

            while (reader.TryReadToAny(out before, searchBytes, advancePastDelimiter: false))
            {
                found = false;
                trimBytesPos = 0;

                foreach (var length in lengthOfBytesArray)
                {
                    if (reader.Remaining >= length)
                    {
                        var charcter = bytesArray.Slice(trimBytesPos, length);
                        trimBytesPos += length;

                        if (reader.IsNext(charcter))
                        {
                            if (before.Length != 0)
                            {
                                last = reader.Consumed;
                            }

                            reader.Advance(length);
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    reader.Advance(1);
                    continue;
                }

                if (reader.End)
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
        public static Utf8StringSequence TrimEnd(this Utf8StringSequence source, string unicodeString)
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
        public static Utf8StringSequence TrimEnd(this Utf8StringSequence source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
