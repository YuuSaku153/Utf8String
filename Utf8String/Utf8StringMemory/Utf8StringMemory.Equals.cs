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
        /// Determines whether this instance is equal to a <see cref="Utf8StringSequence"/>.<br/>
        /// このインスタンスが <see cref="Utf8StringSequence"/> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringSequence other) => other.SequenceEqual(_source.Span);

        /// <summary>
        /// Determines whether this instance is equal to another <see cref="Utf8StringMemory"/>.<br/>
        /// このインスタンスが別の <see cref="Utf8StringMemory"/> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringMemory other) => _source.Span.SequenceEqual(other.Span);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringSpan"/>.<br/>
        /// このインスタンスが <see cref="Utf8StringSpan"/> と等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSpan"/>。</param>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringSpan other) => _source.Span.SequenceEqual(other);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// このインスタンスが <see cref="Utf8StringSequence"/> と指定した比較タイプで等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringSequence other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(other, Span, comparisonType);

        /// <summary>
        /// Determines whether this instance is equal to another <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// このインスタンスが別の <see cref="Utf8StringMemory"/> と指定した比較タイプで等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringMemory other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(Span, other.Span, comparisonType);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// このインスタンスが <see cref="Utf8StringSpan"/> と指定した比較タイプで等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSpan"/>。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringSpan other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(Span, other, comparisonType);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// このインスタンスが <see cref="Utf8StringSequence"/> と指定した比較タイプで等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringSequence other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(other, Span, compareInfo, options);

        /// <summary>
        /// Determines whether this instance is equal to another <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// このインスタンスが別の <see cref="Utf8StringMemory"/> と指定した比較タイプで等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringMemory other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(Span, other.Span, compareInfo, options);

        /// <summary>
        /// Determines whether this instance is equal to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// このインスタンスが <see cref="Utf8StringSpan"/> と指定した比較タイプで等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The <see cref="Utf8StringSpan"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSpan"/>。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool Equals(Utf8StringSpan other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(Span, other, compareInfo, options);

        /// <summary>
        /// Determines whether this instance is equal to another object.<br/>
        /// このインスタンスが別のオブジェクトと等しいかどうかを判定します。
        /// </summary>
        /// <param name="other">The object to compare.<br/>
        /// 比較するオブジェクト。</param>
        /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.<br/>
        /// 2 つのオブジェクトが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public override bool Equals([NotNullWhen(true)] object? other) => other is Utf8StringMemory obj && Equals(obj);

        /// <summary>
        /// Determines whether two <see cref="Utf8StringMemory"/> instances are equal using a <see cref="Utf8StringSpan"/>.<br/>
        /// <see cref="Utf8StringSpan"/> を使用して 2 つの <see cref="Utf8StringMemory"/> インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator ==(Utf8StringMemory left, Utf8StringSpan right) => left._source.Span.SequenceEqual(right);
        /// <summary>
        /// Determines whether two <see cref="Utf8StringMemory"/> instances are not equal using a <see cref="Utf8StringSpan"/>.<br/>
        /// <see cref="Utf8StringSpan"/> を使用して 2 つの <see cref="Utf8StringMemory"/> インスタンスが等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are not equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しくない場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator !=(Utf8StringMemory left, Utf8StringSpan right) => !left._source.Span.SequenceEqual(right);

        /// <summary>
        /// Determines whether two <see cref="Utf8StringMemory"/> instances are equal.<br/>
        /// 2 つの <see cref="Utf8StringMemory"/> インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator ==(Utf8StringMemory left, Utf8StringMemory right) => left._source.Span.SequenceEqual(right.Span);
        /// <summary>
        /// Determines whether two <see cref="Utf8StringMemory"/> instances are not equal.<br/>
        /// 2 つの <see cref="Utf8StringMemory"/> インスタンスが等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are not equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しくない場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator !=(Utf8StringMemory left, Utf8StringMemory right) => !left._source.Span.SequenceEqual(right.Span);

        /// <summary>
        /// Determines whether a <see cref="Utf8StringMemory"/> and a <see cref="Utf8StringSequence"/> are equal.<br/>
        /// <see cref="Utf8StringMemory"/> と <see cref="Utf8StringSequence"/> が等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="right">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <returns><see langword="true"/> if the instances are equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator ==(Utf8StringMemory left, Utf8StringSequence right) => right.SequenceEqual(left.Span);
        /// <summary>
        /// Determines whether a <see cref="Utf8StringMemory"/> and a <see cref="Utf8StringSequence"/> are not equal.<br/>
        /// <see cref="Utf8StringMemory"/> と <see cref="Utf8StringSequence"/> が等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="right">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較する <see cref="Utf8StringSequence"/>。</param>
        /// <returns><see langword="true"/> if the instances are not equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しくない場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator !=(Utf8StringMemory left, Utf8StringSequence right) => !right.SequenceEqual(left.Span);

    }
}
