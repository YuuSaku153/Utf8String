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
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Determines whether the end of the Utf8StringSpan matches the specified byte value.<br/>
        /// 指定されたバイト値で Utf8StringSpan の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="source">Utf8StringSpan check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The byte value to compare. / 比較するバイト値。</param>
        /// <returns>
        /// true if the Utf8StringSpan ends with the specified byte value; otherwise, false.<br/>
        /// Utf8StringSpan が指定されたバイト値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool EndsWith(in this Utf8StringSpan source, byte value)
        {
            var buffer = (stackalloc byte[1] { value });
            return source.EndsWith(buffer);
        }

        /// <summary>
        /// Determines whether the end of the Utf8StringSpan matches the specified character value.<br/>
        /// 指定された文字値で Utf8StringSequence の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="source">Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The character value to compare. / 比較する文字値。</param>
        /// <returns>
        /// true if the Utf8StringSpan ends with the specified character value; otherwise, false.
        /// Utf8StringSpan が指定された文字値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static bool EndsWith(in this Utf8StringSpan source, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return source.EndsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the end of the Utf8StringSpan matches the specified Rune value.<br/>
        /// 指定された Rune 値で Utf8StringSpan の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="source">Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Rune value to compare. / 比較する Rune 値。</param>
        /// <returns>
        /// true if the Utf8StringSpan ends with the specified Rune value; otherwise, false.<br/>
        /// Utf8StringSpan が指定された Rune 値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        public static bool EndsWith(in this Utf8StringSpan source, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return source.EndsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the end of this Utf8StringSpan matches the specified Utf8StringSequence using an ordinal comparison.<br/>
        /// この Utf8StringSpan の末尾が、指定された Utf8StringSequence と序数比較で一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to test. / 検証対象の Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSequence to compare to the end of this Utf8StringSpan. / この Utf8StringSpan の末尾と比較する Utf8StringSequence。</param>
        /// <returns>true if value matches the end of this Utf8StringSpan; otherwise, false.<br/>
        /// 一致した場合は true、一致しなかった場合は false を返します。</returns>
        internal static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSequence value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (source.Length < value.Length)
            {
                return false;
            }

            int offset = source.Length - (int)value.Length;
            return source.Slice(offset, (int)value.Length).SequenceEqual(value);
        }

        /// <summary>
        /// Determines whether the end of this Utf8StringSpan matches the specified Utf8StringSpan using an ordinal comparison.<br/>
        /// この Utf8StringSpan の末尾が、指定された Utf8StringSpan と序数比較で一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to test. / 検証対象の Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSpan to compare to the end of this Utf8StringSpan. / この Utf8StringSpan の末尾と比較する Utf8StringSpan。</param>
        /// <returns>true if value matches the end of this Utf8StringSpan; otherwise, false.<br/>
        /// 一致した場合は true、一致しなかった場合は false を返します。</returns>
        internal static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSpan value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (source.Length < value.Length)
            {
                return false;
            }

            int offset = source.Length - value.Length;
            return source.Slice(offset, value.Length).SequenceEqual(value);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringMemory と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringMemory to compare. / 比較する Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringMemory value, StringComparison comparisonType)
        {
            return source.EndsWith(value.Span, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSequence と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較する Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <exception cref="ArgumentOutOfRangeException">value length exceeds int.MaxValue. / value の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSequence value, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, int.MaxValue, nameof(value));

            if (comparisonType == StringComparison.Ordinal)
            {
                return source.EndsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).EndsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSpan と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSpan to compare. / 比較する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return source.EndsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).EndsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringMemory と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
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
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.EndsWith(value.Span, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSequence と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較する Utf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">value length exceeds int.MaxValue. / value の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, int.MaxValue, nameof(value));

            if (value.IsEmpty)
            {
                matchLength = 0;
                return true;
            }
            if (source.IsEmpty)
            {
                matchLength = 0;
                return false;
            }

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)value.Length);
            using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
            using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
            var lenASpan = charsA.Span.Slice(0, lenA);
            var lenBSpan = charsB.Span.Slice(0, lenB);
            if (compareInfo.IsSuffix(lenASpan, lenBSpan, options, out matchLength))
            {
                matchLength = Encoding.UTF8.GetByteCount(lenASpan.Slice(lenASpan.Length - matchLength, matchLength));
                return true;
            }
            matchLength = 0;
            return false;
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSpan と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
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
        [SkipLocalsInit]
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            if (value.IsEmpty)
            {
                matchLength = 0;
                return true;
            }
            if (source.IsEmpty)
            {
                matchLength = 0;
                return false;
            }

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
            using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
            using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
            var lenASpan = charsA.Span.Slice(0, lenA);
            var lenBSpan = charsB.Span.Slice(0, lenB);
            if (compareInfo.IsSuffix(lenASpan, lenBSpan, options, out matchLength))
            {
                matchLength = Encoding.UTF8.GetByteCount(lenASpan.Slice(lenASpan.Length - matchLength, matchLength));
                return true;
            }
            matchLength = 0;
            return false;
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringMemory と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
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
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)
        {
            return source.EndsWith(value.Span, out matchLength, comparisonType);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSequence と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較する Utf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <exception cref="ArgumentOutOfRangeException">value length exceeds int.MaxValue. / value の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, int.MaxValue, nameof(value));

            if (comparisonType == StringComparison.Ordinal)
            {
                if (source.EndsWith(value))
                {
                    matchLength = (int)value.Length;
                    return true;
                }
            }
            else if (comparisonType == StringComparison.OrdinalIgnoreCase)
            {
                if (source.EndsWith(value, StringComparison.OrdinalIgnoreCase))
                {
                    matchLength = (int)value.Length;
                    return true;
                }
            }
            else
            {
                var (compareInfo, options) = comparisonType.ToCompareInfoAndOptions();
                return source.EndsWith(value, out matchLength, compareInfo, options);
            }

            matchLength = 0;
            return false;
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSpan と一致するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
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
        [SkipLocalsInit]
        public static bool EndsWith(in this Utf8StringSpan source, in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                if (source.EndsWith(value))
                {
                    matchLength = value.Length;
                    return true;
                }
            }
            else if (comparisonType == StringComparison.OrdinalIgnoreCase)
            {
                if (source.EndsWith(value, StringComparison.OrdinalIgnoreCase))
                {
                    matchLength = value.Length;
                    return true;
                }
            }
            else
            {
                var (compareInfo, options) = comparisonType.ToCompareInfoAndOptions();
                return source.EndsWith(value, out matchLength, compareInfo, options);
            }

            matchLength = 0;
            return false;
        }

    }
}
