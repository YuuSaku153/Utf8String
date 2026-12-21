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
    public readonly partial struct Utf8StringSequence
    {
        /// <summary>
        /// Compares this sequence to another <see cref="Utf8StringSequence"/> using ordinal comparison.<br/>
        /// 順序比較を使用してこのシーケンスを別の <see cref="Utf8StringSequence"/> と比較します。
        /// </summary>
        /// <param name="other">The sequence to compare to.<br/>
        /// 比較対象のシーケンス。</param>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringSequence other) => Utf8StringExpansions.SequenceCompareTo(this, other);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringMemory"/> using ordinal comparison.<br/>
        /// 順序比較を使用してこのシーケンスを <see cref="Utf8StringMemory"/> と比較します。
        /// </summary>
        /// <param name="other">The memory to compare to.<br/>
        /// 比較対象のメモリ。</param>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringMemory other) => Utf8StringExpansions.SequenceCompareTo(this, other.Span);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringSpan"/> using ordinal comparison.<br/>
        /// 順序比較を使用してこのシーケンスを <see cref="Utf8StringSpan"/> と比較します。
        /// </summary>
        /// <param name="other">The span to compare to.<br/>
        /// 比較対象のスパン。</param>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringSpan other) => Utf8StringExpansions.SequenceCompareTo(this, other);

        /// <summary>
        /// Compares this sequence to another <see cref="Utf8StringSequence"/> using the current culture.<br/>
        /// 現在のカルチャを使用してこのシーケンスを別の <see cref="Utf8StringSequence"/> と比較します。
        /// </summary>
        /// <param name="other">The sequence to compare to.<br/>
        /// 比較対象のシーケンス。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other) => Utf8StringExpansions.SequenceCompareTo(this, other, StringComparison.CurrentCulture);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringMemory"/> using the current culture.<br/>
        /// 現在のカルチャを使用してこのシーケンスを <see cref="Utf8StringMemory"/> と比較します。
        /// </summary>
        /// <param name="other">The memory to compare to.<br/>比較対象のメモリ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other) => Utf8StringExpansions.SequenceCompareTo(this, other.Span, StringComparison.CurrentCulture);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringSpan"/> using the current culture.<br/>
        /// 現在のカルチャを使用してこのシーケンスを <see cref="Utf8StringSpan"/> と比較します。
        /// </summary>
        /// <param name="other">The span to compare to.<br/>比較対象のスパン。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other) => Utf8StringExpansions.SequenceCompareTo(this, other, StringComparison.CurrentCulture);

        /// <summary>
        /// Compares this sequence to another <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスを別の <see cref="Utf8StringSequence"/> と比較します。
        /// </summary>
        /// <param name="other">The sequence to compare to.<br/>比較対象のシーケンス。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(this, other, comparisonType);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスを <see cref="Utf8StringMemory"/> と比較します。
        /// </summary>
        /// <param name="other">The memory to compare to.<br/>比較対象のメモリ。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(this, other.Span, comparisonType);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスを <see cref="Utf8StringSpan"/> と比較します。
        /// </summary>
        /// <param name="other">The span to compare to.<br/>比較対象のスパン。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(this, other, comparisonType);

        /// <summary>
        /// Compares this sequence to another <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスを別の <see cref="Utf8StringSequence"/> と比較します。
        /// </summary>
        /// <param name="other">The sequence to compare to.<br/>比較対象のシーケンス。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(this, other, compareInfo, options);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスを <see cref="Utf8StringMemory"/> と比較します。
        /// </summary>
        /// <param name="other">The memory to compare to.<br/>比較対象のメモリ。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>
        /// シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(this, other.Span, compareInfo, options);

        /// <summary>
        /// Compares this sequence to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスを <see cref="Utf8StringSpan"/> と比較します。
        /// </summary>
        /// <param name="other">The span to compare to.<br/>比較対象のスパン。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the sequences.<br/>シーケンスの相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(this, other, compareInfo, options);

        /// <summary>
        /// Compares the current instance with another object and returns an indication of their relative values.<br/>
        /// 現在のインスタンスを別のオブジェクトと比較し、それらの相対値を示す値を返します。
        /// </summary>
        /// <param name="other">An object to compare, or null.<br/>
        /// 比較対象のオブジェクト、または null。</param>
        /// <returns>A value that indicates the relative order of the objects.<br/>
        /// オブジェクトの相対順序を示す値。</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="other"/> is not a <see cref="Utf8StringSequence"/>.<br/><paramref name="other"/> が <see cref="Utf8StringSequence"/> ではない場合にスローされます。</exception>
        public int CompareTo(object? other)
        {
            if (other is null) return 1;
            if (other is Utf8StringSequence obj)
            {
                return CompareTo(obj);
            }
            throw new ArgumentException($"Object must be of type {nameof(Utf8StringSequence)}.", nameof(other));
        }

    }
}
