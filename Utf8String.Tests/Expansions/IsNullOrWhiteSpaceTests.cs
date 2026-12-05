using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.IsNullOrWhiteSpace メソッドの単体テスト
    /// </summary>
    public class IsNullOrWhiteSpaceTests
    {
        #region IsNullOrWhiteSpace(this Utf8StringMemory self)

        /// <summary>
        /// IsNullOrWhiteSpace - 空の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemory_Empty_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空白のみを含む Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemory_OnlyWhiteSpace_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)' ', (byte)'\t', (byte)'\n', (byte)'\r' });

            // Act
            var result = memory.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空でない Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemory_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = memory.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 文字と空白が混在する Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemory_MixedContent_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)' ', (byte)'a', (byte)' ', (byte)'b', (byte)' ' });

            // Act
            var result = memory.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の空白文字を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemory_SingleSpaceChar_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)' ' });

            // Act
            var result = memory.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の文字を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemory_SingleChar_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a' });

            // Act
            var result = memory.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        #endregion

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

        #region IsNullOrWhiteSpace(this Utf8StringMemory? self)

        /// <summary>
        /// IsNullOrWhiteSpace - null の Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemoryNullable_Null_ReturnsTrue()
        {
            // Arrange
            Utf8StringMemory? memory = null;

            // Act
            var result = memory.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空の Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemoryNullable_Empty_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            Utf8StringMemory? nullableMemory = memory;

            // Act
            var result = nullableMemory.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空白のみを含む Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemoryNullable_OnlyWhiteSpace_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)' ', (byte)'\t', (byte)'\n', (byte)'\r' });
            Utf8StringMemory? nullableMemory = memory;

            // Act
            var result = nullableMemory.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 空でない Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemoryNullable_NotEmpty_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            Utf8StringMemory? nullableMemory = memory;

            // Act
            var result = nullableMemory.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 文字と空白が混在する Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemoryNullable_MixedContent_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)' ', (byte)'a', (byte)' ', (byte)'b', (byte)' ' });
            Utf8StringMemory? nullableMemory = memory;

            // Act
            var result = nullableMemory.IsNullOrWhiteSpace();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の空白文字を含む Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemoryNullable_SingleSpaceChar_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)' ' });
            Utf8StringMemory? nullableMemory = memory;

            // Act
            var result = nullableMemory.IsNullOrWhiteSpace();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsNullOrWhiteSpace - 境界値：1 バイト目の文字を含む Utf8StringMemory? を指定した場合
        /// </summary>
        [Fact]
        public void IsNullOrWhiteSpace_Utf8StringMemoryNullable_SingleChar_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a' });
            Utf8StringMemory? nullableMemory = memory;

            // Act
            var result = nullableMemory.IsNullOrWhiteSpace();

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
