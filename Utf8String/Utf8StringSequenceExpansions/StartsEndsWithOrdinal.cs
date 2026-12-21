// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Runtime.CompilerServices;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Determines whether the beginning of this Utf8StringSequence matches the specified Utf8StringMemory using an ordinal comparison.<br/>
        /// この Utf8StringSequence の先頭が、指定された Utf8StringMemory と序数比較で一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to test. / 検証対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to compare to the beginning of this Utf8StringSequence. / この Utf8StringSequence の先頭と比較する Utf8StringMemory。</param>
        /// <returns>true if value matches the beginning of this Utf8StringSequence; otherwise, false.<br/>
        /// 一致した場合は true、一致しなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringSequence source, in Utf8StringMemory value)
        {
            return source.StartsWith(value, StringComparison.Ordinal);
        }

        /// <summary>
        /// Determines whether the end of this Utf8StringSequence matches the specified Utf8StringMemory using an ordinal comparison.<br/>
        /// この Utf8StringSequence の末尾が、指定された Utf8StringMemory と序数比較で一致するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to test. / 検証対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to compare to the end of this Utf8StringSequence. / この Utf8StringSequence の末尾と比較する Utf8StringMemory。</param>
        /// <returns>true if value matches the end of this Utf8StringSequence; otherwise, false.<br/>
        /// 一致した場合は true、一致しなかった場合は false を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringSequence source, in Utf8StringMemory value)
        {
            return source.EndsWith(value, StringComparison.Ordinal);
        }
    }
}
