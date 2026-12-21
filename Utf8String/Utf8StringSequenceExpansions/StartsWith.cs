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
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Determines whether the specified byte value matches the first byte of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の最初のバイトが指定されたバイト値と一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The byte value to compare. / 比較するバイト値。</param>
        /// <returns>
        /// true if the first byte matches the specified value; otherwise, false.<br/>
        /// 最初のバイトが指定された値と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool StartsWith(in this Utf8StringSequence source, byte value)
        {
            var buffer = (stackalloc byte[1] { value });
            return source.StartsWith(buffer);
        }

        /// <summary>
        /// Determines whether the Utf8StringSequence starts with the specified character.<br/>
        /// Utf8StringSequence が指定された文字で始まるかどうかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The character to compare. / 比較する文字。</param>
        /// <returns>
        /// true if the Utf8StringSequence starts with the specified character; otherwise, false.<br/>
        /// Utf8StringSequence が指定された文字で始まる場合は true、そうでない場合は false。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static bool StartsWith(in this Utf8StringSequence source, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return source.StartsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence starts with the specified Unicode character (Rune).<br/>
        /// 指定された Utf8StringSequence が指定された Unicode 文字 (Rune) で始まるかどうかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Rune to compare. / 比較する Rune。</param>
        /// <returns>
        /// true if the Utf8StringSequence starts with the specified Rune; otherwise, false.<br/>
        /// Utf8StringSequence が指定された Rune で始まる場合は true、そうでない場合は false。
        /// </returns>
        public static bool StartsWith(in this Utf8StringSequence source, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return source.StartsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the beginning of this Utf8StringSequence matches the specified Utf8StringSequence using an ordinal comparison.<br/>
        /// この Utf8StringSequence の先頭が、指定された Utf8StringSequence と序数比較で一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to test. / 検証対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to compare to the beginning of this Utf8StringSequence. / この Utf8StringSequence の先頭と比較する Utf8StringSequence。</param>
        /// <returns>true if value matches the beginning of this Utf8StringSequence; otherwise, false.<br/>
        /// 一致した場合は true、一致しなかった場合は false を返します。</returns>
        internal static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSequence value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (source.Length < value.Length)
            {
                return false;
            }

            return source.Slice(0, value.Length).SequenceEqual(value);
        }

        /// <summary>
        /// Determines whether the beginning of this Utf8StringSequence matches the specified Utf8StringSpan using an ordinal comparison.<br/>
        /// この Utf8StringSequence の先頭が、指定された Utf8StringSpan と序数比較で一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to test. / 検証対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to compare to the beginning of this Utf8StringSequence. / この Utf8StringSequence の先頭と比較する Utf8StringSpan。</param>
        /// <returns>true if value matches the beginning of this Utf8StringSequence; otherwise, false.<br/>
        /// 一致した場合は true、一致しなかった場合は false を返します。</returns>
        internal static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSpan value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (source.Length < value.Length)
            {
                return false;
            }

            return source.Slice(0, value.Length).SequenceEqual(value);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">source length exceeds int.MaxValue. / source の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringMemory value, StringComparison comparisonType)
        {
            return source.StartsWith(value.Span, comparisonType);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to compare. / Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">source or value length exceeds int.MaxValue. / source または value の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSequence value, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, int.MaxValue, nameof(source));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, int.MaxValue, nameof(value));

            if (comparisonType == StringComparison.Ordinal)
            {
                return source.StartsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)source.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(checked((int)value.Length));
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).StartsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">source length exceeds int.MaxValue. / source の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSpan value, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, int.MaxValue, nameof(source));

            if (comparisonType == StringComparison.Ordinal)
            {
                return source.StartsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)source.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).StartsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">source length exceeds int.MaxValue. / source の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.StartsWith(value.Span, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to compare. / Utf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">source or value length exceeds int.MaxValue. / source または value の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, int.MaxValue, nameof(source));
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

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount((int)source.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)value.Length);
            using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
            using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
            if (compareInfo.IsPrefix(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options, out matchLength))
            {
                matchLength = Encoding.UTF8.GetByteCount(charsA.Span.Slice(0, matchLength));
                return true;
            }
            matchLength = 0;
            return false;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">source length exceeds int.MaxValue. / source の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, int.MaxValue, nameof(source));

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

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount((int)source.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
            using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
            using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
            if (compareInfo.IsPrefix(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options, out matchLength))
            {
                matchLength = Encoding.UTF8.GetByteCount(charsA.Span.Slice(0, matchLength));
                return true;
            }
            matchLength = 0;
            return false;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">source length exceeds int.MaxValue. / source の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)
        {
            return source.StartsWith(value.Span, out matchLength, comparisonType);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to compare. / Utf8StringSequence。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">source or value length exceeds int.MaxValue. / source または value の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, int.MaxValue, nameof(source));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, int.MaxValue, nameof(value));

            if (comparisonType == StringComparison.Ordinal)
            {
                if (source.StartsWith(value))
                {
                    matchLength = (int)value.Length;
                    return true;
                }
            }
            else if (comparisonType == StringComparison.OrdinalIgnoreCase)
            {
                if (source.StartsWith(value, StringComparison.OrdinalIgnoreCase))
                {
                    matchLength = (int)value.Length;
                    return true;
                }
            }
            else
            {
                var (compareInfo, options) = comparisonType.ToCompareInfoAndOptions();
                return source.StartsWith(value, out matchLength, compareInfo, options);
            }

            matchLength = 0;
            return false;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">source length exceeds int.MaxValue. / source の長さが int.MaxValue を超えています。</exception>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [SkipLocalsInit]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(source.Length, int.MaxValue, nameof(source));

            if (comparisonType == StringComparison.Ordinal)
            {
                if (source.StartsWith(value))
                {
                    matchLength = value.Length;
                    return true;
                }
            }
            else if (comparisonType == StringComparison.OrdinalIgnoreCase)
            {
                if (source.StartsWith(value, StringComparison.OrdinalIgnoreCase))
                {
                    matchLength = value.Length;
                    return true;
                }
            }
            else
            {
                var (compareInfo, options) = comparisonType.ToCompareInfoAndOptions();
                return source.StartsWith(value, out matchLength, compareInfo, options);
            }

            matchLength = 0;
            return false;
        }

    }
}
