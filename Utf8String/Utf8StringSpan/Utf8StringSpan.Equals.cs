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
        /// Determines whether this instance is equal to a <see cref="Utf8StringSequence" />.<br/>
        /// このインスタンスが <see cref="Utf8StringSequence" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringSequence other) => other.SequenceEqual(_source);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringMemory" />.<br/>
        /// このインスタンスが <see cref="Utf8StringMemory" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringMemory other) => _source.SequenceEqual(other.Span);

        /// <summary>
        /// Determines whether this instance is equal to another <see cref="Utf8StringSpan" />.<br/>
        /// このインスタンスが別の <see cref="Utf8StringSpan" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringSpan other) => _source.SequenceEqual(other);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringSequence" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスが <see cref="Utf8StringSequence" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <param name="comparisonType">One of the <see cref="StringComparison" /> values. <br/>
        /// <see cref="StringComparison" /> のいずれかの値。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringSequence other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(other, _source, comparisonType);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringMemory" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスが <see cref="Utf8StringMemory" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <param name="comparisonType">One of the <see cref="StringComparison" /> values. <br/>
        /// <see cref="StringComparison" /> のいずれかの値。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringMemory other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(this, other.Span, comparisonType);

        /// <summary>
        /// Determines whether this instance is equal to another <see cref="Utf8StringSpan" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスが別の <see cref="Utf8StringSpan" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="comparisonType">One of the <see cref="StringComparison" /> values. <br/>
        /// <see cref="StringComparison" /> のいずれかの値。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringSpan other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(this, other, comparisonType);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringSequence" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスが <see cref="Utf8StringSequence" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringSequence other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(other, _source, compareInfo, options);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringMemory" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスが <see cref="Utf8StringMemory" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringMemory other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(this, other.Span, compareInfo, options);

        /// <summary>
        /// Determines whether this instance is equal to another <see cref="Utf8StringSpan" /> using the specified comparison type.<br/>
        /// 指定した比較タイプを使用してこのインスタンスが別の <see cref="Utf8StringSpan" /> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool Equals(Utf8StringSpan other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(this, other, compareInfo, options);

        /// <summary>
        /// Determines whether this instance is equal to another object. This method is not supported.<br/>
        /// このインスタンスが他のオブジェクトと等しいかどうかを判定します。このメソッドはサポートされていません。
        /// </summary>
        /// <param name="obj">The object to compare. <br/>
        /// 比較するオブジェクト。</param>
        /// <exception cref="NotSupportedException">Always thrown. <br/>
        /// 常にスローされます。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override bool Equals(object? obj) => throw new NotSupportedException();

        /// <summary>
        /// Determines whether two <see cref="Utf8StringSpan" /> instances are equal.<br/>
        /// 2 つの <see cref="Utf8StringSpan" /> インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The first <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する最初の <see cref="Utf8StringSpan" />。</param>
        /// <param name="right">The second <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する 2 番目の <see cref="Utf8StringSpan" />。</param>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public static bool operator ==(Utf8StringSpan left, Utf8StringSpan right) => left._source.SequenceEqual(right);

        /// <summary>
        /// Determines whether two <see cref="Utf8StringSpan" /> instances are not equal.<br/>
        /// 2 つの <see cref="Utf8StringSpan" /> インスタンスが等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The first <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する最初の <see cref="Utf8StringSpan" />。</param>
        /// <param name="right">The second <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する 2 番目の <see cref="Utf8StringSpan" />。</param>
        /// <returns><see langword="true" /> if the objects are not equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しくない場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public static bool operator !=(Utf8StringSpan left, Utf8StringSpan right) => !left._source.SequenceEqual(right);

        /// <summary>
        /// Determines whether a <see cref="Utf8StringSpan" /> and a <see cref="Utf8StringMemory" /> are equal.<br/>
        /// <see cref="Utf8StringSpan" /> と <see cref="Utf8StringMemory" /> が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="right">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public static bool operator ==(Utf8StringSpan left, Utf8StringMemory right) => left._source.SequenceEqual(right.Span);

        /// <summary>
        /// Determines whether a <see cref="Utf8StringSpan" /> and a <see cref="Utf8StringMemory" /> are not equal.<br/>
        /// <see cref="Utf8StringSpan" /> と <see cref="Utf8StringMemory" /> が等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="right">The <see cref="Utf8StringMemory" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringMemory" />。</param>
        /// <returns><see langword="true" /> if the objects are not equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しくない場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public static bool operator !=(Utf8StringSpan left, Utf8StringMemory right) => !left._source.SequenceEqual(right.Span);

        /// <summary>
        /// Determines whether a <see cref="Utf8StringSpan" /> and a <see cref="Utf8StringSequence" /> are equal.<br/>
        /// <see cref="Utf8StringSpan" /> と <see cref="Utf8StringSequence" /> が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="right">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <returns><see langword="true" /> if the objects are equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しい場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public static bool operator ==(Utf8StringSpan left, Utf8StringSequence right) => right.SequenceEqual(left);

        /// <summary>
        /// Determines whether a <see cref="Utf8StringSpan" /> and a <see cref="Utf8StringSequence" /> are not equal.<br/>
        /// <see cref="Utf8StringSpan" /> と <see cref="Utf8StringSequence" /> が等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The <see cref="Utf8StringSpan" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSpan" />。</param>
        /// <param name="right">The <see cref="Utf8StringSequence" /> to compare. <br/>
        /// 比較する <see cref="Utf8StringSequence" />。</param>
        /// <returns><see langword="true" /> if the objects are not equal; otherwise, <see langword="false" />. <br/>
        /// 対象が等しくない場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public static bool operator !=(Utf8StringSpan left, Utf8StringSequence right) => !right.SequenceEqual(left);

    }
}

