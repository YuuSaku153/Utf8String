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
        /// Determines whether the specified Utf8StringMemory is null, empty, or consists only of white-space characters.<br/>
        /// 指定された Utf8StringMemory が null、空、または空白文字のみで構成されているかどうかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to examine. / 調べる対象の Utf8StringMemory。</param>
        /// <returns>
        /// true if value is null or contains only white-space characters; otherwise, false.<br/>
        /// value が null または空白文字のみを含む場合は true、それ以外は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrWhiteSpace(in this Utf8StringMemory source)
        {
            return source.Span.IsNullOrWhiteSpace();
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is null, empty, or consists only of white-space characters.<br/>
        /// 指定された Utf8StringMemory が null、空、または空白文字のみで構成されているかどうかを判定します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to examine. / 調べる対象の Utf8StringMemory。</param>
        /// <returns>
        /// true if value is null or contains only white-space characters; otherwise, false.<br/>
        /// value が null または空白文字のみを含む場合は true、それ以外は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrWhiteSpace(in this Utf8StringMemory? source)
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
