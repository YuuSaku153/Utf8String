// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.IsNullOrEmpty メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_IsNullOrEmptyTests
    {
        #region IsNullOrEmpty(this Utf8StringSpan self)

        /// <summary>
        /// IsNullOrEmpty - 空の Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringSpan_Empty_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(ReadOnlySpan<byte>.Empty);

            // Act
            var result = span.IsNullOrEmpty();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrEmpty - 空でない Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringSpan_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' }.AsSpan());

            // Act
            var result = span.IsNullOrEmpty();

            // Assert
            Assert.False(result);
        }

        #endregion

    }
}