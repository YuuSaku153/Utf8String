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
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Replaces all occurrences of a specified old value with a new value in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内の指定された古い値を新しい値にすべて置換します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to perform the replacement on. / 置換を行う Utf8StringSequence。</param>
        /// <param name="oldValue">The UTF-8 string span to replace. / 置換する UTF-8 文字列スパン。</param>
        /// <param name="newValue">The UTF-8 string span to replace with. / 置換後の UTF-8 文字列スパン。</param>
        /// <returns>A new UTF-8 string sequence with all occurrences replaced. <br/>
        /// すべての出現が置換された新しい UTF-8 文字列シーケンス。</returns>
        public static Utf8StringSequence Replace(this Utf8StringSequence source, scoped in Utf8StringSpan oldValue, scoped in Utf8StringSpan newValue)
        {
            if (oldValue.Length <= 0)
            {
                return source;
            }

            var index = source.IndexOf(oldValue);
            if (index >= 0)
            {
                var segmentHelper = new Utf8StringValuegBuilder();

                segmentHelper.Append(source.Slice(0, index));
                segmentHelper.Append(newValue);
                source = source.Slice(index + oldValue.Length);

                while ((index = source.IndexOf(oldValue)) >= 0)
                {
                    segmentHelper.Append(source.Slice(0, index));
                    segmentHelper.Append(newValue);
                    source = source.Slice(index + oldValue.Length);
                }

                segmentHelper.Append(source.ToMemory());
                return segmentHelper.ToStringSequence();
            }
            else
            {
                return source;
            }
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use Replace(Utf8StringSpan oldValue, Utf8StringSpan newValue) instead.", true)]
        public static Utf8StringSequence Replace(this Utf8StringSequence source, string oldValue, string newValue)
        {
            throw new NotSupportedException();
        }

    }
}
