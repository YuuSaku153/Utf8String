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
            return source.TrimEnd(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSpan if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSpan の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, scoped Utf8StringSpan trimString)
        {
            if (source.Length <= 0 || trimString.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimString.Length)
            {
                return source;
            }

            var start = source.Length - trimString.Length;

            while (source.Slice(start, trimString.Length).SequenceEqual(trimString))
            {
                source = source.Slice(0, start);
                start = source.Length - trimString.Length;

                if (start < 0)
                {
                    return source;
                }
            }
            return source;
        }

        /// <summary>
        /// Removes all trailing bytes that match any value in the specified span from the Utf8StringSpan.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての末尾バイトを Utf8StringSpan から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to trim. / トリムする Utf8StringSpan インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the end. / 末尾から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringSpan with trailing matching bytes removed. / 末尾の一致するバイトが削除された Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, scoped ReadOnlySpan<byte> trimBytes)
        {
            if (trimBytes.Length <= 0)
            {
                return source;
            }

            var trimed = source;

            while (!trimed.IsEmpty && trimBytes.IndexOf(trimed[^1]) >= 0)
            {
                trimed = trimed.Slice(0, trimed.Length - 1);
            }

            return trimed;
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
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimChars);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimChars, buffer.Span);
            return source.TrimEnd(concatenate);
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
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimRunes);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimRunes, buffer.Span);
            return source.TrimEnd(concatenate);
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
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimEnd(concatenate);
        }

        /// <summary>
        /// Removes the specified UTF-8 strings from the end of the Utf8StringSpan if it ends with any of those strings.<br/>
        /// 指定された UTF-8 文字列のいずれかで終わる場合、Utf8StringSpan の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimStrings">The strings to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimEnd(this Utf8StringSpan source, scoped in Utf8StringMultiSpan trimStrings)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimEnd(concatenate);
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
        private static Utf8StringSpan TrimEnd(this Utf8StringSpan source, scoped ConcatenateUtf8Strings trimValues)
        {
            if (source.Length <= 0)
            {
                return source;
            }

            if (trimValues.Count <= 0)
            {
                return source;
            }

            var trimed = source;

            while (Utf8String.EndsWithAny(trimed, in trimValues, out int matchLength) >= 0 && matchLength >= 0)
            {
                trimed = trimed.Slice(0, trimed.Length - matchLength);
            }

            return trimed;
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

            if (trimValues.Count <= 0)
            {
                return source;
            }

            var trimed = source;

            while (Utf8String.EndsWithAny(trimed, trimValues, out int matchLength) >= 0 && matchLength >= 0)
            {
                trimed = trimed.Slice(0, trimed.Length - matchLength);
            }

            return trimed;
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
