// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.IsNullOrWhiteSpace メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_IsNullOrWhiteSpaceTests
    {
        #region IsNullOrWhiteSpace(this Utf8StringSpan self)

        /// <summary>
        /// IsNullOrWhiteSpace - 空の Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSpan_Empty_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(ReadOnlySpan<byte>.Empty);

            // Act
            var result = span.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空白のみを含む Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSpan_OnlyWhiteSpace_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(new byte[] { (byte)' ', (byte)'\t', (byte)'\n', (byte)'\r' }.AsSpan());

            // Act
            var result = span.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空でない Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSpan_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' }.AsSpan());

            // Act
            var result = span.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 文字と空白が混在する Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSpan_MixedContent_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(new byte[] { (byte)' ', (byte)'a', (byte)' ', (byte)'b', (byte)' ' }.AsSpan());

            // Act
            var result = span.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の空白文字を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSpan_SingleSpaceChar_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(new byte[] { (byte)' ' }.AsSpan());

            // Act
            var result = span.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の文字を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSpan_SingleChar_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(new byte[] { (byte)'a' }.AsSpan());

            // Act
            var result = span.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        #endregion

    }
}
