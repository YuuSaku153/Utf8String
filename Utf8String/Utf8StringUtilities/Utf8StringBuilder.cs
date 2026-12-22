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
        /// Gets the total number of UTF-8 bytes appended so far.<br/>
        /// これまでに追加された UTF-8 バイトの総数。
        /// </summary>
        public long Length { get; private set; }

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
                return Utf8StringSequence.Empty;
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
            Length = 0;
        }

        /// <summary>
        /// Removes all appended segments from the builder.<br/>
        /// 追加されたすべてのセグメントをビルダーから削除します。
        /// </summary>
        public void Clear()
        {
            StartSegment = null;
            EndSegment = null;
            Length = 0;
        }

        /// <summary>
        /// Appends the UTF-8 encoding of the specified string as a newly allocated segment.<br/>
        /// 指定された文字列の UTF-8 エンコードを新しいセグメントとして割り付けて追加します。
        /// </summary>
        /// <param name="value">The string to encode and append. <see langword="null" /> or an empty string appends nothing.<br/>
        /// エンコードして追加する文字列。<see langword="null" /> または空文字列の場合は何も追加されません。</param>
        public void Append(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            var bytes = new byte[Encoding.UTF8.GetByteCount(value)];
            Encoding.UTF8.GetBytes(value, bytes);
            Append(new Utf8StringMemory(bytes));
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

                Length += memory.Length;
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

        /// <summary>
        /// Decodes the appended bytes as UTF-8 without consuming the builder.<br/>
        /// ビルダーを消費せずに、追加されたバイトを UTF-8 としてデコードします。
        /// </summary>
        /// <returns>The decoded string. / デコードされた文字列。</returns>
        public override string ToString() => AsStringSequence().ToString();

    }
}

