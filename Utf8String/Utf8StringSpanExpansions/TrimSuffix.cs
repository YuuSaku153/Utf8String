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
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Removes the specified suffix from the end of the Utf8StringSpan. <br/>
        /// 指定されたサフィックスを Utf8StringSpan の末尾から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to trim. / 対象の Utf8StringSpan インスタンス。</param>
        /// <param name="value">The suffix to remove from the end. / 末尾から削除するサフィックス。</param>
        /// <returns>The Utf8StringSpan with the suffix removed, or the original if no match. <br/>
        /// サフィックスが削除された Utf8StringSpan、または一致しない場合は元の値。</returns>
        public static Utf8StringSpan TrimSuffix(this Utf8StringSpan source, scoped in Utf8StringSpan value)
        {
            if (value.Length == 0 || source.Length < value.Length)
            {
                return source;
            }

            return source.Slice(source.Length - value.Length, value.Length).Equals(value) ? source.Slice(0, source.Length - value.Length) : source;
        }

        /// <summary>
        /// Removes the specified suffix strings from the end of the Utf8StringSpan.<br/>
        /// Checks suffixes in descending order of length and removes the first matching one.<br/>
        /// 指定されたサフィックス文字列を Utf8StringSpan の末尾から削除します。<br/>
        /// 長さの降順でサフィックスをチェックし、最初に一致するものを削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan instance to trim. / 対象の Utf8StringSpan インスタンス。</param>
        /// <param name="trimStrings">The suffix strings to remove from the end. / 末尾から削除するサフィックス文字列。</param>
        /// <returns>The Utf8StringSpan with the suffix removed, or the original if no match. <br/>
        /// サフィックスが削除された Utf8StringSpan、または一致しない場合は元の値。</returns>
        public static Utf8StringSpan TrimSuffix(this Utf8StringSpan source, params ReadOnlySpan<Utf8StringMemory> trimStrings)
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
                            if (source.Slice(source.Length - trimStrings[i].Length, trimStrings[i].Length).Equals(trimStrings[i]))
                            {
                                return source.Slice(0, (source.Length - trimStrings[i].Length));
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
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimSuffix(ReadOnlySpan<Utf8StringMemory> trimStrings) instead.", true)]
        public static Utf8StringSpan TrimSuffix(this Utf8StringSpan source, params ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
