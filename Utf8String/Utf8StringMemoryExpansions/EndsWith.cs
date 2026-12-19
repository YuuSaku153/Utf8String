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
        /// Determines whether the end of the Utf8StringMemory matches the specified byte value.<br/>
        /// 指定されたバイト値で Utf8StringMemory の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="source">Utf8StringMemoryto check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The byte value to compare. / 比較するバイト値。</param>
        /// <returns>
        /// true if the Utf8StringMemory ends with the specified byte value; otherwise, false.<br/>
        /// Utf8StringMemory が指定されたバイト値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool EndsWith(in this Utf8StringMemory source, byte value)
        {
            var buffer = (stackalloc byte[1] { value });
            return source.Span.EndsWith(buffer);
        }

        /// <summary>
        /// Determines whether the end of the Utf8StringMemory matches the specified character value.<br/>
        /// 指定された文字値で Utf8StringMemory の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="source">Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The character value to compare. / 比較する文字値。</param>
        /// <returns>
        /// true if the Utf8StringMemory ends with the specified character value; otherwise, false.<br/>
        /// Utf8StringMemory が指定された文字値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static bool EndsWith(in this Utf8StringMemory source, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return source.Span.EndsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the end of the Utf8StringMemory matches the specified Rune value.<br/>
        /// 指定された Rune 値で Utf8StringMemory の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="source">Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Rune value to compare. / 比較する Rune 値。</param>
        /// <returns>
        /// true if the Utf8StringMemory ends with the specified Rune value; otherwise, false.<br/>
        /// Utf8StringMemory が指定された Rune 値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        public static bool EndsWith(in this Utf8StringMemory source, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return source.Span.EndsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringSequence と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較する Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringSequence value, StringComparison comparisonType)
        {
            return source.Span.EndsWith(value, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringSpan と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to compare. / 比較する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringSpan value, StringComparison comparisonType)
        {
            return source.Span.EndsWith(value, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringMemory.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringMemory と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringMemory to compare. / 比較する Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringMemory value, StringComparison comparisonType)
        {
            return source.Span.EndsWith(value.Span, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringSequence と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較する Utf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)
        {
            return source.Span.EndsWith(value, out matchLength, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringSpan と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to compare. / 比較する Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)
        {
            return source.Span.EndsWith(value, out matchLength, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringMemory.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringMemory と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringMemory to compare. / 比較する Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)
        {
            return source.Span.EndsWith(value.Span, out matchLength, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringSequence と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較する Utf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.Span.EndsWith(value, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringSpan と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to compare. / 比較する Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.Span.EndsWith(value, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringMemory.<br/>
        /// 指定された Utf8StringMemory の末尾が、指定された Utf8StringMemory と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringMemory to compare. / 比較する Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringMemory source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.Span.EndsWith(value.Span, out matchLength, compareInfo, options);
        }

    }
}
