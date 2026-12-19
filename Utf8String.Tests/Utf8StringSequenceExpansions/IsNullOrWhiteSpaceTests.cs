// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.IsNullOrWhiteSpace メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_IsNullOrWhiteSpaceTests
    {
        #region IsNullOrWhiteSpace(this Utf8StringSequence self)

        /// <summary>
        /// IsNullOrWhiteSpace - 空の Utf8StringSequence を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequence_Empty_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(ReadOnlySequence<byte>.Empty);

            // Act
            var result = sequence.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空白のみを含む Utf8StringSequence を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequence_OnlyWhiteSpace_ReturnsTrue()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)' ', (byte)'\t', (byte)'\n', (byte)'\r' });
            var sequence = new Utf8StringSequence(memory);

            // Act
            var result = sequence.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空でない Utf8StringSequence を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequence_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var sequence = new Utf8StringSequence(memory);

            // Act
            var result = sequence.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 文字と空白が混在する Utf8StringSequence を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequence_MixedContent_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)' ', (byte)'a', (byte)' ', (byte)'b', (byte)' ' });
            var sequence = new Utf8StringSequence(memory);

            // Act
            var result = sequence.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の空白文字を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequence_SingleSpaceChar_ReturnsTrue()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)' ' });
            var sequence = new Utf8StringSequence(memory);

            // Act
            var result = sequence.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の文字を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequence_SingleChar_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)'a' });
            var sequence = new Utf8StringSequence(memory);

            // Act
            var result = sequence.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        #endregion

        #region IsNullOrWhiteSpace(this Utf8StringSequence? self)

        /// <summary>
        /// IsNullOrWhiteSpace - null の Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequenceNullable_Null_ReturnsTrue()
        {
            // Arrange
            Utf8StringSequence? sequence = null;

            // Act
            var result = sequence.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空の Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequenceNullable_Empty_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(ReadOnlySequence<byte>.Empty);
            Utf8StringSequence? nullableSequence = sequence;

            // Act
            var result = nullableSequence.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空白のみを含む Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequenceNullable_OnlyWhiteSpace_ReturnsTrue()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)' ', (byte)'\t', (byte)'\n', (byte)'\r' });
            var sequence = new Utf8StringSequence(memory);
            Utf8StringSequence? nullableSequence = sequence;

            // Act
            var result = nullableSequence.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空でない Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequenceNullable_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var sequence = new Utf8StringSequence(memory);
            Utf8StringSequence? nullableSequence = sequence;

            // Act
            var result = nullableSequence.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 文字と空白が混在する Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequenceNullable_MixedContent_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)' ', (byte)'a', (byte)' ', (byte)'b', (byte)' ' });
            var sequence = new Utf8StringSequence(memory);
            Utf8StringSequence? nullableSequence = sequence;

            // Act
            var result = nullableSequence.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の空白文字を含む Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequenceNullable_SingleSpaceChar_ReturnsTrue()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)' ' });
            var sequence = new Utf8StringSequence(memory);
            Utf8StringSequence? nullableSequence = sequence;

            // Act
            var result = nullableSequence.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の文字を含む Utf8StringSequence? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringSequenceNullable_SingleChar_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(new byte[] { (byte)'a' });
            var sequence = new Utf8StringSequence(memory);
            Utf8StringSequence? nullableSequence = sequence;

            // Act
            var result = nullableSequence.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        #endregion

    }
}
