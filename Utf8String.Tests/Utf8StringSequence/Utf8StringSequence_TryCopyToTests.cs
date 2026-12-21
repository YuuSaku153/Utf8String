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
    /// Utf8StringSequence.TryCopyTo メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequence_TryCopyToTests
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

        #region TryCopyTo(Span<byte>)

        /// <summary>
        /// TryCopyTo(Span&lt;byte&gt;) - 十分な容量の場合 true を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Span_SufficientCapacity_ReturnsTrueAndCopies()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var buffer = new byte[5];

            // Act
            bool result = source.TryCopyTo(buffer.AsSpan());

            // Assert
            Assert.True(result);
            Assert.Equal("Hello", Encoding.UTF8.GetString(buffer));
        }

        /// <summary>
        /// TryCopyTo(Span&lt;byte&gt;) - 容量に余裕がある場合 true を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Span_LargerCapacity_ReturnsTrueAndCopies()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var buffer = new byte[10];

            // Act
            bool result = source.TryCopyTo(buffer.AsSpan());

            // Assert
            Assert.True(result);
            Assert.Equal("Hello", Encoding.UTF8.GetString(buffer, 0, 5));
        }

        /// <summary>
        /// TryCopyTo(Span&lt;byte&gt;) - 容量が不足している場合 false を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Span_InsufficientCapacity_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var buffer = new byte[4];

            // Act
            bool result = source.TryCopyTo(buffer.AsSpan());

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// TryCopyTo(Span&lt;byte&gt;) - 空のソースは常に true を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Span_EmptySource_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var buffer = new byte[0];

            // Act
            bool result = source.TryCopyTo(buffer.AsSpan());

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// TryCopyTo(Span&lt;byte&gt;) - 複数セグメントのソースを連続した領域へコピーする
        /// </summary>
        [Fact]
        public void TryCopyTo_Span_MultiSegment_CopiesAllBytes()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("Hello", " ", "World");
            var buffer = new byte[11];

            // Act
            bool result = source.TryCopyTo(buffer.AsSpan());

            // Assert
            Assert.True(result);
            Assert.Equal("Hello World", Encoding.UTF8.GetString(buffer));
        }

        #endregion

        #region TryCopyTo(Memory<byte>)

        /// <summary>
        /// TryCopyTo(Memory&lt;byte&gt;) - 十分な容量の場合 true を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Memory_SufficientCapacity_ReturnsTrueAndCopies()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var buffer = new byte[10];

            // Act
            bool result = source.TryCopyTo(new Memory<byte>(buffer));

            // Assert
            Assert.True(result);
            Assert.Equal("Hello", Encoding.UTF8.GetString(buffer, 0, 5));
        }

        /// <summary>
        /// TryCopyTo(Memory&lt;byte&gt;) - 容量が不足している場合 false を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Memory_InsufficientCapacity_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var buffer = new byte[3];

            // Act
            bool result = source.TryCopyTo(new Memory<byte>(buffer));

            // Assert
            Assert.False(result);
        }

        #endregion

    }
}
