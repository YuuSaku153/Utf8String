// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;

namespace YuuSaku.Text
{
    public readonly partial struct Utf8StringSequence
    {
        /// <summary>
        /// Gets the <see cref="Utf8StringSequence"/> denoted by the specified range.<br/>
        /// 指定された範囲によって示される <see cref="Utf8StringSequence"/> を取得します。
        /// </summary>
        /// <param name="range">The range of bytes to get.<br/>取得するバイトの範囲。</param>
        /// <returns>The <see cref="Utf8StringSequence"/> for the specified range.<br/>
        /// 指定された範囲の <see cref="Utf8StringSequence"/>。</returns>
        /// <exception cref="ArgumentOutOfRangeException">The range is outside the bounds of this instance.<br/>
        /// 範囲がこのインスタンスの境界外の場合。</exception>
        /// <exception cref="ArgumentOutOfRangeException ">The end of the range is before the start of the range.<br/>
        /// 範囲の終了位置が開始位置より前の場合。</exception>
        public Utf8StringSequence this[Range range] => Slice(range);

        /// <summary>
        /// Creates a new <see cref="Utf8StringSequence"/> with the specified range.<br/>
        /// 指定された範囲で新しい <see cref="Utf8StringSequence"/> を作成します。
        /// </summary>
        /// <param name="range">The range of bytes to slice.<br/>スライスするバイトの範囲。</param>
        /// <returns>A new <see cref="Utf8StringSequence"/> containing the sliced data.<br/>
        /// スライスされたデータを含む新しい <see cref="Utf8StringSequence"/>。</returns>
        /// <remarks>
        /// The bounds are computed in <see cref="Int64"/> arithmetic, so this works on sequences longer
        /// than <see cref="int.MaxValue"/> even though <see cref="Range"/> stores its endpoints as
        /// <see cref="int"/>.<br/>
        /// 境界は <see cref="Int64"/> の演算で求めるため、<see cref="Range"/> の端点が
        /// <see cref="int"/> で保持されていても <see cref="int.MaxValue"/> より長いシーケンスで使えます。
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The range is outside the bounds of this instance.<br/>
        /// 範囲がこのインスタンスの境界外の場合。</exception>
        /// <exception cref="ArgumentOutOfRangeException ">The end of the range is before the start of the range.<br/>
        /// 範囲の終了位置が開始位置より前の場合。</exception>
        public Utf8StringSequence Slice(Range range)
        {
            long sourceLength = _source.Length;

            long start = range.Start.IsFromEnd ? sourceLength - range.Start.Value : range.Start.Value;
            long end = range.End.IsFromEnd ? sourceLength - range.End.Value : range.End.Value;

            if ((ulong)start > (ulong)sourceLength)
            {
                throw new ArgumentOutOfRangeException(nameof(range), start,
                    "The start of the range is outside the bounds of this instance.");
            }

            if ((ulong)end > (ulong)sourceLength)
            {
                throw new ArgumentOutOfRangeException(nameof(range), end,
                    "The end of the range is outside the bounds of this instance.");
            }

            if (end < start)
            {
                throw new ArgumentOutOfRangeException("The end of the range must not be before the start of the range.", nameof(range));
            }

            return _source.Slice(start, end - start);
        }
    }
}
