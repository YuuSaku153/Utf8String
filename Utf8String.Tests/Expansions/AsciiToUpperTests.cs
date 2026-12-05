using System;
using System.Buffers;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.AsciiToUpper メソッドの単体テスト
    /// </summary>
    public class AsciiToUpperTests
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

        #region Utf8StringSequence AsciiToUpper(this Utf8StringSequence self)

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_EmptySequence_ReturnsEmpty()
        {
            // Arrange
            var sequence = new Utf8StringSequence(ReadOnlySequence<byte>.Empty);

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Empty(result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 小文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_LowercaseOnly_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 大文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_UppercaseOnly_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 混合文字を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_MixedCase_ConvertsLowercaseToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'L', (byte)'l', (byte)'O' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 数値と記号を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_NumbersAndSymbols_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 境界値：単一文字（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_SingleLowercaseChar_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 境界値：単一文字（大文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_SingleUppercaseChar_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'Z' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'Z' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 境界値：ASCII 小文字の範囲外（0-47）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_AsciiRangeBelowLowercase_NoChange()
        {
            // Arrange
            var input = new byte[] { 0, 32, 47 };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { 0, 32, 47 }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 境界値：ASCII 大文字の範囲外（91-127）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_AsciiRangeAboveUppercase_NoChange()
        {
            // Arrange
            var input = new byte[] { 91, 92, 93, 94, 95, 96, 127 };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { 91, 92, 93, 94, 95, 96, 127 }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 境界値：ASCII 小文字の境界（a, z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_AsciiLowercaseBoundary_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'z' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A', (byte)'Z' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 境界値：ASCII 大文字の境界（A, Z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_AsciiUppercaseBoundary_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'Z' };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A', (byte)'Z' }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 長い文字列（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSequence_LongLowercaseString_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] {
                (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e',
                (byte)'f', (byte)'g', (byte)'h', (byte)'i', (byte)'j'
            };
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(input));

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] {
                (byte)'A', (byte)'B', (byte)'C', (byte)'D', (byte)'E',
                (byte)'F', (byte)'G', (byte)'H', (byte)'I', (byte)'J'
            }, result.ToArray());
        }

        /// <summary>
        /// Utf8StringSequence.AsciiToUpper - 複数のセグメントを持つシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUppe_Utf8StringSequence_MultipleSegments_ConvertsCorrectly()
        {
            // Arrange
            var segment1 = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var segment2 = new byte[] { (byte)' ', (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };

            var startSegment = new Utf8StringSequenceSegment(segment1);
            var endSegment = startSegment.Append(new Utf8StringMemory(segment2));
            var sequence = new Utf8StringSequence(startSegment, 0, endSegment, endSegment.StringMemory.Length);

            // Act
            var result = sequence.AsciiToUpper();

            // Assert
            var expected = new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O', (byte)' ', (byte)'W', (byte)'O', (byte)'R', (byte)'L', (byte)'D' };
            Assert.Equal(expected, result.ToArray());
        }

        #endregion

        #region Utf8StringMemory AsciiToUpper(this Utf8StringSpan self)

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_EmptySpan_ReturnsEmpty()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Empty(result.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 小文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_LowercaseOnly_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 大文字のみを指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_UppercaseOnly_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 混合文字を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_MixedCase_ConvertsLowercaseToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'L', (byte)'l', (byte)'O' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'H', (byte)'E', (byte)'L', (byte)'L', (byte)'O' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 数値と記号を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_NumbersAndSymbols_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'1', (byte)'2', (byte)'3', (byte)'!', (byte)'@', (byte)'#' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 境界値：単一文字（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_SingleLowercaseChar_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 境界値：単一文字（大文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_SingleUppercaseChar_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'Z' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'Z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 境界値：ASCII 小文字の範囲外（0-47）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_AsciiRangeBelowLowercase_NoChange()
        {
            // Arrange
            var input = new byte[] { 0, 32, 47 };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { 0, 32, 47 }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 境界値：ASCII 大文字の範囲外（91-127）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_AsciiRangeAboveUppercase_NoChange()
        {
            // Arrange
            var input = new byte[] { 91, 92, 93, 94, 95, 96, 127 };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { 91, 92, 93, 94, 95, 96, 127 }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 境界値：ASCII 小文字の境界（a, z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_AsciiLowercaseBoundary_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'z' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A', (byte)'Z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 境界値：ASCII 大文字の境界（A, Z）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_AsciiUppercaseBoundary_NoChange()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'Z' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] { (byte)'A', (byte)'Z' }, result.Span.ToArray());
        }

        /// <summary>
        /// Utf8StringSpan.AsciiToUpper - 長い文字列（小文字）を指定した場合
        /// </summary>
        [Fact]
        public void AsciiToUpper_Utf8StringSpan_LongLowercaseString_ConvertsToUppercase()
        {
            // Arrange
            var input = new byte[] {
                (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e',
                (byte)'f', (byte)'g', (byte)'h', (byte)'i', (byte)'j'
            };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.AsciiToUpper();

            // Assert
            Assert.Equal(new byte[] {
                (byte)'A', (byte)'B', (byte)'C', (byte)'D', (byte)'E',
                (byte)'F', (byte)'G', (byte)'H', (byte)'I', (byte)'J'
            }, result.Span.ToArray());
        }

        #endregion

    }
}
