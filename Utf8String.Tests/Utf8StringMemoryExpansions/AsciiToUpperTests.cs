// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringExpansions.AsciiToUpper メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_AsciiToUpperTests
    {
        #region Utf8StringMemory AsciiToUpper(this Utf8StringMemory self)

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_EmptyMemory_ReturnsEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Empty(result.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 小文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_LowercaseOnly_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 大文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_UppercaseOnly_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 混合文字を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_MixedCase_ConvertsLowercaseToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'L', (byte)'l', (byte)'O' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 数値と記号を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_NumbersAndSymbols_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 境界値：単一文字（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_SingleLowercaseChar_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 境界値：単一文字（大文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_SingleUppercaseChar_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'Z' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'Z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 境界値：ASCII 小文字の範囲外（0-47）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_AsciiRangeBelowLowercase_NoChange()
        {
            // Arrange
            var input = new byte[] { 0, 32, 47 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { 0, 32, 47 }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 境界値：ASCII 大文字の範囲外（91-127）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_AsciiRangeAboveUppercase_NoChange()
        {
            // Arrange
            var input = new byte[] { 91, 92, 93, 94, 95, 96, 127 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { 91, 92, 93, 94, 95, 96, 127 }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 境界値：ASCII 小文字の境界（a, z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_AsciiLowercaseBoundary_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'z' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A', (byte)'Z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 境界値：ASCII 大文字の境界（A, Z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_AsciiUppercaseBoundary_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'Z' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A', (byte)'Z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringMemory.AsciiToUpper - 長い文字列（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringMemory_LongLowercaseString_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] {
                (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e',
                (byte)'f', (byte)'g', (byte)'h', (byte)'i', (byte)'j'
            };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] {
                (byte)'A', (byte)'B', (byte)'C', (byte)'D', (byte)'E',
                (byte)'F', (byte)'G', (byte)'H', (byte)'I', (byte)'J'
            }, result.Span.ToArray());
        }

        #endregion

    }
}
