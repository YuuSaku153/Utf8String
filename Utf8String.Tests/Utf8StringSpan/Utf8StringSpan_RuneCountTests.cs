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
    /// Utf8StringSpan.RuneCount プロパティの単体テスト
    /// </summary>
    public class Utf8StringSpan_RuneCountTests
    {
        /// <summary>
        /// RuneCount - 空の場合 0 を返す
        /// </summary>
        [Fact]
        public void RuneCount_Empty_ReturnsZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            int result = span.RuneCount;

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// RuneCount - ASCII の場合 Length と同じ値を返す
        /// </summary>
        [Fact]
        public void RuneCount_Ascii_ReturnsByteLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            int result = span.RuneCount;

            // Assert
            Assert.Equal(5, result);
            Assert.Equal(span.Length, result);
        }

        /// <summary>
        /// RuneCount - 3 バイトの日本語文字をバイト数ではなくラン数で返す
        /// </summary>
        [Fact]
        public void RuneCount_ThreeByteJapanese_ReturnsRuneCount()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            int result = span.RuneCount;

            // Assert
            Assert.Equal(5, result);
            Assert.Equal(15, span.Length);
        }

        /// <summary>
        /// RuneCount - 4 バイトの絵文字を 1 ランとして返す
        /// </summary>
        [Fact]
        public void RuneCount_FourByteEmoji_ReturnsOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("😀"));

            // Act
            int result = span.RuneCount;

            // Assert
            Assert.Equal(1, result);
            Assert.Equal(4, span.Length);
        }

        /// <summary>
        /// RuneCount - 混在テキストを正しく数える
        /// </summary>
        [Fact]
        public void RuneCount_MixedText_ReturnsRuneCount()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Aあ😀Z"));

            // Act
            int result = span.RuneCount;

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// RuneCount - 不正なバイト列を 1 ランとして数える
        /// </summary>
        [Fact]
        public void RuneCount_InvalidByte_CountsAsOneRune()
        {
            // Arrange
            var span = new Utf8StringSpan(new byte[] { (byte)'A', 0xFF, (byte)'B' });

            // Act
            int result = span.RuneCount;

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// RuneCount - 途中で切れたマルチバイト列を 1 ランとして数える
        /// </summary>
        [Fact]
        public void RuneCount_TruncatedSequence_CountsAsOneRune()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("あ");
            var span = new Utf8StringSpan(bytes, 0, 1);

            // Act
            int result = span.RuneCount;

            // Assert
            Assert.Equal(1, result);
        }
    }
}
