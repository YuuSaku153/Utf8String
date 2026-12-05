using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.IsNullOrEmpty メソッドの単体テスト
    /// </summary>
    public class IsNullOrEmptyTests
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
