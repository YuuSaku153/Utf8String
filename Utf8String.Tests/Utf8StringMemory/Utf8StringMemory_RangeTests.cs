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
    /// Utf8StringMemory の Range インデクサおよび Slice(Range) の単体テスト
    /// </summary>
    public class Utf8StringMemory_RangeTests
    {
        /// <summary>
        /// Slice(Range) - 中央の範囲を切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_MiddleRange_ReturnsSubstring()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = memory.Slice(6..11);

            // Assert
            Assert.Equal("World", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 先頭からの範囲を切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_OpenStart_ReturnsPrefix()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = memory.Slice(..5);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Slice(Range) - 末尾までの範囲を切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_OpenEnd_ReturnsSuffix()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = memory.Slice(6..);

            // Assert
            Assert.Equal("World", result.ToString());
        }

        /// <summary>
        /// Slice(Range) - 範囲演算子のみで全体を返す
        /// </summary>
        [Fact]
        public void Slice_Range_FullRange_ReturnsSameContent()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = memory.Slice(..);

            // Assert
            Assert.Equal("Hello World", result.ToString());
            Assert.Equal(memory.Length, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 末尾からのインデックスを支持する
        /// </summary>
        [Fact]
        public void Slice_Range_FromEnd_ReturnsSuffix()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = memory.Slice(^5..);

            // Assert
            Assert.Equal("World", result.ToString());
        }

        /// <summary>
        /// Slice(Range) - 空の範囲を返す
        /// </summary>
        [Fact]
        public void Slice_Range_EmptyRange_ReturnsEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = memory.Slice(2..2);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 3 バイト文字の境界で切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_MultiByteContent_SlicesByBytes()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("あいうえお"));

            // Act
            var result = memory.Slice(3..6);

            // Assert
            Assert.Equal(3, result.Length);
            Assert.Equal("い", result.ToString());
        }

        /// <summary>
        /// Slice(Range) - 境界外の範囲で ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_Range_OutOfRange_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")).Slice(0..10));
        }

        /// <summary>
        /// インデクサ - Slice(Range) と同じ結果を返す
        /// </summary>
        [Fact]
        public void Indexer_Range_ReturnsSameAsSlice()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var byIndexer = memory[6..11];
            var bySlice = memory.Slice(6..11);

            // Assert
            Assert.Equal("World", byIndexer.ToString());
            Assert.Equal(bySlice.ToString(), byIndexer.ToString());
        }
    }
}
