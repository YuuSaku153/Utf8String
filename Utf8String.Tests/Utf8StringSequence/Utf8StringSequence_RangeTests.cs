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
    /// Utf8StringSequence の Range インデクサおよび Slice(Range) の単体テスト
    /// </summary>
    public class Utf8StringSequence_RangeTests
    {
        /// <summary>
        /// 複数のセグメントに分割された Utf8StringSequence を生成します。
        /// </summary>
        private static Utf8StringSequence CreateMultiSegmentSequence(params string[] values)
        {
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes(values[0])));
            Utf8StringSequenceSegment last = first;

            for (int i = 1; i < values.Length; i++)
            {
                last = last.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes(values[i])));
            }

            return new Utf8StringSequence(first, 0, last, last.StringMemory.Length);
        }

        /// <summary>
        /// Slice(Range) - 中央の範囲を切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_MiddleRange_ReturnsSubstring()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = sequence.Slice(6..11);

            // Assert
            Assert.Equal("World", result.ToString());
            Assert.Equal(5L, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 先頭からの範囲を切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_OpenStart_ReturnsPrefix()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = sequence.Slice(..5);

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
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = sequence.Slice(6..);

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
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = sequence.Slice(..);

            // Assert
            Assert.Equal("Hello World", result.ToString());
            Assert.Equal(sequence.Length, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 末尾からのインデックスを支持する
        /// </summary>
        [Fact]
        public void Slice_Range_FromEnd_ReturnsSuffix()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = sequence.Slice(^5..);

            // Assert
            Assert.Equal("World", result.ToString());
        }

        /// <summary>
        /// Slice(Range) - 末尾からの範囲を両端に使う
        /// </summary>
        [Fact]
        public void Slice_Range_FromEndBoth_ReturnsSubstring()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var result = sequence.Slice(^6..^1);

            // Assert
            Assert.Equal(" Worl", result.ToString());
            Assert.Equal(5L, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 空の範囲を返す
        /// </summary>
        [Fact]
        public void Slice_Range_EmptyRange_ReturnsEmpty()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = sequence.Slice(2..2);

            // Assert
            Assert.Equal(0L, result.Length);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Slice(Range) - 空のインスタンスから空の範囲を返す
        /// </summary>
        [Fact]
        public void Slice_Range_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = sequence.Slice(..);

            // Assert
            Assert.Equal(0L, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 3 バイト文字の境界で切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_MultiByteContent_SlicesByBytes()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("あいうえお"));

            // Act
            var result = sequence.Slice(3..6);

            // Assert
            Assert.Equal(3L, result.Length);
            Assert.Equal("い", result.ToString());
        }

        /// <summary>
        /// Slice(Range) - 境界外の範囲で ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_Range_OutOfRange_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")).Slice(0..10));
        }

        /// <summary>
        /// Slice(Range) - 開始位置が境界外の場合 ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_Range_StartOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => sequence.Slice(8..));
        }

        /// <summary>
        /// Slice(Range) - 末尾からの指定が長さを超える場合 ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_Range_FromEndBeyondLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => sequence.Slice(^10..));
        }

        /// <summary>
        /// Slice(Range) - 開始位置が終了位置を超える場合 ArgumentException をスローする
        /// </summary>
        [Fact]
        public void Slice_Range_StartAfterEnd_ThrowsArgumentException()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act & Assert
            Assert.Throws<ArgumentException>(() => sequence.Slice(7..3));
        }

        /// <summary>
        /// Slice(Range) - 複数セグメントで開始位置が終了位置を超える場合 ArgumentException をスローする
        /// </summary>
        [Fact]
        public void Slice_Range_MultiSegmentStartAfterEnd_ThrowsArgumentException()
        {
            // Arrange
            var sequence = CreateMultiSegmentSequence("Hello", " ", "World");

            // Act & Assert
            Assert.Throws<ArgumentException>(() => sequence.Slice(9..2));
        }

        /// <summary>
        /// インデクサ - Slice(Range) と同じ結果を返す
        /// </summary>
        [Fact]
        public void Indexer_Range_ReturnsSameAsSlice()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));

            // Act
            var byIndexer = sequence[6..11];
            var bySlice = sequence.Slice(6..11);

            // Assert
            Assert.Equal("World", byIndexer.ToString());
            Assert.Equal(bySlice.ToString(), byIndexer.ToString());
        }

        /// <summary>
        /// Slice(Range) - 複数セグメントにまたがる範囲を切り出す
        /// </summary>
        [Fact]
        public void Slice_Range_MultiSegment_SpansSegments()
        {
            // Arrange
            var sequence = CreateMultiSegmentSequence("Hello", " ", "World");

            // Act
            var result = sequence.Slice(4..8);

            // Assert
            Assert.Equal("o Wo", result.ToString());
            Assert.Equal(4L, result.Length);
        }

        /// <summary>
        /// Slice(Range) - 複数セグメントの全体を返す
        /// </summary>
        [Fact]
        public void Slice_Range_MultiSegment_FullRange_ReturnsSameContent()
        {
            // Arrange
            var sequence = CreateMultiSegmentSequence("Hello", " ", "World");

            // Act
            var result = sequence.Slice(..);

            // Assert
            Assert.Equal("Hello World", result.ToString());
        }
    }
}
