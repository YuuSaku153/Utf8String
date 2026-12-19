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
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Determines whether the specified IsNullOrWhiteSpace is null, empty, or consists only of white-space characters.<br/>
        /// 指定された IsNullOrWhiteSpace が null、空、または空白文字のみで構成されているかどうかを判定します。
        /// </summary>
        /// <param name="source">The IsNullOrWhiteSpace to examine. / 調べる対象の IsNullOrWhiteSpace。</param>
        /// <returns>
        /// true if value is null or contains only white-space characters; otherwise, false.<br/>
        /// value が null または空白文字のみを含む場合は true、それ以外は false。
        /// </returns>
        public static bool IsNullOrWhiteSpace(in this Utf8StringSequence source)
        {
            foreach (var c in source.EnumerateChars())
            {
                if (!char.IsWhiteSpace(c))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is null, empty, or consists only of white-space characters.<br/>
        /// 指定された Utf8StringSequence が null、空、または空白文字のみで構成されているかどうかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to examine. / 調べる対象の Utf8StringSequence。</param>
        /// <returns>
        /// true if value is null or contains only white-space characters; otherwise, false.<br/>
        /// value が null または空白文字のみを含む場合は true、それ以外は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrWhiteSpace(in this Utf8StringSequence? source)
        {
            if (source.HasValue)
            {
                return source.Value.IsNullOrWhiteSpace();
            }
            else
            {
                return true;
            }
        }

    }
}
