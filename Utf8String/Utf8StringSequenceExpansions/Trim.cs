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
        /// Trims all leading and trailing white-space characters from the specified UTF-8 string.<br/>
        /// UTF-8 文字列から先頭と末尾のすべての空白文字をトリムします。
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source)
        {
            return source
                .TrimStart(Utf8String.WhiteSpacesSearchValues)
                .TrimEnd(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Trims the specified UTF-8 string from the start or end of the Utf8StringSequence.<br/>
        /// 指定された UTF-8 文字列を Utf8StringSequence の先頭や末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the start or end. / 先頭や末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source, scoped in Utf8StringMemory trimString)
        {
            return source.Trim(trimString.Span);
        }

        /// <summary>
        /// Trims the specified UTF-8 string from the start or end of the Utf8StringSequence.<br/>
        /// 指定された UTF-8 文字列を Utf8StringSequence の先頭や末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the start or end. / 先頭や末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source, scoped in Utf8StringSpan trimString)
        {
            return source.Trim(trimString._source);
        }

        /// <summary>
        /// Trims all leading and trailing occurrences of the specified strings from the Utf8StringSequence.<br/>
        /// Utf8StringSequence から指定された文字列の先頭と末尾のすべての出現を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimStrings">The strings to trim from the start and end. / 先頭と末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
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
            return source.TrimStartMulti(bytesArray, lengthOfBytesArray).TrimEndMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Trims all leading and trailing bytes that match any of the byte values in the specified span from the Utf8StringSequence.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての先頭と末尾バイトを Utf8StringSequence から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimBytes">The span of bytes to trim. / 削除するバイト値のスパン。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source, scoped in ReadOnlySpan<byte> trimBytes)
        {
            return source.TrimStart(trimBytes).TrimEnd(trimBytes);
        }

        /// <summary>
        /// Trims all leading and trailing characters that match any of the specified character values from the Utf8StringSequence.<br/>
        /// 指定された文字値のいずれかに一致するすべての先頭と末尾の文字を Utf8StringSequence から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSpan。</param>
        /// <param name="trimChars">The character values to trim. / 削除する文字値。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source, params scoped ReadOnlySpan<char> trimChars)
        {
            var maxByteCount = Encoding.UTF8.GetMaxByteCount(trimChars.Length);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(trimChars.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(trimChars, ref bytesArray, ref lengthOfBytesArray);
            return source.TrimStartMulti(bytesArray, lengthOfBytesArray).TrimEndMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Trims all leading and trailing Unicode characters (represented as Rune values) from the Utf8StringSequence.<br/>
        /// Utf8StringSequence から先頭と末尾のすべての Unicode 文字（Rune 値で表される）を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimRunes">The Unicode character values to trim. / 削除する Unicode 文字値。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source, params scoped ReadOnlySpan<Rune> trimRunes)
        {
            var maxByteCount = checked(trimRunes.Length * 4);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(trimRunes.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(trimRunes, ref bytesArray, ref lengthOfBytesArray);
            return source.TrimStartMulti(bytesArray, lengthOfBytesArray).TrimEndMulti(bytesArray, lengthOfBytesArray);
        }

        /// <summary>
        /// Trims all leading and trailing Utf8SearchValues from the Utf8StringSequence.<br/>
        /// Utf8StringSequence から先頭と末尾のすべての Utf8SearchValues を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimValues">The Unicode character values to trim. / 削除する Unicode 文字値。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence Trim(in this Utf8StringSequence source, Utf8SearchValues trimValues)
        {
            return source.TrimStart(trimValues).TrimEnd(trimValues);
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use Trim(Utf8StringSpan trimString) instead.", true)]
        public static Utf8StringSequence Trim(this Utf8StringSequence source, string unicodeString)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use Trim(ReadOnlySpan<Utf8StringMemory> trimStrings) instead.", true)]
        public static Utf8StringSequence Trim(this Utf8StringSequence source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
