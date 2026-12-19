// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace YuuSaku.Text
{
    public readonly partial struct Utf8StringMemory
    {
        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence"/> using ordinal comparison.<br/>
        /// このインスタンスを <see cref="Utf8StringSequence"/> と順序比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringSequence other) => Span.SequenceCompareTo(other);
        /// <summary>
        /// Compares this instance to another <see cref="Utf8StringMemory"/> using ordinal comparison.<br/>
        /// このインスタンスを別の <see cref="Utf8StringMemory"/> と順序比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringMemory other) => _source.Span.SequenceCompareTo(other.Span);
        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSpan"/> using ordinal comparison.<br/>
        /// このインスタンスを <see cref="Utf8StringSpan"/> と順序比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSpan"/>。</param>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringSpan other) => _source.Span.SequenceCompareTo(other);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence"/> using culture-specific comparison.<br/>
        /// このインスタンスを <see cref="Utf8StringSequence"/> とカルチャ固有比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other) => Span.SequenceCompareTo(other, StringComparison.CurrentCulture);
        /// <summary>
        /// Compares this instance to another <see cref="Utf8StringMemory"/> using culture-specific comparison.<br/>
        /// このインスタンスを別の <see cref="Utf8StringMemory"/> とカルチャ固有比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other) => this.Span.SequenceCompareTo(other.Span, StringComparison.CurrentCulture);
        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSpan"/> using culture-specific comparison.<br/>
        /// このインスタンスを <see cref="Utf8StringSpan"/> とカルチャ固有比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSpan"/>。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other) => this.Span.SequenceCompareTo(other, StringComparison.CurrentCulture);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// このインスタンスを <see cref="Utf8StringSequence"/> と指定した比較タイプで比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(Span, other, comparisonType);
        /// <summary>
        /// Compares this instance to another <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// このインスタンスを別の <see cref="Utf8StringMemory"/> と指定した比較タイプで比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(Span, other.Span, comparisonType);
        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// このインスタンスを <see cref="Utf8StringSpan"/> と指定した比較タイプで比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSpan"/>。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(Span, other, comparisonType);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// このインスタンスを <see cref="Utf8StringSequence"/> と指定した比較タイプで比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(Span, other, compareInfo, options);
        /// <summary>
        /// Compares this instance to another <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// このインスタンスを別の <see cref="Utf8StringMemory"/> と指定した比較タイプで比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(Span, other.Span, compareInfo, options);
        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// このインスタンスを <see cref="Utf8StringSpan"/> と指定した比較タイプで比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSpan"/>。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values.<br/>
        /// 比較された値の相対的な順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(Span, other, compareInfo, options);

        /// <summary>
        /// Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or appears in the same position in the sort order as the other object.<br/>
        /// 現在のインスタンスを同じ型の別のオブジェクトと比較し、現在のインスタンスがソート順序で他のオブジェクトより前か、後か、同じ位置にあるかを示す整数を返します。
        /// </summary>
        /// <param name="other">An object to compare with this instance.<br/>
        /// このインスタンスと比較するオブジェクト。</param>
        /// <returns>A value that indicates the relative order of the objects being compared.<br/>
        /// 比較されているオブジェクトの相対順序を示す値。</returns>
        /// <exception cref="ArgumentException"><paramref name="other"/> is not a <see cref="Utf8StringMemory"/>.<br/>
        /// <paramref name="other"/> が <see cref="Utf8StringMemory"/> ではありません。</exception>
        public int CompareTo(object? other)
        {
            if (other is null) return 1;
            if (other is Utf8StringMemory obj)
            {
                return CompareTo(obj);
            }
            throw new ArgumentException($"Object must be of type {nameof(Utf8StringMemory)}.", nameof(other));
        }

    }
}
