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
        /// Converts all ASCII characters in the Utf8StringMemory to uppercase.<br/>
        /// Utf8StringMemory 内のすべての ASCII 文字を大文字に変換します。
        /// </summary>
        /// <returns>The uppercase Utf8StringMemory. / 大文字に変換された Utf8StringMemory。</returns>
        public static Utf8StringMemory AsciiToUpper(in this Utf8StringMemory source)
        {
            if (source.Span.ContainsAsciiLower())
            {
                return source.Span.AsciiToUpper();
            }
            else
            {
                return source;
            }
        }
    }
}

