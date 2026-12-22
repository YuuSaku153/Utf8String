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
    /// Represents a segment in a sequence of UTF-8 string memory segments.<br/>
    /// UTF-8 文字列メモリのシーケンスにおけるセグメントを表します。
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public sealed class Utf8StringSequenceSegment : ReadOnlySequenceSegment<byte>
    {
        /// <summary>
        /// Gets the UTF-8 string memory associated with this segment.<br/>
        /// このセグメントに関連付けられた UTF-8 文字列メモリを取得します。
        /// </summary>
        public Utf8StringMemory StringMemory => Memory;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequenceSegment"/> class.<br/>
        /// <see cref="Utf8StringSequenceSegment"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="memory">
        /// The UTF-8 string memory to store in this segment.<br/>
        /// このセグメントに格納する UTF-8 文字列メモリ。
        /// </param>
        public Utf8StringSequenceSegment(in Utf8StringMemory memory)
        {
            Memory = memory;
            RunningIndex = 0;
        }

        /// <summary>
        /// Appends a new segment to this sequence and returns it.<br/>
        /// このシーケンスに新しいセグメントを連結し、そのセグメントを返します。
        /// </summary>
        /// <param name="memory">
        /// The UTF-8 string memory for the new segment.<br/>
        /// 新しいセグメントの UTF-8 文字列メモリ。
        /// </param>
        /// <returns>
        /// The newly created segment with updated <see cref="ReadOnlySequenceSegment{T}.RunningIndex"/> and <see cref="ReadOnlySequenceSegment{T}.Next"/>.<br/>
        /// 更新された <see cref="ReadOnlySequenceSegment{T}.RunningIndex"/> と <see cref="ReadOnlySequenceSegment{T}.Next"/> を持つ新しく作成されたセグメント。
        /// </returns>
        public Utf8StringSequenceSegment Append(in Utf8StringMemory memory)
        {
            var nextSegment = new Utf8StringSequenceSegment(memory)
            {
                RunningIndex = RunningIndex + Memory.Length
            };
            Next = nextSegment;
            return nextSegment;
        }
    }

}

