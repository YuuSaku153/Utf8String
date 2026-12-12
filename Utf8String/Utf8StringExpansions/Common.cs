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
    /// <summary>
    /// 拡張メソッドを提供するクラスです。
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static partial class Utf8StringExpansions
    {
        /// <summary>
        ///  Searches for any of a number of specified delimiters and optionally advances past the first one to be found.
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="delimiters">The delimiters to search for.</param>
        /// <param name="advancePastDelimiter">true to move past the first instance of any of the given delimiters; false to not move past the delimiter.</param>
        /// <returns>true if any of the given delimiters was found; otherwise, false.</returns>
        internal static bool TryAdvanceToAny(ref this SequenceReader<byte> reader, SearchValues<byte> delimiters, bool advancePastDelimiter = true)
        {
            while (!reader.End)
            {
                var span = reader.UnreadSpan;
                var index = span.IndexOfAny(delimiters);
                if (index >= 0)
                {
                    if (advancePastDelimiter)
                    {
                        reader.Advance(index + 1);
                    }
                    else
                    {
                        reader.Advance(index);
                    }
                    return true;
                }
                reader.Advance(span.Length);
            }
            return false;
        }

        /// <summary>
        ///  Tries to read everything up to any of the specified delimiters.
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="sequence">When the method returns, contains the data read, if any.</param>
        /// <param name="delimiters">The delimiters to look for.</param>
        /// <param name="advancePastDelimiter">true to move past the first instance of any of the given delimiters; false to not move past the delimiter.</param>
        /// <returns>true if any of the given delimiters was found; otherwise, false.</returns>
        internal static bool TryReadToAny(ref this SequenceReader<byte> reader, out ReadOnlySequence<byte> sequence, SearchValues<byte> delimiters, bool advancePastDelimiter = true)
        {
            var start = reader.Position;

            while (!reader.End)
            {
                var span = reader.UnreadSpan;
                var index = span.IndexOfAny(delimiters);
                if (index >= 0)
                {
                    if (advancePastDelimiter)
                    {
                        reader.Advance(index + 1);
                    }
                    else
                    {
                        reader.Advance(index);
                    }
                    sequence = reader.Sequence.Slice(start, reader.Position);
                    return true;
                }
                reader.Advance(span.Length);
            }
            sequence = default;
            return false;
        }

    }

    /// <summary>
    /// 拡張メソッドを提供するクラスです。
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static partial class Utf8StringMemoryExpansions
    {

    }

    /// <summary>
    /// 拡張メソッドを提供するクラスです。
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static partial class Utf8StringSequenceExpansions
    {

    }

    /// <summary>
    /// 拡張メソッドを提供するクラスです。
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static partial class Utf8StringSpanExpansions
    {

    }

}
