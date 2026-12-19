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
    public class AsciiToLowerTests_Utf8StringSpanExpansions
    {
        #region Utf8StringMemory AsciiToLower(this Utf8StringSpan self)

        /// <summary>
        /// Utf8StringSpan.AsciiToLower - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSpan_EmptySpan_ReturnsEmpty()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = span.AsciiToLower();

            // Assert
            Assert.Empty(result.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToLower - 大文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSpan_UppercaseOnly_ConvertsToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'W', (byte)'O', (byte)'R', (byte)'L', (byte)'D' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToLower - 小文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSpan_LowercaseOnly_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'t', (byte)'e', (byte)'s', (byte)'t' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'t', (byte)'e', (byte)'s', (byte)'t' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToLower - 混合文字を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSpan_MixedCase_ConvertsUppercaseToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'T', (byte)'e', (byte)'S', (byte)'t', (byte)'1', (byte)'2', (byte)'3' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'t', (byte)'e', (byte)'s', (byte)'t', (byte)'1', (byte)'2', (byte)'3' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToLower - 境界値：単一文字（大文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSpan_SingleUppercaseChar_ConvertsToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'M' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'m' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToLower - 境界値：単一文字（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSpan_SingleLowercaseChar_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'x' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'x' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToLower - 境界値：ASCII 大文字の境界（A と Z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSpan_UppercaseBoundary_AandZ_ConvertsCorrectly()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'Y', (byte)'Z' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'a', (byte)'b', (byte)'y', (byte)'z' }, result.Span.ToArray());
        }

        #endregion

    }
}
