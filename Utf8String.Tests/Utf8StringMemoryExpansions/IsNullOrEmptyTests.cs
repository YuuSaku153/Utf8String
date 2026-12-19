// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.IsNullOrEmpty メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_IsNullOrEmptyTests
    {
        #region IsNullOrEmpty(this Utf8StringMemory self)

        /// <summary>
        /// IsNullOrEmpty - 空の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringMemory_Empty_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.IsNullOrEmpty();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrEmpty - 空でない Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringMemory_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = memory.IsNullOrEmpty();

            // Assert
            Assert.False(result);
        }

        #endregion

        #region IsNullOrEmpty(this Utf8StringMemory? self)

        /// <summary>
        /// IsNullOrEmpty - null の Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringMemoryNullable_Null_ReturnsTrue()
        {
            // Arrange
            Utf8StringMemory? memory = null;

            // Act
            var result = memory.IsNullOrEmpty();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrEmpty - 空の Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringMemoryNullable_Empty_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.IsNullOrEmpty();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrEmpty - 空でない Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringMemoryNullable_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = memory.IsNullOrEmpty();

            // Assert
            Assert.False(result);
        }

        #endregion

    }
}
