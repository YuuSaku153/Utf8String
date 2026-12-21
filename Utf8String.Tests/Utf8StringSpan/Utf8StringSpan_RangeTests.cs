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
    /// Utf8StringSpan の Range インデクサおよび Slice(Range) の単体テスト
    /// </summary>
    public class Utf8StringSpan_RangeTests
    {
        /// <summary>
        /// Slice(Range) - 中央の範囲を切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_MiddleRange_ReturnsSubstring()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = span.Slice(6..11);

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
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = span.Slice(..5);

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
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = span.Slice(6..);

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
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = span.Slice(..);

            // Assert
            Assert.Equal("Hello World", result.ToString());
            Assert.Equal(span.Length, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 末尾からのインデックスを支持する
        /// </summary>
        [Fact]
        public void Slice_Range_FromEnd_ReturnsSuffix()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = span.Slice(^5..);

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
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = span.Slice(2..2);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Slice(Range) - マルチバイト文字列でもバイト単位で切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_MultiByteContent_SlicesByBytes()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));

            // Act
            var result = span.Slice(3..6);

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
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello")).Slice(0..10));
        }

        /// <summary>
        /// インデクサ - Slice(Range) と同じ結果を返す
        /// </summary>
        [Fact]
        public void Indexer_Range_ReturnsSameAsSlice()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var byIndexer = span[6..11];
            var bySlice = span.Slice(6..11);

            // Assert
            Assert.Equal("World", byIndexer.ToString());
            Assert.Equal(bySlice.ToString(), byIndexer.ToString());
        }
    }
}
