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
        /// Removes all leading whitespace characters from the UTF-8 string.<br/>
        /// UTF-8 文字列の先頭の空白文字をすべて削除します。
        /// </summary>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source)
        {
            return source.TrimStart(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringSpan if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringSpan の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimString">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, scoped in Utf8StringMemory trimString)
        {
            return source.TrimStart(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the beginning of the Utf8StringSpan if it starts with that string.<br/>
        /// 指定された UTF-8 文字列で始まる場合、Utf8StringSpan の先頭からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimString">The string to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan. / 切り詰められた Utf8StringSpan。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, scoped Utf8StringSpan trimString)
        {
            if (source.Length <= 0 || trimString.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimString.Length)
            {
                return source;
            }

            while (source.Length >= trimString.Length && source.Slice(0, trimString.Length).SequenceEqual(trimString))
            {
                source = source.Slice(trimString.Length);
            }

            return source;
        }

        /// <summary>
        /// Removes all leading bytes that match any value in the specified span from the Utf8StringSpan.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての先頭バイトを Utf8StringSpan から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to trim. / トリムする Utf8StringSpan インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the start. / 先頭から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringSpan with leading matching bytes removed. / 先頭の一致するバイトが削除された Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, scoped ReadOnlySpan<byte> trimBytes)
        {
            if (trimBytes.Length <= 0)
            {
                return source;
            }

            var trimed = source;

            while (!trimed.IsEmpty && trimBytes.IndexOf(trimed[0]) >= 0)
            {
                trimed = trimed.Slice(1, trimed.Length - 1);
            }

            return trimed;
        }

        /// <summary>
        /// Removes all leading occurrences of the specified characters from the Utf8StringSpan.<br/>
        /// Utf8StringSpan から指定された文字の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 削除を行う Utf8StringSpan。</param>
        /// <param name="trimChars">The characters to remove from the start. / 先頭から削除する文字。</param>
        /// <returns>The trimmed Utf8StringSpan with leading matching characters removed. / 先頭の一致する文字が削除された Utf8StringSpan。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, params scoped ReadOnlySpan<char> trimChars)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimChars);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimChars, buffer.Span);
            return source.TrimStart(concatenate);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified runes from the Utf8StringSpan.<br/>
        /// Utf8StringSpan から指定された文字（Rune）の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 削除を行う Utf8StringSpan。</param>
        /// <param name="trimRunes">The runes to remove from the start. / 先頭から削除する文字（Rune）。</param>
        /// <returns>The trimmed Utf8StringSpan with leading matching runes removed. / 先頭の一致する文字が削除された Utf8StringSpan。</returns>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, params scoped ReadOnlySpan<Rune> trimRunes)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimRunes);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimRunes, buffer.Span);
            return source.TrimStart(concatenate);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified runes from the Utf8StringSpan.<br/>
        /// Utf8StringSpan から指定された文字（Rune）の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 削除を行う Utf8StringSpan。</param>
        /// <param name="trimStrings">The strings to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan with leading matching runes removed. / 先頭の一致する文字が削除された Utf8StringSpan。</returns>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, scoped in Utf8StringMultiSpan trimStrings)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimStart(concatenate);
        }

        /// <summary>
        /// Removes all leading occurrences of the specified strings from the Utf8StringSpan.<br/>
        /// Utf8StringSpan から指定された文字列の先頭の出現をすべて削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to trim. / 削除を行う Utf8StringSpan。</param>
        /// <param name="trimStrings">The strings to remove from the start. / 先頭から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSpan with leading matching strings removed. / 先頭の一致する文字列が削除された Utf8StringSpan。</returns>
        [SkipLocalsInit]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimStart(concatenate);
        }

        /// <summary>
        /// Removes all leading bytes that match any byte in the specified search values from the current Utf8StringSpan instance.<br/>
        /// 指定された検索値に含まれるバイトの先頭からの一致をすべて削除します。<br/>
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to trim. <br/>
        /// 先頭を削除対象とする Utf8StringSpan インスタンス。</param>
        /// <param name="trimValues">The Utf8SearchValues containing bytes to remove from the start. <br/>
        /// 先頭から削除するバイトを含む Utf8SearchValues。</param>
        /// <returns>A new Utf8StringSpan instance with leading bytes removed. <br/>
        /// 先頭バイトが削除された新しい Utf8StringSpan インスタンス。</returns>
        private static Utf8StringSpan TrimStart(this Utf8StringSpan source, scoped ConcatenateUtf8Strings trimValues)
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

            while (Utf8String.StartsWithAny(trimed, in trimValues, out int matchLength) >= 0 && matchLength >= 0)
            {
                trimed = trimed.Slice(matchLength);
            }

            return trimed;
        }

        /// <summary>
        /// Removes all leading bytes that match any byte in the specified search values from the current Utf8StringSpan instance.<br/>
        /// 指定された検索値に含まれるバイトの先頭からの一致をすべて削除します。<br/>
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to trim. <br/>
        /// 先頭を削除対象とする Utf8StringSpan インスタンス。</param>
        /// <param name="trimValues">The Utf8SearchValues containing bytes to remove from the start. <br/>
        /// 先頭から削除するバイトを含む Utf8SearchValues。</param>
        /// <returns>A new Utf8StringSpan instance with leading bytes removed. <br/>
        /// 先頭バイトが削除された新しい Utf8StringSpan インスタンス。</returns>
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, Utf8SearchValues trimValues)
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

            while (Utf8String.StartsWithAny(trimed, trimValues, out int matchLength) >= 0 && matchLength >= 0)
            {
                trimed = trimed.Slice(matchLength);
            }

            return trimed;
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimStart(Utf8StringSpan trimString) instead.", true)]
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, string unicodeString)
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
        public static Utf8StringSpan TrimStart(this Utf8StringSpan source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
