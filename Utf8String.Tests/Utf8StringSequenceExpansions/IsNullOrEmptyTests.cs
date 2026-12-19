// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.IsNullOrEmpty メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_IsNullOrEmptyTests
    {
        #region IsNullOrEmpty(this Utf8StringSequence self)

        /// <summary>
        /// IsNullOrEmpty - 空の Utf8StringSequence を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringSequence_Empty_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(ReadOnlySequence<byte>.Empty);

            // Act
            var result = sequence.IsNullOrEmpty();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrEmpty - 空でない Utf8StringSequence を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringSequence_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var sequence = new Utf8StringSequence(memory);

            // Act
            var result = sequence.IsNullOrEmpty();

            // Assert
            Assert.False(result);
        }

        #endregion

        #region IsNullOrEmpty(this Utf8StringSequence? self)

        /// <summary>
        /// IsNullOrEmpty - null の Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringSequenceNullable_Null_ReturnsTrue()
        {
            // Arrange
            Utf8StringSequence? sequence = null;

            // Act
            var result = sequence.IsNullOrEmpty();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrEmpty - 空の Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringSequenceNullable_Empty_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(ReadOnlySequence<byte>.Empty);

            // Act
            var result = sequence.IsNullOrEmpty();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrEmpty - 空でない Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrEmpty_Utf8StringSequenceNullable_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var sequence = new Utf8StringSequence(memory);

            // Act
            var result = sequence.IsNullOrEmpty();

            // Assert
            Assert.False(result);
        }

        #endregion

    }
}
