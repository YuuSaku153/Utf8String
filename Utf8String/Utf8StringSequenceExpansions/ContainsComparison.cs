// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Determines whether the specified Utf8StringMemory exists in the Utf8StringSequence using the
        /// specified comparison rules.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringMemory が、指定した比較規則を使用して存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies how the strings will be compared. / 文字列の比較方法を指定する列挙値の 1 つ。</param>
        /// <returns>true if the value is found; otherwise, false.<br/>
        /// 値が見つかった場合は true、見つからなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringMemory value, StringComparison comparisonType)
        {
            return source.IndexOf(value, comparisonType) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence exists in the Utf8StringSequence using the
        /// specified comparison rules.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringSequence が、指定した比較規則を使用して存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to locate. / 検索する Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies how the strings will be compared. / 文字列の比較方法を指定する列挙値の 1 つ。</param>
        /// <returns>true if the value is found; otherwise, false.<br/>
        /// 値が見つかった場合は true、見つからなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringSequence value, StringComparison comparisonType)
        {
            return source.IndexOf(value, comparisonType) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence exists in the Utf8StringSequence using the
        /// specified comparison rules.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringSpan が、指定した比較規則を使用して存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies how the strings will be compared. / 文字列の比較方法を指定する列挙値の 1 つ。</param>
        /// <returns>true if the value is found; otherwise, false.<br/>
        /// 値が見つかった場合は true、見つからなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringSpan value, StringComparison comparisonType)
        {
            return source.IndexOf(value, comparisonType) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory exists in the Utf8StringSequence using culture-specific comparison rules.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringMemory が、カルチャ依存の比較規則を使用して存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <param name="compareInfo">The culture-specific comparison information. / カルチャ依存の比較情報。</param>
        /// <param name="options">One of the enumeration values that specifies the comparison options. / 比較オプションを指定する列挙値の 1 つ。</param>
        /// <returns>true if the value is found; otherwise, false.<br/>
        /// 値が見つかった場合は true、見つからなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringMemory value, CompareInfo compareInfo, CompareOptions options)
        {
            return source.IndexOf(value, out _, compareInfo, options) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence exists in the Utf8StringSequence using culture-specific comparison rules.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringSequence が、カルチャ依存の比較規則を使用して存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to locate. / 検索する Utf8StringSequence。</param>
        /// <param name="compareInfo">The culture-specific comparison information. / カルチャ依存の比較情報。</param>
        /// <param name="options">One of the enumeration values that specifies the comparison options. / 比較オプションを指定する列挙値の 1 つ。</param>
        /// <returns>true if the value is found; otherwise, false.<br/>
        /// 値が見つかった場合は true、見つからなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringSequence value, CompareInfo compareInfo, CompareOptions options)
        {
            return source.IndexOf(value, out _, compareInfo, options) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence exists in the Utf8StringSequence using culture-specific comparison rules.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringSpan が、カルチャ依存の比較規則を使用して存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="compareInfo">The culture-specific comparison information. / カルチャ依存の比較情報。</param>
        /// <param name="options">One of the enumeration values that specifies the comparison options. / 比較オプションを指定する列挙値の 1 つ。</param>
        /// <returns>true if the value is found; otherwise, false.<br/>
        /// 値が見つかった場合は true、見つからなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringSpan value, CompareInfo compareInfo, CompareOptions options)
        {
            return source.IndexOf(value, out _, compareInfo, options) >= 0;
        }
    }
}
