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
        /// Converts all ASCII uppercase characters in the Utf8StringSpan to lowercase.<br/>
        /// Utf8StringSpan 内のすべての ASCII 大文字を小文字に変換します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to convert. / 変換する Utf8StringSpan インスタンス。</param>
        /// <returns>A new Utf8StringMemory with all ASCII uppercase characters converted to lowercase. / ASCII 大文字がすべて小文字に変換された新しい Utf8StringMemory。</returns>
        public static Utf8StringMemory AsciiToLower(scoped in this Utf8StringSpan source)
        {
            byte[] destination = new byte[source.Length];
            Ascii.ToLower(source, destination, out _);
            return destination;
        }
    }
}

