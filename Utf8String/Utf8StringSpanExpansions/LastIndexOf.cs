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
        /// Finds the zero-based index of the first occurrence of the specified byte value in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で指定されたバイト値の最後の出現位置のゼロベースのインデックスを検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to search. / 検索対象の Utf8StringSpan インスタンス。</param>
        /// <param name="value">The byte value to locate. / 検索するバイト値。</param>
        /// <returns>The zero-based index of the first occurrence, or -1 if not found. <br/>
        /// 最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOf(this Utf8StringSpan source, byte value)
        {
            return source._source.LastIndexOf(value);
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified character in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内の指定された文字の最後の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The character to search for. / 検索する文字。</param>
        /// <returns>The zero-based index of the first occurrence of the character, or -1 if not found. <br/>
        /// 文字の最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static int LastIndexOf(this Utf8StringSpan source, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return source.LastIndexOf(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified Rune in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内の指定された Rune の最後の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Rune to search for. / 検索する Rune。</param>
        /// <returns>The zero-based index of the first occurrence of the Rune, or -1 if not found. <br/>
        /// Rune の最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        public static int LastIndexOf(this Utf8StringSpan source, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return source.LastIndexOf(buffer.Slice(0, bytesWritten));
        }

        internal static int LastIndexOf(this Utf8StringSpan source, Utf8StringSequence value)
        {
            if (value.IsEmpty)
            {
                return source.Length;
            }
            if (source.Length < value.Length)
            {
                return -1;
            }

            var firstSpan = value.FirstSpan;
            byte firstByte;

            if (firstSpan.Length > 0)
            {
                firstByte = firstSpan[0];
            }
            else
            {
                (new SequenceReader<byte>(value)).TryPeek(out firstByte);
            }

            var target = firstByte;
            var length = (int)value.Length;
            var index = 0;
            var span = source._source;

            while ((index = span.LastIndexOf<byte>(target)) >= 0)
            {
                if (length == 1)
                {
                    return index;
                }
                if (index + length <= source._source.Length)
                {
                    if (source._source.Slice(index, length).SequenceEqual(value))
                    {
                        return index;
                    }
                }
                span = span.Slice(0, index);
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int LastIndexOf(this Utf8StringSpan source, scoped in Utf8StringSpan value)
        {
            return source._source.LastIndexOf(value);
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringMemory within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringMemory の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOf(this Utf8StringSpan source, in Utf8StringMemory value, StringComparison comparisonType)
        {
            return source.LastIndexOf(value.Span, comparisonType);
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSequence within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSequence の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(this Utf8StringSpan source, in Utf8StringSequence value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return source.LastIndexOf(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return source.Length;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)value.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                var index = charsA.Span.Slice(0, lenA).LastIndexOf(charsB.Span.Slice(0, lenB), comparisonType);
                if (index >= 0)
                {
                    return source.Length - Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, lenA - index));
                }
                return -1;
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSpan within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSpan の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(this Utf8StringSpan source, scoped in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return source.LastIndexOf(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return source.Length;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                var index = charsA.Span.Slice(0, lenA).LastIndexOf(charsB.Span.Slice(0, lenB), comparisonType);
                if (index >= 0)
                {
                    return source.Length - Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, lenA - index));
                }
                return -1;
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringMemory within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringMemory の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.<br/>
        /// このメソッドが返るときには、指定された value と一致する source 内のバイト長を含みます。
        /// 言語的な比較が実行された場合、これは value の長さと異なる可能性があります。
        /// source 内で value が見つからない場合は 0 に設定されます。
        /// </param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOf(this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)
        {
            return source.LastIndexOf(value.Span, out matchLength, comparisonType);
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSequence within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSequence の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.<br/>
        /// このメソッドが返るときには、指定された value と一致する source 内のバイト長を含みます。
        /// 言語的な比較が実行された場合、これは value の長さと異なる可能性があります。
        /// source 内で value が見つからない場合は 0 に設定されます。
        /// </param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <exception cref="ArgumentOutOfRangeException">value length exceeds int.MaxValue. / value の長さが int.MaxValue を超えています。</exception>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, int.MaxValue, nameof(value));

            if (comparisonType == StringComparison.Ordinal)
            {
                var index = source.LastIndexOf(value);
                matchLength = index != -1 ? (int)value.Length : 0;
                return index;
            }
            else if (comparisonType == StringComparison.OrdinalIgnoreCase)
            {
                var index = source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase);
                matchLength = index != -1 ? (int)value.Length : 0;
                return index;
            }
            else
            {
                var (compareInfo, options) = comparisonType.ToCompareInfoAndOptions();
                return source.LastIndexOf(value, out matchLength, compareInfo, options);
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSpan within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSpan の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.<br/>
        /// このメソッドが返るときには、指定された value と一致する source 内のバイト長を含みます。
        /// 言語的な比較が実行された場合、これは value の長さと異なる可能性があります。
        /// source 内で value が見つからない場合は 0 に設定されます。
        /// </param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(this Utf8StringSpan source, scoped in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                var index = source.LastIndexOf(value);
                matchLength = index != -1 ? value.Length : 0;
                return index;
            }
            else if (comparisonType == StringComparison.OrdinalIgnoreCase)
            {
                var index = source.LastIndexOf(value, StringComparison.OrdinalIgnoreCase);
                matchLength = index != -1 ? value.Length : 0;
                return index;
            }
            else
            {
                var (compareInfo, options) = comparisonType.ToCompareInfoAndOptions();
                return source.LastIndexOf(value, out matchLength, compareInfo, options);
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringMemory within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringMemory の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.<br/>
        /// このメソッドが返るときには、指定された value と一致する source 内のバイト長を含みます。
        /// 言語的な比較が実行された場合、これは value の長さと異なる可能性があります。
        /// source 内で value が見つからない場合は 0 に設定されます。
        /// </param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOf(this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            return source.LastIndexOf(value.Span, out matchLength, compareInfo, options);
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSequence within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSequence の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.<br/>
        /// このメソッドが返るときには、指定された value と一致する source 内のバイト長を含みます。
        /// 言語的な比較が実行された場合、これは value の長さと異なる可能性があります。
        /// source 内で value が見つからない場合は 0 に設定されます。
        /// </param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">value length exceeds int.MaxValue. / value の長さが int.MaxValue を超えています。</exception>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Length, int.MaxValue, nameof(value));

            if (value.IsEmpty)
            {
                matchLength = 0;
                return source.Length;
            }

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)value.Length);
            using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
            var index = compareInfo.LastIndexOf(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options, out matchLength);
            if (index >= 0)
            {
                var length = source.Length - Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, lenA - index));
                matchLength = Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, matchLength));
                return length;
            }
            matchLength = 0;
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSpan within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSpan の最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="matchLength">
        /// When this method returns, it contains the byte length of the portion within `source` that matches the specified value.
        /// This may be different than the length of value if a linguistic comparison is performed.
        /// Set to 0 if value is not found within source.<br/>
        /// このメソッドが返るときには、指定された value と一致する source 内のバイト長を含みます。
        /// 言語的な比較が実行された場合、これは value の長さと異なる可能性があります。
        /// source 内で value が見つからない場合は 0 に設定されます。
        /// </param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(this Utf8StringSpan source, scoped in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)
        {
            if (value.IsEmpty)
            {
                matchLength = 0;
                return source.Length;
            }

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount(source.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
            using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(source, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
            var index = compareInfo.LastIndexOf(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options, out matchLength);
            if (index >= 0)
            {
                var length = source.Length - Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, lenA - index));
                matchLength = Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, matchLength));
                return length;
            }
            matchLength = 0;
            return -1;
        }

    }
}
