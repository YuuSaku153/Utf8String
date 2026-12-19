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
        /// Converts all ASCII uppercase characters in the Utf8StringSequence to lowercase.<br/>
        /// Utf8StringSequence 内のすべての ASCII 大文字を小文字に変換します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence instance to convert. / 変換する Utf8StringSequence インスタンス。</param>
        /// <returns>A new Utf8StringSequence with all ASCII uppercase characters converted to lowercase. / ASCII 大文字がすべて小文字に変換された新しい Utf8StringSequence。</returns>
        public static Utf8StringSequence AsciiToLower(in this Utf8StringSequence source)
        {
            var segmentHelper = new Utf8StringBuilder();

            var sequencesl = source.Slice(0);

            if (sequencesl.IsSingleSegment)
            {
                segmentHelper.Append(sequencesl.First.AsciiToLower());
            }
            else
            {
                foreach (Utf8StringMemory segment in sequencesl.AsSequence())
                {
                    segmentHelper.Append(segment.AsciiToLower());
                }
            }

            return segmentHelper.AsStringSequence();
        }
    }
}

