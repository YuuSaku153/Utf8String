// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequence.TryGet メソッドの単体テスト
    /// </summary>
    /// <remarks>
    /// 再帰呼び出しにより StackOverflowException を発生させていた不具合の回帰テストを含みます。
    /// </remarks>
    public class Utf8StringSequence_TryGetTests
    {
        private static Utf8StringSequence CreateMultiSegmentSequence(params string[] values)
        {
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes(values[0])));
            Utf8StringSequenceSegment last = first;

            for (int i = 1; i < values.Length; i++)
            {
                last = last.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes(values[i])));
            }

            return new Utf8StringSequence(first, 0, last, last.Memory.Length);
        }

        /// <summary>
        /// TryGet - 単一セグメントのシーケンスを走査できる
        /// </summary>
        [Fact]
        public void TryGet_SingleSegment_IteratesAllBlocks()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            SequencePosition position = sequence.Start;

            // Act
            bool first = sequence.TryGet(ref position, out Utf8StringMemory memory);
            bool second = sequence.TryGet(ref position, out _);

            // Assert
            Assert.True(first);
            Assert.Equal("Hello", memory.ToString());
            Assert.False(second);
        }

        /// <summary>
        /// TryGet - 複数セグメントのシーケンスを全ブロック走査できる
        /// </summary>
        /// <remarks>
        /// 修正前は内部で自分自身を再帰呼び出ししており、ここで StackOverflowException が発生していました。
        /// </remarks>
        [Fact]
        public void TryGet_MultiSegment_IteratesAllBlocks()
        {
            // Arrange
            var sequence = CreateMultiSegmentSequence("Hello", " ", "World");
            SequencePosition position = sequence.Start;
            var results = new List<string>();

            // Act
            while (sequence.TryGet(ref position, out Utf8StringMemory memory))
            {
                results.Add(memory.ToString());
            }

            // Assert
            Assert.Equal(3, results.Count);
            Assert.Equal("Hello", results[0]);
            Assert.Equal(" ", results[1]);
            Assert.Equal("World", results[2]);
        }

        /// <summary>
        /// TryGet - advance が false の場合、位置が進まない
        /// </summary>
        [Fact]
        public void TryGet_AdvanceFalse_PositionDoesNotAdvance()
        {
            // Arrange
            var sequence = CreateMultiSegmentSequence("Hello", "World");
            SequencePosition position = sequence.Start;

            // Act
            bool first = sequence.TryGet(ref position, out Utf8StringMemory firstMemory, false);
            bool second = sequence.TryGet(ref position, out Utf8StringMemory secondMemory, false);

            // Assert
            Assert.True(first);
            Assert.True(second);
            Assert.Equal(firstMemory.ToString(), secondMemory.ToString());
            Assert.Equal("Hello", secondMemory.ToString());
        }

        /// <summary>
        /// TryGet - advance が true の場合、位置が進む
        /// </summary>
        [Fact]
        public void TryGet_AdvanceTrue_PositionAdvances()
        {
            // Arrange
            var sequence = CreateMultiSegmentSequence("Hello", "World");
            SequencePosition position = sequence.Start;

            // Act
            sequence.TryGet(ref position, out Utf8StringMemory firstMemory, true);
            sequence.TryGet(ref position, out Utf8StringMemory secondMemory, true);

            // Assert
            Assert.Equal("Hello", firstMemory.ToString());
            Assert.Equal("World", secondMemory.ToString());
        }

        /// <summary>
        /// TryGet - 末尾に到達すると false を返し、位置が元に戻される
        /// </summary>
        [Fact]
        public void TryGet_AtEnd_ReturnsFalseAndRestoresPosition()
        {
            // Arrange
            var sequence = CreateMultiSegmentSequence("Hello", "World");
            SequencePosition position = sequence.Start;
            sequence.TryGet(ref position, out _, true);
            sequence.TryGet(ref position, out _, true);
            SequencePosition beforeEnd = position;

            // Act
            bool result = sequence.TryGet(ref position, out _);

            // Assert
            Assert.False(result);
            Assert.Equal(beforeEnd, position);
        }

        /// <summary>
        /// TryGet - 空のシーケンスからはデータを取得できない
        /// </summary>
        [Fact]
        public void TryGet_EmptySequence_YieldsNoData()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            SequencePosition position = sequence.Start;

            // Act
            int blocks = 0;
            int total = 0;
            while (sequence.TryGet(ref position, out Utf8StringMemory memory))
            {
                total += memory.Length;
                blocks++;
                Assert.True(blocks < 10, "空のシーケンスからデータの取得が続いています。");
            }

            // Assert
            Assert.Equal(0, total);
        }
    }
}
