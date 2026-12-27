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
        /// Determines whether two Utf8StringSequence instances are equal by comparing their byte sequences.<br/>
        /// Utf8StringSequence インスタンスの 2 つがバイトシーケンスを比較して等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSequence to compare.<br/>
        /// 比較する左側の Utf8StringSequence。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        internal static bool SequenceEqual(in this Utf8StringSequence left, in Utf8StringSequence right)
        {
            if (left.Length != right.Length)
            {
                return false;
            }

            var left_reader = new SequenceReader<byte>(left);
            var right_reader = new SequenceReader<byte>(right);

            while (!left_reader.End && !right_reader.End)
            {
                var left_span = left_reader.UnreadSpan;
                var right_span = right_reader.UnreadSpan;
                if (left_span.Length < right_span.Length)
                {
                    var min = (int)Math.Min(left_reader.Length, right_span.Length);
                    var cmp = left_reader.IsNext(right_span.Slice(0, min), advancePast: true);
                    if (!cmp) return cmp;
                    right_reader.Advance(min);
                }
                else
                {
                    var min = (int)Math.Min(left_span.Length, right_reader.Length);
                    var cmp = right_reader.IsNext(left_span.Slice(0, min), advancePast: true);
                    if (!cmp) return cmp;
                    left_reader.Advance(min);

                }
            }
            return left_reader.End && right_reader.End;
        }

        /// <summary>
        /// Determines whether a Utf8StringSequence and a Utf8StringSpan are equal by comparing their byte sequences.<br/>
        /// Utf8StringSequence と Utf8StringSpan がバイトシーケンスを比較して等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSequence to compare.<br/>
        /// 比較する左側の Utf8StringSequence。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        internal static bool SequenceEqual(in this Utf8StringSequence left, in Utf8StringSpan right)
        {
            if (left.Length != right.Length)
            {
                return false;
            }
            var reader = new SequenceReader<byte>(left);
            return reader.IsNext(right);
        }

        /// <summary>
        /// Determines whether two Utf8StringSpan instances are equal by comparing their byte sequences.<br/>
        /// Utf8StringSpan インスタンスの 2 つがバイトシーケンスを比較して等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSpan to compare.<br/>
        /// 比較する左側の Utf8StringSpan。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this Utf8StringSpan left, in Utf8StringSpan right)
        {
            return ((ReadOnlySpan<byte>)right).SequenceEqual(left);
        }

        /// <summary>
        /// Determines whether a Utf8StringSpan and a Utf8StringSequence are equal by comparing their byte sequences.<br/>
        /// Utf8StringSpan と Utf8StringSequence がバイトシーケンスを比較して等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSpan to compare.<br/>
        /// 比較する左側の Utf8StringSpan。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this Utf8StringSpan left, in Utf8StringSequence right)
        {
            return right.SequenceEqual(left);
        }

        /// <summary>
        /// Determines whether a ReadOnlySequence&lt;byte&gt; and a Utf8StringSpan are equal by comparing their byte sequences.<br/>
        /// ReadOnlySequence&lt;byte&gt; と Utf8StringSpan がバイトシーケンスを比較して等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left ReadOnlySequence&lt;byte&gt; to compare.<br/>
        /// 比較する左側の ReadOnlySequence&lt;byte&gt;。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this ReadOnlySequence<byte> left, in Utf8StringSpan right)
        {
            return ((Utf8StringSequence)left).SequenceEqual(right);
        }

        /// <summary>
        /// Determines whether a ReadOnlySequence&lt;byte&gt; and a Utf8StringSequence are equal by comparing their byte sequences.<br/>
        /// ReadOnlySequence&lt;byte&gt; と Utf8StringSequence がバイトシーケンスを比較して等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left ReadOnlySequence&lt;byte&gt; to compare.<br/>
        /// 比較する左側の ReadOnlySequence&lt;byte&gt;。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this ReadOnlySequence<byte> left, in Utf8StringSequence right)
        {
            return ((Utf8StringSequence)left).SequenceEqual(right);
        }

        /// <summary>
        /// Determines whether a ReadOnlySpan&lt;byte&gt; and a Utf8StringSequence are equal by comparing their byte sequences.<br/>
        /// ReadOnlySpan&lt;byte&gt; と Utf8StringSequence がバイトシーケンスを比較して等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left ReadOnlySpan&lt;byte&gt; to compare.<br/>
        /// 比較する左側の ReadOnlySpan&lt;byte&gt;。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this ReadOnlySpan<byte> left, in Utf8StringSequence right)
        {
            return right.SequenceEqual(left);
        }

        /// <summary>
        /// Determines whether two Utf8StringSpan instances are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSpan インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSpan to compare.<br/>
        /// 比較する左側の Utf8StringSpan。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [SkipLocalsInit]
        internal static bool SequenceEqual(in this Utf8StringSpan left, in Utf8StringSpan right, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return left.SequenceEqual(right);
            }
            else
            {
                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(left.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(right.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
                return charsA.Span.Slice(0, lenA).Equals(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether a Utf8StringSequence and a Utf8StringSpan are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して Utf8StringSequence と Utf8StringSpan が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSequence to compare.<br/>
        /// 比較する左側の Utf8StringSequence。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">right length exceeds int.MaxValue. / right の長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [SkipLocalsInit]
        internal static bool SequenceEqual(in this Utf8StringSequence left, in Utf8StringSpan right, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(left.Length, int.MaxValue, nameof(left));

            if (comparisonType == StringComparison.Ordinal)
            {
                return left.SequenceEqual(right);
            }
            else
            {
                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)left.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(right.Length);
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
                return charsA.Span.Slice(0, lenA).Equals(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether two Utf8StringSequence instances are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSequence インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSequence to compare.<br/>
        /// 比較する左側の Utf8StringSequence。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">left or right length exceeds int.MaxValue. / left または right の長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [SkipLocalsInit]
        internal static bool SequenceEqual(in this Utf8StringSequence left, in Utf8StringSequence right, StringComparison comparisonType)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(left.Length, int.MaxValue, nameof(left));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(right.Length, int.MaxValue, nameof(right));

            if (comparisonType == StringComparison.Ordinal)
            {
                return left.SequenceEqual(right);
            }
            else
            {
                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)left.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(checked((int)right.Length));
                using var charsA = new CharsAllocator(maxCharCountA, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                using var charsB = new CharsAllocator(maxCharCountB, stackalloc char[CharsAllocator.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(left, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(right, charsB.Span);
                return charsA.Span.Slice(0, lenA).Equals(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether a Utf8StringSpan and a Utf8StringSequence are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して Utf8StringSpan と Utf8StringSequence が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSpan to compare.<br/>
        /// 比較する左側の Utf8StringSpan。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this Utf8StringSpan left, in Utf8StringSequence right, StringComparison comparisonType)
        {
            return right.SequenceEqual(left, comparisonType);
        }

        /// <summary>
        /// Determines whether two ReadOnlySpan&lt;byte&gt; instances are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの ReadOnlySpan&lt;byte&gt; インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left ReadOnlySpan&lt;byte&gt; to compare.<br/>
        /// 比較する左側の ReadOnlySpan&lt;byte&gt;。</param>
        /// <param name="right">The right ReadOnlySpan&lt;byte&gt; to compare.<br/>
        /// 比較する右側の ReadOnlySpan&lt;byte&gt;。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this ReadOnlySpan<byte> left, in ReadOnlySpan<byte> right, StringComparison comparisonType)
        {
            return ((Utf8StringSpan)left).SequenceEqual(right, comparisonType);
        }

        /// <summary>
        /// Determines whether a ReadOnlySequence&lt;byte&gt; and a Utf8StringSpan are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して ReadOnlySequence&lt;byte&gt; と Utf8StringSpan が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left ReadOnlySequence&lt;byte&gt; to compare.<br/>
        /// 比較する左側の ReadOnlySequence&lt;byte&gt;。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this ReadOnlySequence<byte> left, in Utf8StringSpan right, StringComparison comparisonType)
        {
            return ((Utf8StringSequence)left).SequenceEqual(right, comparisonType);
        }

        /// <summary>
        /// Determines whether a ReadOnlySequence&lt;byte&gt; and a Utf8StringSequence are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して ReadOnlySequence&lt;byte&gt; と Utf8StringSequence が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left ReadOnlySequence&lt;byte&gt; to compare.<br/>
        /// 比較する左側の ReadOnlySequence&lt;byte&gt;。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this ReadOnlySequence<byte> left, in Utf8StringSequence right, StringComparison comparisonType)
        {
            return ((Utf8StringSequence)left).SequenceEqual(right, comparisonType);
        }

        /// <summary>
        /// Determines whether a ReadOnlySpan&lt;byte&gt; and a Utf8StringSequence are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して ReadOnlySpan&lt;byte&gt; と Utf8StringSequence が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left ReadOnlySpan&lt;byte&gt; to compare.<br/>
        /// 比較する左側の ReadOnlySpan&lt;byte&gt;。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use for the comparison.<br/>
        /// 比較に使用するルールを指定する列挙型の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">right length exceeds int.MaxValue. / right の長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool SequenceEqual(in this ReadOnlySpan<byte> left, in Utf8StringSequence right, StringComparison comparisonType)
        {
            return right.SequenceEqual(left, comparisonType);
        }

        /// <summary>
        /// Determines whether two Utf8StringSpan instances are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSpan インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSpan to compare.<br/>
        /// 比較する左側の Utf8StringSpan。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [SkipLocalsInit]
        internal static bool SequenceEqual(in this Utf8StringSpan left, in Utf8StringSpan right, CompareInfo compareInfo, CompareOptions options)
        {
            return left.SequenceCompareTo(right, compareInfo, options) == 0;
        }

        /// <summary>
        /// Determines whether a Utf8StringSequence and a Utf8StringSpan are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して Utf8StringSequence と Utf8StringSpan が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSequence to compare.<br/>
        /// 比較する左側の Utf8StringSequence。</param>
        /// <param name="right">The right Utf8StringSpan to compare.<br/>
        /// 比較する右側の Utf8StringSpan。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">left length exceeds int.MaxValue. / left の長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [SkipLocalsInit]
        internal static bool SequenceEqual(in this Utf8StringSequence left, in Utf8StringSpan right, CompareInfo compareInfo, CompareOptions options)
        {
            return left.SequenceCompareTo(right, compareInfo, options) == 0;
        }

        /// <summary>
        /// Determines whether two Utf8StringSequence instances are equal using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して 2 つの Utf8StringSequence インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The left Utf8StringSequence to compare.<br/>
        /// 比較する左側の Utf8StringSequence。</param>
        /// <param name="right">The right Utf8StringSequence to compare.<br/>
        /// 比較する右側の Utf8StringSequence。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons.</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search.</param>
        /// <exception cref="ArgumentOutOfRangeException">left or right length exceeds int.MaxValue. / left または right の長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the sequences are equal; otherwise, <see langword="false"/>.<br/>
        /// シーケンスが等しい場合は <see langword="true"/>、そうでない場合は <see langword="false"/>。</returns>
        [SkipLocalsInit]
        internal static bool SequenceEqual(in this Utf8StringSequence left, in Utf8StringSequence right, CompareInfo compareInfo, CompareOptions options)
        {
            return left.SequenceCompareTo(right, compareInfo, options) == 0;
        }

    }
}
