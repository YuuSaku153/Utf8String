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
    /// <summary>
    /// Represents a builder for constructing string sequences by concatenating <see cref="Utf8StringMemory"/> instances.<br/>
    /// <see cref="Utf8StringMemory"/> を連結して文字列シーケンスを構築するためのビルダーを表します。<br/>
    /// </summary>
    public struct Utf8StringBuilder
    {
        private Utf8StringSequenceSegment? EndSegment { get; set; }
        private Utf8StringSequenceSegment? StartSegment { get; set; }

        /// <summary>
        /// Gets the complete <see cref="Utf8StringSequence"/> built by this builder.<br/>
        /// このビルダーによって構築された完全な <see cref="Utf8StringSequence"/> を取得します。
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringSequence AsStringSequence()
        {
            if (EndSegment != null)
            {
                return new Utf8StringSequence(StartSegment!, 0, EndSegment, EndSegment.StringMemory.Length).Slice(0);
            }
            else
            {
                return new Utf8StringSequence();
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringBuilder"/> struct.<br/>
        /// <see cref="Utf8StringBuilder"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        public Utf8StringBuilder()
        {
            StartSegment = null;
            EndSegment = null;
        }

        /// <summary>
        /// Appends the specified <see cref="Utf8StringMemory"/> to the builder.<br/>
        /// 指定された <see cref="Utf8StringMemory"/> をビルダーに追加します。
        /// </summary>
        /// <param name="memory">The UTF-8 memory to append.<br/>
        /// 追加する UTF-8 メモリ。</param>
        public void Append(in Utf8StringMemory memory)
        {
            if (memory.Length > 0)
            {
                if (EndSegment == null)
                {
                    StartSegment = new Utf8StringSequenceSegment(memory);
                    EndSegment = StartSegment;
                }
                else
                {
                    EndSegment = EndSegment.Append(memory);
                }
            }
        }

        /// <summary>
        /// Appends the specified <see cref="Utf8StringSequence"/> to the builder.<br/>
        /// 指定された <see cref="Utf8StringSequence"/> をビルダーに追加します。
        /// </summary>
        /// <param name="sequence">The UTF-8 sequence to append.<br/>
        /// 追加する UTF-8 シーケンス。</param>
        public void Append(in Utf8StringSequence sequence)
        {
            if (sequence.Length > 0)
            {
                var sequencesl = sequence.Slice(0);

                if (sequencesl.IsSingleSegment)
                {
                    Append(sequencesl.First);
                }
                else
                {
                    foreach (var segment in sequencesl.AsSequence())
                    {
                        Append(segment);
                    }
                }
            }
        }

    }
}

