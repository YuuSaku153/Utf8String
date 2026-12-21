// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;

namespace YuuSaku.Text
{
    public readonly partial struct Utf8StringMemory
    {
        /// <summary>
        /// Gets the <see cref="Utf8StringMemory"/> denoted by the specified range.<br/>
        /// 指定された範囲によって示される <see cref="Utf8StringMemory"/> を取得します。
        /// </summary>
        /// <param name="range">The range of bytes to get.<br/>取得するバイトの範囲。</param>
        /// <returns>The <see cref="Utf8StringMemory"/> for the specified range.<br/>
        /// 指定された範囲の <see cref="Utf8StringMemory"/>。</returns>
        /// <exception cref="ArgumentOutOfRangeException">The range is outside the bounds of this instance.<br/>
        /// 範囲がこのインスタンスの境界外の場合。</exception>
        /// <exception cref="ArgumentOutOfRangeException ">The end of the range is before the start of the range.<br/>
        /// 範囲の終了位置が開始位置より前の場合。</exception>
        public Utf8StringMemory this[Range range] => Slice(range);

        /// <summary>
        /// Creates a new <see cref="Utf8StringMemory"/> with the specified range.<br/>
        /// 指定された範囲で新しい <see cref="Utf8StringMemory"/> を作成します。
        /// </summary>
        /// <param name="range">The range of bytes to slice.<br/>スライスするバイトの範囲。</param>
        /// <returns>A new <see cref="Utf8StringMemory"/> containing the sliced data.<br/>
        /// スライスされたデータを含む新しい <see cref="Utf8StringMemory"/>。</returns>
        /// <exception cref="ArgumentOutOfRangeException">The range is outside the bounds of this instance.<br/>
        /// 範囲がこのインスタンスの境界外の場合。</exception>
        /// <exception cref="ArgumentOutOfRangeException ">The end of the range is before the start of the range.<br/>
        /// 範囲の終了位置が開始位置より前の場合。</exception>
        public Utf8StringMemory Slice(Range range)
        {
            (int offset, int length) = range.GetOffsetAndLength(_source.Length);
            return new Utf8StringMemory(_source.Slice(offset, length));
        }
    }
}
