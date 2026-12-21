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
    /// Utf8StringMemory.TryCopyTo メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemory_TryCopyToTests
    {
        /// <summary>
        /// TryCopyTo(Memory&lt;byte&gt;) - 十分な容量の場合 true を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Memory_SufficientCapacity_ReturnsTrueAndCopies()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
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
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var buffer = new byte[3];

            // Act
            bool result = source.TryCopyTo(new Memory<byte>(buffer));

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// TryCopyTo(Span&lt;byte&gt;) - 十分な容量の場合 true を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Span_SufficientCapacity_ReturnsTrueAndCopies()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var buffer = new byte[5];

            // Act
            bool result = source.TryCopyTo(buffer.AsSpan());

            // Assert
            Assert.True(result);
            Assert.Equal("Hello", Encoding.UTF8.GetString(buffer));
        }

        /// <summary>
        /// TryCopyTo(Span&lt;byte&gt;) - 容量が不足している場合 false を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_Span_InsufficientCapacity_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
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
            var source = new Utf8StringMemory(Array.Empty<byte>());
            var buffer = new byte[0];

            // Act
            bool result = source.TryCopyTo(buffer.AsSpan());

            // Assert
            Assert.True(result);
        }
    }
}
