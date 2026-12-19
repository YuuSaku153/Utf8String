// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringMemoryExpansions
    {
        /// <summary>
        /// Determines whether the specified byte value matches the first byte of the Utf8StringMemory.<br/>
        /// Utf8StringMemory の最初のバイトが指定されたバイト値と一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The byte value to compare. / 比較するバイト値。</param>
        /// <returns>
        /// true if the first byte matches the specified value; otherwise, false.<br/>
        /// 最初のバイトが指定された値と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool StartsWith(in this Utf8StringMemory source, byte value)
        {
            return source._source.Span.StartsWith(value);
        }

        /// <summary>
        /// Determines whether the Utf8StringMemory starts with the specified character.<br/>
        /// Utf8StringMemory が指定された文字で始まるかどうかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The character to compare. / 比較する文字。</param>
        /// <returns>
        /// true if the Utf8StringMemory starts with the specified character; otherwise, false.<br/>
        /// Utf8StringMemory が指定された文字で始まる場合は true、そうでない場合は false。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static bool StartsWith(in this Utf8StringMemory source, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return source.Span.StartsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory starts with the specified Unicode character (Rune).<br/>
        /// 指定された Utf8StringMemory が指定された Unicode 文字 (Rune) で始まるかどうかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Rune to compare. / 比較する Rune。</param>
        /// <returns>
        /// true if the Utf8StringMemory starts with the specified Rune; otherwise, false.<br/>
        /// Utf8StringMemory が指定された Rune で始まる場合は true、そうでない場合は false。
        /// </returns>
        public static bool StartsWith(in this Utf8StringMemory source, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return source.Span.StartsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較するUtf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringSequence value, StringComparison comparisonType)
        {
            return source.Span.StartsWith(value, comparisonType);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringSpan value, StringComparison comparisonType)
        {
            return source.Span.StartsWith(value, comparisonType);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringMemory value, StringComparison comparisonType)
        {
            return source.Span.StartsWith(value.Span, comparisonType);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較するUtf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.Span.StartsWith(value, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.Span.StartsWith(value, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.Span.StartsWith(value.Span, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較するUtf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)
        {
            return source.Span.StartsWith(value, out matchLength, comparisonType);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)
        {
            return source.Span.StartsWith(value, out matchLength, comparisonType);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)
        {
            return source.Span.StartsWith(value.Span, out matchLength, comparisonType);
        }

    }
}
