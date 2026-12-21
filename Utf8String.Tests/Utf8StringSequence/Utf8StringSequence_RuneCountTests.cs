// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequence.RuneCount プロパティの単体テスト
    /// </summary>
    public class Utf8StringSequence_RuneCountTests
    {
        /// <summary>
        /// RuneCount - 空の場合 0 を返す
        /// </summary>
        [Fact]
        public void RuneCount_Empty_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence();

            // Act
            int result = sequence.RuneCount;

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// RuneCount - シングルセグメントの ASCII で Length と同じ値を返す
        /// </summary>
        [Fact]
        public void RuneCount_SingleSegmentAscii_ReturnsByteLength()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            int result = sequence.RuneCount;

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// RuneCount - シングルセグメントの日本語をラン数で返す
        /// </summary>
        [Fact]
        public void RuneCount_SingleSegmentJapanese_ReturnsRuneCount()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            int result = sequence.RuneCount;

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// RuneCount - マルチセグメントでもラン数を正しく返す
        /// </summary>
        [Fact]
        public void RuneCount_MultiSegment_ReturnsRuneCount()
        {
            // Arrange
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("AB")));
            var second = first.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = new Utf8StringSequence(first, 0, second, second.Memory.Length);

            // Act
            int result = sequence.RuneCount;

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// RuneCount - セグメント境界にまたがる 4 バイト絵文字を 1 ランとして数える
        /// </summary>
        [Fact]
        public void RuneCount_EmojiSplitAcrossSegments_CountsAsOneRune()
        {
            // Arrange
            byte[] emoji = Encoding.UTF8.GetBytes("😀");
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(emoji, 0, 2));
            var second = first.Append(new Utf8StringMemory(emoji, 2, 2));
            var sequence = new Utf8StringSequence(first, 0, second, 2);

            // Act
            int result = sequence.RuneCount;

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// RuneCount - 不正なバイト列を 1 ランとして数える
        /// </summary>
        [Fact]
        public void RuneCount_InvalidByte_CountsAsOneRune()
        {
            // Arrange
            var sequence = new Utf8StringSequence(new byte[] { (byte)'A', 0xFF, (byte)'B' });

            // Act
            int result = sequence.RuneCount;

            // Assert
            Assert.Equal(3, result);
        }
    }
}
