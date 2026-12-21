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
    /// Utf8StringMemory.RuneCount プロパティの単体テスト
    /// </summary>
    public class Utf8StringMemory_RuneCountTests
    {
        /// <summary>
        /// RuneCount - 空の場合 0 を返す
        /// </summary>
        [Fact]
        public void RuneCount_Empty_ReturnsZero()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            int result = memory.RuneCount;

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
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            int result = memory.RuneCount;

            // Assert
            Assert.Equal(5, result);
            Assert.Equal(memory.Length, result);
        }

        /// <summary>
        /// RuneCount - 3 バイトの日本語文字をバイト数ではなくラン数で返す
        /// </summary>
        [Fact]
        public void RuneCount_ThreeByteJapanese_ReturnsRuneCount()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            int result = memory.RuneCount;

            // Assert
            Assert.Equal(5, result);
            Assert.Equal(15, memory.Length);
        }

        /// <summary>
        /// RuneCount - 4 バイトの絵文字を 1 ランとして返す
        /// </summary>
        [Fact]
        public void RuneCount_FourByteEmoji_ReturnsOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"));

            // Act
            int result = memory.RuneCount;

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// RuneCount - 混在テキストを正しく数える
        /// </summary>
        [Fact]
        public void RuneCount_MixedText_ReturnsRuneCount()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Aあ😀Z"));

            // Act
            int result = memory.RuneCount;

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// RuneCount - 配列の部分範囲のみを数える
        /// </summary>
        [Fact]
        public void RuneCount_PartialArrayRange_CountsOnlySlice()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("XXあいうXX"), 2, 9);

            // Act
            int result = memory.RuneCount;

            // Assert
            Assert.Equal(3, result);
        }
    }
}
