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
        /// Determines whether this sequence is equal to another <see cref="Utf8StringSequence"/>.<br/>
        /// このシーケンスが別の <see cref="Utf8StringSequence"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The sequence to compare.<br/>比較対象のシーケンス。</param>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringSequence other) => Utf8StringExpansions.SequenceEqual(this, other);

        /// <summary>
        /// Determines whether this sequence is equal to a <see cref="Utf8StringMemory"/>.<br/>
        /// このシーケンスが <see cref="Utf8StringMemory"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The memory to compare.<br/>比較対象のメモリ。</param>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringMemory other) => Utf8StringExpansions.SequenceEqual(this, other.Span);

        /// <summary>
        /// Determines whether this sequence is equal to a <see cref="Utf8StringSpan"/>.<br/>
        /// このシーケンスが <see cref="Utf8StringSpan"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The span to compare.<br/>比較対象のスパン。</param>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringSpan other) => Utf8StringExpansions.SequenceEqual(this, other);

        /// <summary>
        /// Determines whether this sequence is equal to another <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスが別の <see cref="Utf8StringSequence"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The sequence to compare.<br/>比較対象のシーケンス。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringSequence other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(this, other, comparisonType);

        /// <summary>
        /// Determines whether this sequence is equal to a <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスが <see cref="Utf8StringMemory"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The memory to compare.<br/>比較対象のメモリ。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringMemory other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(this, other.Span, comparisonType);

        /// <summary>
        /// Determines whether this sequence is equal to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスが <see cref="Utf8StringSpan"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The span to compare.<br/>比較対象のスパン。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.<br/>
        /// 比較の規則を指定する列挙体の値の 1 つ。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringSpan other, StringComparison comparisonType) => Utf8StringExpansions.SequenceEqual(this, other, comparisonType);

        /// <summary>
        /// Determines whether this sequence is equal to another <see cref="Utf8StringSequence"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスが別の <see cref="Utf8StringSequence"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The sequence to compare.<br/>比較対象のシーケンス。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringSequence other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(this, other, compareInfo, options);

        /// <summary>
        /// Determines whether this sequence is equal to a <see cref="Utf8StringMemory"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスが <see cref="Utf8StringMemory"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The memory to compare.<br/>比較対象のメモリ。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringMemory other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(this, other.Span, compareInfo, options);

        /// <summary>
        /// Determines whether this sequence is equal to a <see cref="Utf8StringSpan"/> using the specified comparison type.<br/>
        /// 指定された比較タイプを使用してこのシーケンスが <see cref="Utf8StringSpan"/> と等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The span to compare.<br/>比較対象のスパン。</param>
        /// <param name="compareInfo">Culture-sensitive string comparisons. / カルチャーに依存する文字列比較。</param>
        /// <param name="options">The System.Globalization.CompareOptions to use during the search. / 検索中に使用する System.Globalization.CompareOptions。</param>
        /// <exception cref="ArgumentOutOfRangeException">length exceeds int.MaxValue. / 長さが int.MaxValue を超えています。</exception>
        /// <returns>true if the sequences are equal; otherwise, false.<br/>
        /// シーケンスが等しい場合は true。それ以外は false。</returns>
        public bool Equals(Utf8StringSpan other, CompareInfo compareInfo, CompareOptions options) => Utf8StringExpansions.SequenceEqual(this, other, compareInfo, options);

        /// <summary>
        /// Determines whether the current object is equal to another object.<br/>
        /// 現在のオブジェクトが別のオブジェクトと等しいかどうかを決定します。
        /// </summary>
        /// <param name="other">The object to compare.<br/>比較対象のオブジェクト。</param>
        /// <returns>true if the objects are equal; otherwise, false.<br/>
        /// オブジェクトが等しい場合は true。それ以外は false。</returns>
        public override bool Equals([NotNullWhen(true)] object? other) => other is Utf8StringSequence obj && Equals(obj);

        /// <summary>
        /// Determines whether two <see cref="Utf8StringSequence"/> instances are equal using a <see cref="Utf8StringSpan"/>.<br/>
        /// <see cref="Utf8StringSpan"/> を使用して 2 つの <see cref="Utf8StringSequence"/> インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator ==(Utf8StringSequence left, Utf8StringSpan right) => left.SequenceEqual(right);
        /// <summary>
        /// Determines whether two <see cref="Utf8StringSequence"/> instances are not equal using a <see cref="Utf8StringSpan"/>.<br/>
        /// <see cref="Utf8StringSpan"/> を使用して 2 つの <see cref="Utf8StringSequence"/> インスタンスが等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are not equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しくない場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator !=(Utf8StringSequence left, Utf8StringSpan right) => !left.SequenceEqual(right);

        /// <summary>
        /// Determines whether two <see cref="Utf8StringSequence"/> instances are equal using a <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> を使用して 2 つの <see cref="Utf8StringSequence"/> インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator ==(Utf8StringSequence left, Utf8StringMemory right) => left.SequenceEqual(right.Span);
        /// <summary>
        /// Determines whether two <see cref="Utf8StringSequence"/> instances are not equal using a <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> を使用して 2 つの <see cref="Utf8StringSequence"/> インスタンスが等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are not equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しくない場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator !=(Utf8StringSequence left, Utf8StringMemory right) => !left.SequenceEqual(right.Span);

        /// <summary>
        /// Determines whether two <see cref="Utf8StringSequence"/> instances are equal.<br/>
        /// 2 つの <see cref="Utf8StringSequence"/> インスタンスが等しいかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しい場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator ==(Utf8StringSequence left, Utf8StringSequence right) => left.SequenceEqual(right);
        /// <summary>
        /// Determines whether two <see cref="Utf8StringSequence"/> instances are not equal.<br/>
        /// 2 つの <see cref="Utf8StringSequence"/> インスタンスが等しくないかどうかを判定します。
        /// </summary>
        /// <param name="left">The first instance to compare.<br/>
        /// 比較する最初のインスタンス。</param>
        /// <param name="right">The second instance to compare.<br/>
        /// 比較する 2 番目のインスタンス。</param>
        /// <returns><see langword="true"/> if the instances are not equal; otherwise, <see langword="false"/>.<br/>
        /// インスタンスが等しくない場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public static bool operator !=(Utf8StringSequence left, Utf8StringSequence right) => !left.SequenceEqual(right);

    }
}
