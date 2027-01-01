// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringMemoryExpansions
    {
        /// <summary>
        /// Determines whether the beginning of this UTF-8 string matches any of the specified values
        /// using an ordinal comparison.<br/>
        /// この UTF-8 文字列の先頭が、序数比較を使用して指定された値のいずれかに一致するかを判定します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <returns>true if any value matches; otherwise, false.<br/>
        /// いずれかの値が一致した場合は true、しなかった場合は false を返します。</returns>
        public static bool StartsWithAny(in this Utf8StringMemory source, in ReadOnlySpan<byte> values)
        {
            return Utf8String.StartsWithAny(source.Span, in values) >= 0;
        }

        /// <summary>
        /// Determines whether the beginning of this UTF-8 string matches any of the specified values
        /// using an ordinal comparison.<br/>
        /// この UTF-8 文字列の先頭が、序数比較を使用して指定された値のいずれかに一致するかを判定します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <returns>true if any value matches; otherwise, false.<br/>
        /// いずれかの値が一致した場合は true、しなかった場合は false を返します。</returns>
        public static bool StartsWithAny(in this Utf8StringMemory source, in ReadOnlySpan<char> values)
        {
            return Utf8String.StartsWithAny(source.Span, in values, out _) >= 0;
        }

        /// <summary>
        /// Determines whether the beginning of this UTF-8 string matches any of the specified values
        /// using an ordinal comparison.<br/>
        /// この UTF-8 文字列の先頭が、序数比較を使用して指定された値のいずれかに一致するかを判定します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <returns>true if any value matches; otherwise, false.<br/>
        /// いずれかの値が一致した場合は true、しなかった場合は false を返します。</returns>
        public static bool StartsWithAny(in this Utf8StringMemory source, in ReadOnlySpan<Rune> values)
        {
            return Utf8String.StartsWithAny(source.Span, in values, out _) >= 0;
        }

        /// <summary>
        /// Determines whether the beginning of this UTF-8 string matches any of the specified values
        /// using an ordinal comparison.<br/>
        /// この UTF-8 文字列の先頭が、序数比較を使用して指定された値のいずれかに一致するかを判定します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <returns>true if any value matches; otherwise, false.<br/>
        /// いずれかの値が一致した場合は true、しなかった場合は false を返します。</returns>
        public static bool StartsWithAny(in this Utf8StringMemory source, in ReadOnlySpan<Utf8StringMemory> values)
        {
            return Utf8String.StartsWithAny(source.Span, values, out _) >= 0;
        }

        /// <summary>
        /// Determines whether the beginning of this UTF-8 string matches any of the specified values
        /// using an ordinal comparison.<br/>
        /// この UTF-8 文字列の先頭が、序数比較を使用して指定された値のいずれかに一致するかを判定します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <returns>true if any value matches; otherwise, false.<br/>
        /// いずれかの値が一致した場合は true、しなかった場合は false を返します。</returns>
        public static bool StartsWithAny(in this Utf8StringMemory source, Utf8SearchValues values)
        {
            return Utf8String.StartsWithAny(source.Span, values, out _) >= 0;
        }

        /// <summary>
        /// Determines whether the beginning of this UTF-8 string matches any of the specified values
        /// using an ordinal comparison.<br/>
        /// この UTF-8 文字列の先頭が、序数比較を使用して指定された値のいずれかに一致するかを判定します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <returns>true if any value matches; otherwise, false.<br/>
        /// いずれかの値が一致した場合は true、しなかった場合は false を返します。</returns>
        public static bool StartsWithAny(in this Utf8StringMemory source, in Utf8StringMultiSpan values)
        {
            return Utf8String.StartsWithAny(source.Span, in values, out _) >= 0;
        }

        /// <summary>
        /// Determines whether the beginning of this UTF-8 string matches any of the specified values
        /// using the specified comparison rules.<br/>
        /// この UTF-8 文字列の先頭が、指定した比較規則を使用して指定された値のいずれかに一致するかを判定します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <param name="comparisonType">The comparison rules to use. / 使用する比較ルール。</param>
        /// <returns>true if any value matches; otherwise, false.<br/>
        /// いずれかの値が一致した場合は true、しなかった場合は false を返します。</returns>
        public static bool StartsWithAny(in this Utf8StringMemory source, in ReadOnlySpan<Utf8StringMemory> values, StringComparison comparisonType)
        {
            return source.StartsWithAnyIndex(values, comparisonType) >= 0;
        }
    }
}