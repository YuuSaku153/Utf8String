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
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Determines whether the specified Utf8StringSpan is null or empty.<br/>
        /// 指定された Utf8StringSpan が null または空かどうかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to evaluate. / 評価する Utf8StringSpan。</param>
        /// <returns>true if the value is null or empty; otherwise, false. <br/>
        /// 値が null または空の場合は true、それ以外の場合は false。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool IsNullOrEmpty(in this Utf8StringSpan source)
        {
            return source.IsEmpty;
        }

    }
}
