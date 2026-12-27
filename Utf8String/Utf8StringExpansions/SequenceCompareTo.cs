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
    public static partial class Utf8StringExpansions
    {
        /// <summary>
        /// Compares two Utf8StringSequence instances lexicographically.<br/>
        /// 2 つの Utf8StringSequence インスタンスを辞書順で比較します。
        /// </summary>
        /// <param name="left">The left sequence to compare.<br/>
        /// 比較対象の左側のシーケンス。</param>
        /// <param name="right">The right sequence to compare.<br/>
        /// 比較対象の右側のシーケンス。</param>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        internal static int SequenceCompareTo(in this Utf8StringSequence left, in Utf8StringSequence right)
        {
            var left_reader = new SequenceReader<byte>(left);
            var right_reader = new SequenceReader<byte>(right);

            while (!left_reader.End && !right_reader.End)
            {
                var left_span = left_reader.UnreadSpan;
                var right_span = right_reader.UnreadSpan;
                var min = Math.Min(left_span.Length, right_span.Length);
                var cmp = left_span.Slice(0, min).SequenceCompareTo(right_span.Slice(0, min));
                if (cmp != 0)
                {
                    return cmp;
                }
                left_reader.Advance(min);
                right_reader.Advance(min);
            }
            return left.Length.CompareTo(right.Length);
        }

        /// <summary>
        /// Compares a Utf8StringSequence with a Utf8StringSpan lexicographically.<br/>
        /// Utf8StringSequence と Utf8StringSpan を辞書順で比較します。
        /// </summary>
        /// <param name="left">The sequence to compare.<br/>
        /// 比較対象のシーケンス。</param>
        /// <param name="right">The span to compare.<br/>
        /// 比較対象のスパン。</param>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        internal static int SequenceCompareTo(in this Utf8StringSequence left, in Utf8StringSpan right)
        {
            var left_reader = new SequenceReader<byte>(left);
            var right_reader = right._source;

            while (!left_reader.End && !right_reader.IsEmpty)
            {
                var left_span = left_reader.UnreadSpan;
                var min = Math.Min(left_span.Length, right_reader.Length);
                var cmp = left_span.Slice(0, min).SequenceCompareTo(right_reader.Slice(0, min));
                if (cmp != 0)
                {
                    return cmp;
                }
                left_reader.Advance(min);
                right_reader = right_reader.Slice(min);
            }
            return left.Length.CompareTo(right.Length);
        }

        /// <summary>
        /// Compares a Utf8StringSpan with a Utf8StringSequence lexicographically.<br/>
        /// Utf8StringSpan と Utf8StringSequence を辞書順で比較します。
        /// </summary>
        /// <param name="left">The span to compare.<br/>
        /// 比較対象のスパン。</param>
        /// <param name="right">The sequence to compare.<br/>
        /// 比較対象のシーケンス。</param>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        internal static int SequenceCompareTo(in this Utf8StringSpan left, in Utf8StringSequence right)
        {
            var left_reader = left._source;
            var right_reader = new SequenceReader<byte>(right);

            while (!left_reader.IsEmpty && !right_reader.End)
            {
                var left_span = left_reader;
                var right_span = right_reader.UnreadSpan;
                var min = Math.Min(left_span.Length, right_span.Length);
                var cmp = left_span.Slice(0, min).SequenceCompareTo(right_span.Slice(0, min));
                if (cmp != 0)
                {
                    return cmp;
                }
                left_reader = left_reader.Slice(min);
                right_reader.Advance(min);
            }
            return ((long)left.Length).CompareTo(right.Length);
        }

        /// <summary>
        /// Compares two Utf8StringSequence instances using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSequence インスタンスを比較します。
        /// </summary>
        /// <param name="left">The left sequence to compare.<br/>
        /// 比較対象の左側のシーケンス。</param>
        /// <param name="right">The right sequence to compare.<br/>
        /// 比較対象の右側のシーケンス。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙型の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">left or right length exceeds int.MaxValue. / left または right の長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSequence left, in Utf8StringSequence right, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(left.Length, int.MaxValue, nameof(left));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(right.Length, int.MaxValue, nameof(right));

            if (comparisonType == StringComparison.Ordinal)
            {
                return left.CompareOrdinal(right);
            }
            else
            {
                int maxCharCountA = Encoding.UTF8.GetMaxCharCount((int)left.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)right.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
                return charsA.Span.Slice(0, lenA).CompareTo(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Compares a Utf8StringSequence with a Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して Utf8StringSequence と Utf8StringSpan を比較します。
        /// </summary>
        /// <param name="left">The sequence to compare.<br/>
        /// 比較対象のシーケンス。</param>
        /// <param name="right">The span to compare.<br/>
        /// 比較対象のスパン。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙型の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">right length exceeds int.MaxValue. / right の長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSequence left, in Utf8StringSpan right, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(left.Length, int.MaxValue, nameof(left));

            if (comparisonType == StringComparison.Ordinal)
            {
                return left.CompareOrdinal(right);
            }
            else
            {
                int maxCharCountA = Encoding.UTF8.GetMaxCharCount((int)left.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(right.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
                return charsA.Span.Slice(0, lenA).CompareTo(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Compares a Utf8StringSpan with a Utf8StringSequence using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して Utf8StringSpan と Utf8StringSequence を比較します。
        /// </summary>
        /// <param name="left">The span to compare.<br/>
        /// 比較対象のスパン。</param>
        /// <param name="right">The sequence to compare.<br/>
        /// 比較対象のシーケンス。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙型の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">right length exceeds int.MaxValue. / right の長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSpan left, in Utf8StringSequence right, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(right.Length, int.MaxValue, nameof(right));

            if (comparisonType == StringComparison.Ordinal)
            {
                return left.CompareOrdinal(right);
            }
            else
            {
                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(left.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)right.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
                return charsA.Span.Slice(0, lenA).CompareTo(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Compares two Utf8StringSpan instances using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSpan インスタンスを比較します。
        /// </summary>
        /// <param name="left">The left span to compare.<br/>
        /// 比較対象の左側スパン。</param>
        /// <param name="right">The right span to compare.<br/>
        /// 比較対象の右側スパン。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙型の値の 1 つ。</param>
        /// <returns>A value indicating the lexicographic relationship between the two spans.<br/>
        /// 2 つのスパンの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSpan left, in Utf8StringSpan right, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return left.CompareOrdinal(right);
            }
            else
            {
                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(left.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(right.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
                return charsA.Span.Slice(0, lenA).CompareTo(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Compares two Utf8StringSequence instances using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSequence インスタンスを比較します。
        /// </summary>
        /// <param name="left">The left sequence to compare.<br/>
        /// 比較対象の左側のシーケンス。</param>
        /// <param name="right">The right sequence to compare.<br/>
        /// 比較対象の右側のシーケンス。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">left or right length exceeds int.MaxValue. / left または right の長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSequence left, in Utf8StringSequence right, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentNullException.ThrowIfNull(compareInfo, nameof(left));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(left.Length, int.MaxValue, nameof(left));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(right.Length, int.MaxValue, nameof(right));

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount((int)left.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)right.Length);
            using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
            return compareInfo.Compare(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options);
        }

        /// <summary>
        /// Compares a Utf8StringSequence with a Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して Utf8StringSequence と Utf8StringSpan を比較します。
        /// </summary>
        /// <param name="left">The sequence to compare.<br/>
        /// 比較対象のシーケンス。</param>
        /// <param name="right">The span to compare.<br/>
        /// 比較対象のスパン。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">left length exceeds int.MaxValue. / left の長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSequence left, in Utf8StringSpan right, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentNullException.ThrowIfNull(compareInfo, nameof(left));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(left.Length, int.MaxValue, nameof(left));

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount((int)left.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount(right.Length);
            using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
            return compareInfo.Compare(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options);
        }

        /// <summary>
        /// Compares a Utf8StringSpan with a Utf8StringSequence using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して Utf8StringSpan と Utf8StringSequence を比較します。
        /// </summary>
        /// <param name="left">The span to compare.<br/>
        /// 比較対象のスパン。</param>
        /// <param name="right">The sequence to compare.<br/>
        /// 比較対象のシーケンス。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">right length exceeds int.MaxValue. / right の長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the lexicographic relationship between the two sequences.<br/>
        /// 2 つのシーケンスの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSpan left, in Utf8StringSequence right, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentNullException.ThrowIfNull(compareInfo, nameof(left));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(right.Length, int.MaxValue, nameof(right));

            int maxCharCountA = Encoding.UTF8.GetMaxCharCount(left.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)right.Length);
            using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
            return compareInfo.Compare(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options);
        }

        /// <summary>
        /// Compares two Utf8StringSpan instances using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSpan インスタンスを比較します。
        /// </summary>
        /// <param name="left">The left span to compare.<br/>
        /// 比較対象の左側スパン。</param>
        /// <param name="right">The right span to compare.<br/>
        /// 比較対象の右側スパン。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns>A value indicating the lexicographic relationship between the two spans.<br/>
        /// 2 つのスパンの辞書順関係を示す値。</returns>
        [SkipLocalsInit]
        internal static int SequenceCompareTo(in this Utf8StringSpan left, in Utf8StringSpan right, CompareInfo compareInfo, CompareOptions options)
        {
            ArgumentNullException.ThrowIfNull(compareInfo, nameof(left));
            int maxCharCountA = Encoding.UTF8.GetMaxCharCount(left.Length);
            int maxCharCountB = Encoding.UTF8.GetMaxCharCount(right.Length);
            using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
            int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
            int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
            return compareInfo.Compare(charsA.Span.Slice(0, lenA), charsB.Span.Slice(0, lenB), options);
        }

    }
}
