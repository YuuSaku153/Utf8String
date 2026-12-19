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
        /// Converts all ASCII characters in the Utf8StringSequence to uppercase.<br/>
        /// Utf8StringSequence 内のすべての ASCII 文字を大文字に変換します。
        /// </summary>
        /// <returns>The uppercase Utf8StringSequence. / 大文字に変換された Utf8StringSequence。</returns>
        public static Utf8StringSequence AsciiToUpper(in this Utf8StringSequence source)
        {
            var segmentHelper = new Utf8StringBuilder();

            var sequencesl = source.Slice(0);

            if (sequencesl.IsSingleSegment)
            {
                segmentHelper.Append(sequencesl.First.AsciiToUpper());
            }
            else
            {
                foreach (Utf8StringMemory segment in sequencesl.AsSequence())
                {
                    segmentHelper.Append(segment.AsciiToUpper());
                }
            }

            return segmentHelper.AsStringSequence();
        }
    }
}

