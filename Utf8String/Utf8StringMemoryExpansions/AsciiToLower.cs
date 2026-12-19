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
        /// Converts all ASCII uppercase characters in the Utf8StringMemory to lowercase.<br/>
        /// Utf8StringMemory 内のすべての ASCII 大文字を小文字に変換します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory instance to convert. / 変換する Utf8StringMemory インスタンス。</param>
        /// <returns>A new Utf8StringMemory with all ASCII uppercase characters converted to lowercase. / ASCII 大文字がすべて小文字に変換された新しい Utf8StringMemory。</returns>
        public static Utf8StringMemory AsciiToLower(in this Utf8StringMemory source)
        {
            if (source.Span.ContainsAsciiUpper())
            {
                return source.Span.AsciiToLower();
            }
            else
            {
                return source;
            }
        }
    }
}

