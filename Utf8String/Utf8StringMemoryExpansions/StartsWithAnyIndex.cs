// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringMemoryExpansions
    {
        /// <summary>
        /// Determines whether the start of this UTF-8 string matches any of the specified values.<br/>
        /// Returns the index of the first matching value, or -1 if no match is found.
        /// この UTF-8 文字列の先頭が指定された値のいずれかに一致するかを判定します。
        /// 最初の一致する値のインデックスを返します。一致しない場合は -1 を返します。
        /// </summary>
        /// <param name="source">The UTF-8 string to check. / 確認する UTF-8 文字列。</param>
        /// <param name="values">The values to compare against. / 比較する値の配列。</param>
        /// <param name="comparisonType">The comparison rules to use. / 使用する比較ルール。</param>
        /// <returns>The index of the first matching value, or -1 if no match is found. <br/>
        /// 最初の一致する値のインデックス。一致しない場合は -1。</returns>
        public static int StartsWithAnyIndex(in this Utf8StringMemory source, in ReadOnlySpan<Utf8StringMemory> values, StringComparison comparisonType)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (source.Span.StartsWith(values[i].Span, comparisonType))
                {
                    return i;
                }
            }
            return -1;
        }

    }
}
