// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringExpansions.AsciiToLower メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_AsciiToLowerTests
    {
        #region  Utf8StringMemory AsciiToLower(this Utf8StringMemory self)

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_EmptyMemory_ReturnsEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Empty(result.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 大文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_UppercaseOnly_ConvertsToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 小文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_LowercaseOnly_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 混合文字を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_MixedCase_ConvertsUppercaseToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'L', (byte)'l', (byte)'O' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 数値と記号を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_NumbersAndSymbols_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 境界値：単一文字（大文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_SingleUppercaseChar_ConvertsToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'Z' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 境界値：単一文字（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_SingleLowercaseChar_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'a' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 境界値：ASCII 大文字の境界（A と Z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_UppercaseBoundary_AandZ_ConvertsCorrectly()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'Z' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'a', (byte)'z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToLower - 境界値：ASCII 小文字の境界（a と z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringMemory_LowercaseBoundary_aandZ_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'z' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'a', (byte)'z' }, result.Span.ToArray());
        }

        #endregion

    }
}
