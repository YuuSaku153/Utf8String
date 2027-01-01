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
        /// Removes all trailing whitespace characters from the end of the UTF-8 string.<br/>
        /// UTF-8 文字列の末尾からすべての空白文字を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source)
        {
            return source.TrimEnd(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringMemory if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringMemory の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, scoped in Utf8StringMemory trimString)
        {
            return source.TrimEnd(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringMemory if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringMemory の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, scoped Utf8StringSpan trimString)
        {
            if (source.Length <= 0 || trimString.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimString.Length)
            {
                return source;
            }

            var span = source._source.Span;
            var trimed = source;
            var start = span.Length - trimString.Length;

            while (span.Slice(start, trimString.Length).SequenceEqual(trimString))
            {
                trimed = trimed.Slice(0, start);
                span = span.Slice(0, start);
                start = span.Length - trimString.Length;

                if (start < 0)
                {
                    return trimed;
                }
            }
            return trimed;
        }

        /// <summary>
        /// Removes all trailing bytes that match any value in the specified span from the Utf8StringMemory.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての末尾バイトを Utf8StringMemory から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory instance to trim. / トリムする Utf8StringMemory インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the end. / 末尾から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringMemory with trailing matching bytes removed. / 末尾の一致するバイトが削除された Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, scoped ReadOnlySpan<byte> trimBytes)
        {
            return source.AsMemory().TrimEnd(trimBytes);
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
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, params scoped ReadOnlySpan<char> trimChars)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimChars);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimChars, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Trims all trailing characters that are contained in the specified array of Rune values from the end of the Utf8StringMemory.<br/>
        /// Utf8StringMemory の末尾から、指定された Rune 値の配列に含まれるすべての文字を切り取ります。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimRunes">The runes to remove from the end. / 末尾から削除する Rune。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [SkipLocalsInit]
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, params scoped ReadOnlySpan<Rune> trimRunes)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimRunes);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimRunes, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Removes the specified UTF-8 strings from the end of the Utf8StringMemory if it ends with any of those strings.<br/>
        /// 指定された UTF-8 文字列のいずれかで終わる場合、Utf8StringMemory の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimStrings">The strings to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [SkipLocalsInit]
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Removes the specified UTF-8 strings from the end of the Utf8StringMemory if it ends with any of those strings.<br/>
        /// 指定された UTF-8 文字列のいずれかで終わる場合、Utf8StringMemory の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 切り詰める Utf8StringMemory。</param>
        /// <param name="trimStrings">The strings to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [SkipLocalsInit]
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, in Utf8StringMultiSpan trimStrings)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Removes all occurrences of any of the specified search values from the end of the Utf8StringMemory.<br/>
        /// Utf8StringMemory の末尾から、指定された検索値のいずれかの出現をすべて削除します。<br/>
        /// This method uses optimized search values for efficient trimming operations.<br/>
        /// このメソッドは、効率的な切り詰め操作のために最適化された検索値を使用します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 削除を行う Utf8StringMemory。</param>
        /// <param name="trimValues">The search values containing the strings to remove from the end. / 末尾から削除する文字列を含む検索値。</param>
        /// <returns>The Utf8StringMemory with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringMemory。</returns>
        private static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, in ConcatenateUtf8Strings trimValues)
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

            while (Utf8String.EndsWithAny(trimed.Span, in trimValues, out int matchLength) >= 0 && matchLength >= 0)
            {
                trimed = trimed.Slice(0, trimed.Length - matchLength);
            }

            return trimed;
        }

        /// <summary>
        /// Removes all occurrences of any of the specified search values from the end of the Utf8StringMemory.<br/>
        /// Utf8StringMemory の末尾から、指定された検索値のいずれかの出現をすべて削除します。<br/>
        /// This method uses optimized search values for efficient trimming operations.<br/>
        /// このメソッドは、効率的な切り詰め操作のために最適化された検索値を使用します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to trim. / 削除を行う Utf8StringMemory。</param>
        /// <param name="trimValues">The search values containing the strings to remove from the end. / 末尾から削除する文字列を含む検索値。</param>
        /// <returns>The Utf8StringMemory with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringMemory。</returns>
        public static Utf8StringMemory TrimEnd(in this Utf8StringMemory source, Utf8SearchValues trimValues)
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

            while (Utf8String.EndsWithAny(trimed.Span, trimValues, out int matchLength) >= 0 && matchLength >= 0)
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
        public static Utf8StringMemory TrimEnd(this Utf8StringMemory source, string unicodeString)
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
        public static Utf8StringMemory TrimEnd(this Utf8StringMemory source, params ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
