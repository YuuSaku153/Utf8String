// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace YuuSaku.Text
{
    public readonly ref partial struct Utf8StringSpan
    {
        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence" /> using ordinal comparison.<br/>
        /// 順序比較を使用してこのインスタンスを <see cref="Utf8StringSequence" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringSequence other) => Utf8StringExpansions.SequenceCompareTo(this, other);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringMemory" /> using ordinal comparison.<br/>
        /// 順序比較を使用してこのインスタンスを <see cref="Utf8StringMemory" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringMemory other) => _source.SequenceCompareTo(other.Span);

        /// <summary>
        /// Compares this instance to another <see cref="Utf8StringSpan" /> using ordinal comparison.<br/>
        /// 順序比較を使用してこのインスタンスを別の <see cref="Utf8StringSpan" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareOrdinal(Utf8StringSpan other) => _source.SequenceCompareTo(other);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence" /> using the current culture.<br/>
        /// 現在のカルチャを使用してこのインスタンスを <see cref="Utf8StringSequence" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other) => Utf8StringExpansions.SequenceCompareTo(this, other, StringComparison.CurrentCulture);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringMemory" /> using the current culture.<br/>
        /// 現在のカルチャを使用してこのインスタンスを <see cref="Utf8StringMemory" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other) => Utf8StringExpansions.SequenceCompareTo(this, other.Span, StringComparison.CurrentCulture);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSpan" /> using the current culture.<br/>
        /// 現在のカルチャを使用してこのインスタンスを <see cref="Utf8StringSpan" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other) => Utf8StringExpansions.SequenceCompareTo(this, other, StringComparison.CurrentCulture);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスを <see cref="Utf8StringSequence" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <param name="comparisonType">One of the <see cref="StringComparison" /> values. <br/>
        /// <see cref="StringComparison" /> のいずれかの値。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(this, other, comparisonType);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringMemory" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスを <see cref="Utf8StringMemory" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <param name="comparisonType">One of the <see cref="StringComparison" /> values. <br/>
        /// <see cref="StringComparison" /> のいずれかの値。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(this, other.Span, comparisonType);

        /// <summary>
        /// Compares this instance to another <see cref="Utf8StringSpan" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスを別の <see cref="Utf8StringSpan" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="comparisonType">One of the <see cref="StringComparison" /> values. <br/>
        /// <see cref="StringComparison" /> のいずれかの値。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other, StringComparison comparisonType) => Utf8StringExpansions.SequenceCompareTo(this, other, comparisonType);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringSequence" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスを <see cref="Utf8StringSequence" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSequence other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(this, other, compareInfo, options);

        /// <summary>
        /// Compares this instance to a <see cref="Utf8StringMemory" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスを <see cref="Utf8StringMemory" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringMemory other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(this, other.Span, compareInfo, options);

        /// <summary>
        /// Compares this instance to another <see cref="Utf8StringSpan" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスを別の <see cref="Utf8StringSpan" /> と比較します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>A value indicating the relative order of the compared values. <br/>
        /// 比較された値の相対順序を示す値。</returns>
        public int CompareTo(Utf8StringSpan other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceCompareTo(this, other, compareInfo, options);

        /// <summary>
        /// Compares the current instance with another object. This method is not supported.<br/>
        /// 現在のインスタンスを他のオブジェクトと比較します。このメソッドはサポートされていません。
        /// </summary>
        /// <param name="other">The object to compare. <br/>
        /// 比較するオブジェクト。</param>
        /// <exception cref="NotSupportedException">Always thrown. <br/>
        /// 常にスローされます。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int CompareTo(object? other) => throw new NotSupportedException();

    }
}

