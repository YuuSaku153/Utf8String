// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringMemoryExpansions
    {
        /// <summary>
        /// Removes the specified prefix from the beginning of the Utf8StringMemory. <br/>
        /// 指定されたプレフィックスを Utf8StringMemory の先頭から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory instance to trim. / 対象となる Utf8StringMemory インスタンス。</param>
        /// <param name="value">The prefix to remove from the beginning. / 先頭から削除するプレフィックス。</param>
        /// <returns>The Utf8StringMemory with the prefix removed, or the original if no match. <br/>
        /// プレフィックスが削除された Utf8StringMemory、または一致しない場合は元の値。</returns>
        public static Utf8StringMemory TrimPrefix(in this Utf8StringMemory source, scoped in Utf8StringSpan value)
        {
            if (value.Length == 0 || source.Length < value.Length)
            {
                return source;
            }

            return source.Slice(0, value.Length).Equals(value) ? source.Slice(value.Length) : source;
        }

        /// <summary>
        /// Removes the specified prefix strings from the beginning of the Utf8StringMemory.<br/>
        /// Checks prefixes in descending order of length and removes the first matching one.<br/>
        /// 指定されたプレフィックス文字列を Utf8StringMemory の先頭から削除します。<br/>
        /// 長さの降順でプレフィックをチェックし、最初に一致するものを削除します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory instance to trim. / 対象となる Utf8StringMemory インスタンス。</param>
        /// <param name="trimStrings">The prefix strings to remove from the beginning. / 先頭から削除するプレフィックス文字列。</param>
        /// <returns>The Utf8StringMemory with the specified prefixes removed. / 指定されたプレフィックスが削除された Utf8StringMemory。</returns>
        public static Utf8StringMemory TrimPrefix(in this Utf8StringMemory source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
        {
            int max = int.MinValue;
            int next = int.MinValue;

            for (int i = 0; i < trimStrings.Length; i++)
            {
                max = Math.Max(max, trimStrings[i].Length);
            }

            do
            {
                next = int.MinValue;

                for (int i = 0; i < trimStrings.Length; i++)
                {
                    if (max == trimStrings[i].Length)
                    {
                        if (source.Length >= trimStrings[i].Length)
                        {
                            if (source.Slice(0, trimStrings[i].Length).Equals(trimStrings[i]))
                            {
                                return source.Slice(trimStrings[i].Length);
                            }
                        }
                    }
                    else if (max > trimStrings[i].Length)
                    {
                        next = Math.Max(next, trimStrings[i].Length);
                    }
                }

                max = next;
            }
            while (next != int.MinValue);

            return source;
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [Obsolete("Do not use this overload. Use TrimPrefix(ReadOnlySpan<Utf8StringMemory> trimStrings) instead.", true)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static Utf8StringMemory TrimPrefix(this Utf8StringMemory source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
