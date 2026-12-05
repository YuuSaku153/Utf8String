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
        /// Replaces all occurrences of a specified old value with a new value in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内の指定された古い値を新しい値にすべて置換します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to perform the replacement on. / 置換を行う Utf8StringSpan。</param>
        /// <param name="oldValue">The UTF-8 string span to replace. / 置換する UTF-8 文字列スパン。</param>
        /// <param name="newValue">The UTF-8 string span to replace with. / 置換後の UTF-8 文字列スパン。</param>
        /// <returns>A new UTF-8 string sequence with all occurrences replaced. <br/>
        /// すべての出現が置換された新しい UTF-8 文字列シーケンス。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence Replace(in this Utf8StringSpan self, scoped in Utf8StringSpan oldValue, scoped in Utf8StringSpan newValue)
        {
            self.Replace(oldValue, newValue, out var result);
            return result ?? new Utf8StringSequence(self.ToArray());
        }

        /// <summary>
        /// Replaces all occurrences of a specified substring within the Utf8StringSpan with another substring.<br/>
        /// Utf8StringSpan 内の指定された部分文字列のすべての出現を、別の部分文字列に置換します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to search and replace within. / 検索と置換を行う Utf8StringSpan</param>
        /// <param name="oldValue">The substring to replace. / 置換する部分文字列</param>
        /// <param name="newValue">The substring to replace with. / 置換後の部分文字列</param>
        /// <param name="result">The resulting Utf8StringSequence after replacement, or null if no replacement was made. / 置換後の Utf8StringSequence、または置換が行われなかった場合は null</param>
        /// <returns>The resulting Utf8StringSequence after replacement, or null if no replacement was made. <br/>
        /// 置換後の Utf8StringSequence、または置換が行われなかった場合は null</returns>
        internal static void Replace(this Utf8StringSpan self, scoped in Utf8StringSpan oldValue, scoped in Utf8StringSpan newValue, out Utf8StringSequence? result)
        {
            if (oldValue.Length <= 0)
            {
                result = null;
                return;
            }

            var index = self.IndexOf(oldValue);
            if (index >= 0)
            {
                var newStrng = newValue.ToMemory();
                var segmentHelper = new Utf8StringBuilder();

                segmentHelper.Append(self.Slice(0, index).ToMemory());
                segmentHelper.Append(newStrng);
                self = self.Slice(index + oldValue.Length);

                while ((index = self.IndexOf(oldValue)) >= 0)
                {
                    segmentHelper.Append(self.Slice(0, index).ToMemory());
                    segmentHelper.Append(newStrng);
                    self = self.Slice(index + oldValue.Length);
                }

                segmentHelper.Append(self.ToMemory());
                result = segmentHelper.AsStringSequence();
            }
            else
            {
                result = null;
            }
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use Replace(Utf8StringSpan oldValue, Utf8StringSpan newValue) instead.", true)]
        public static Utf8StringMemory Replace(this Utf8StringSpan self, string oldValue, string newValue)
        {
            throw new NotSupportedException();
        }

    }
}
