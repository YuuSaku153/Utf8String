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
    public class AsciiToLowerTests_Utf8StringSequenceExpansions
    {
        #region Utf8StringSequence AsciiToLower(this Utf8StringSequence self)

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_EmptySequence_ReturnsEmpty()
        {
            // Arrange
            var sequence = new Utf8StringSequence(ReadOnlySequence<byte>.Empty);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            Assert.Empty(result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 大文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_UppercaseOnly_ConvertsToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'S', (byte)'E', (byte)'Q', (byte)'U', (byte)'E', (byte)'N', (byte)'C', (byte)'E' };
            var sequence = new Utf8StringSequence(input);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'s', (byte)'e', (byte)'q', (byte)'u', (byte)'e', (byte)'n', (byte)'c', (byte)'e' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 小文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_LowercaseOnly_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'l', (byte)'o', (byte)'w', (byte)'e', (byte)'r' };
            var sequence = new Utf8StringSequence(input);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'l', (byte)'o', (byte)'w', (byte)'e', (byte)'r' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 混合文字を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_MixedCase_ConvertsUppercaseToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'M', (byte)'i', (byte)'X', (byte)'e', (byte)'D' };
            var sequence = new Utf8StringSequence(input);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'m', (byte)'i', (byte)'x', (byte)'e', (byte)'d' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 境界値：単一文字（大文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_SingleUppercaseChar_ConvertsToLowercase()
        {
            // Arrange
            var input = new byte[] { (byte)'P' };
            var sequence = new Utf8StringSequence(input);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'p' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 境界値：単一文字（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_SingleLowercaseChar_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'q' };
            var sequence = new Utf8StringSequence(input);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'q' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 境界値：ASCII 大文字の境界（A と Z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_UppercaseBoundary_AandZ_ConvertsCorrectly()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'Z' };
            var sequence = new Utf8StringSequence(input);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            Assert.Equal(new byte[] { (byte)'a', (byte)'z' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToLower - 複数のセグメントを持つシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToLower_Utf8StringSequence_MultipleSegments_ConvertsCorrectly()
        {
            // Arrange
            var segment1 = new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' };
            var segment2 = new byte[] { (byte)' ', (byte)'W', (byte)'O', (byte)'R', (byte)'L', (byte)'D' };

            var startSegment = new Utf8StringSequenceSegment(segment1);
            var endSegment = startSegment.Append(new Utf8StringMemory(segment2));
            var sequence = new Utf8StringSequence(startSegment, 0, endSegment, endSegment.StringMemory.Length);

            // Act
            var result = sequence.AsciiToLower();

            // Assert
            var expected = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)' ', (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            Assert.Equal(expected, result.ToArray());
        }

        #endregion

    }
}
