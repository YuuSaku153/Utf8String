// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.Trim メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_TrimTests
    {
        #region Utf8StringSequence Trim(this Utf8StringSequence self)

        /// <summary>
        /// Trim - Utf8StringSequence で空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_EmptyString_ReturnsEmpty()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>(), 0, 0);

            // Act
            var result = sequence.Trim();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim - Utf8StringSequence で空白のみを含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_OnlyWhiteSpaces_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32, 32, 9, 10 };
            var sequence = new Utf8StringSequence(input, 0, input.Length);

            // Act
            var result = sequence.Trim();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭に空白を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_LeadingWhiteSpaces_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { 32, 32, (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);

            // Act
            var result = sequence.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で末尾に空白を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_TrailingWhiteSpaces_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 32 };
            var sequence = new Utf8StringSequence(input, 0, input.Length);

            // Act
            var result = sequence.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭と末尾に空白を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_LeadingAndTrailingWhiteSpaces_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { 32, (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32 };
            var sequence = new Utf8StringSequence(input, 0, input.Length);

            // Act
            var result = sequence.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で空白を含まない文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_NoWhiteSpaces_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);

            // Act
            var result = sequence.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        #endregion

        #region Utf8StringSequence Trim(this Utf8StringSequence self, Utf8StringSpan trimString)

        /// <summary>
        /// Trim - Utf8StringSequence で Utf8StringSpan 引数空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8StringSpanArg_EmptyTrimString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimString = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = sequence.Trim(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で Utf8StringSpan 引数先頭を削除する文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8StringSpanArg_LeadingTrimString_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimString = new Utf8StringSpan(new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = sequence.Trim(trimString);

            // Assert
            Assert.Equal(" world", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で Utf8StringSpan 引数末尾を削除する文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8StringSpanArg_TrailingTrimString_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimString = new Utf8StringSpan(new byte[] { (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = sequence.Trim(trimString);

            // Assert
            Assert.Equal("hello ", result.ToString());
        }

        #endregion

        #region Utf8StringSequence Trim(this Utf8StringSequence self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// Trim - Utf8StringSequence で空の配列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanUtf8StringMemoryArg_EmptyArray_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = sequence.Trim(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭を削除する複数文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanUtf8StringMemoryArg_LeadingTrimStrings_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimStrings = new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' })
            };

            // Act
            var result = sequence.Trim(trimStrings);

            // Assert
            Assert.Equal(" world", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で末尾を削除する複数文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanUtf8StringMemoryArg_TrailingTrimStrings_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimStrings = new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' })
            };

            // Act
            var result = sequence.Trim(trimStrings);

            // Assert
            Assert.Equal("hello ", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭と末尾を削除する複数文字列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanUtf8StringMemoryArg_LeadingAndTrailingTrimStrings_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimStrings = new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' }),
                new Utf8StringMemory(new byte[] { (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' })
            };

            // Act
            var result = sequence.Trim(trimStrings);

            // Assert
            Assert.Equal(" ", result.ToString());
        }

        #endregion

        #region Utf8StringSequence Trim(this Utf8StringSequence self, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// Trim - Utf8StringSequence で空のバイト配列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanByteArg_EmptyBytes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimBytes = Array.Empty<byte>();

            // Act
            var result = sequence.Trim(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭を削除するバイト値を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanByteArg_LeadingBytes_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimBytes = new byte[] {  (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'h' };

            // Act
            var result = sequence.Trim(trimBytes);

            // Assert
            Assert.Equal(" world", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で末尾を削除するバイト値を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanByteArg_TrailingBytes_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimBytes = new byte[] { (byte)'o', (byte)'r', (byte)'l', (byte)'d', (byte)'w' };

            // Act
            var result = sequence.Trim(trimBytes);

            // Assert
            Assert.Equal("hello ", result.ToString());
        }

        #endregion

        #region Utf8StringSequence Trim(this Utf8StringSequence self, params ReadOnlySpan<char> trimChars)

        /// <summary>
        /// Trim - Utf8StringSequence で空の文字配列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanCharArg_EmptyChars_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimChars = Array.Empty<char>();

            // Act
            var result = sequence.Trim(trimChars);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭を削除する文字を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanCharArg_LeadingChars_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimChars = new char[] { 'e', 'l', 'h' };

            // Act
            var result = sequence.Trim(trimChars);

            // Assert
            Assert.Equal("o world", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で末尾を削除する文字を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanCharArg_TrailingChars_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimChars = new char[] { 'o', 'r', 'l', 'd', 'w' };

            // Act
            var result = sequence.Trim(trimChars);

            // Assert
            Assert.Equal("hello ", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭と末尾を削除する文字を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanCharArg_LeadingAndTrailingChars_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimChars = new char[] { 'e', 'l', 'o', 'h' };

            // Act
            var result = sequence.Trim(trimChars);

            // Assert
            Assert.Equal(" world", result.ToString());
        }

        #endregion

        #region Utf8StringSequence Trim(this Utf8StringSequence self, params ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// Trim - Utf8StringSequence で空の Rune 配列を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanRuneArg_EmptyRunes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimRunes = Array.Empty<Rune>();

            // Act
            var result = sequence.Trim(trimRunes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭を削除する Rune を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanRuneArg_LeadingRunes_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimRunes = new Rune[] { new Rune('h'), new Rune('e'), new Rune('l') };

            // Act
            var result = sequence.Trim(trimRunes);

            // Assert
            Assert.Equal("o world", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で末尾を削除する Rune を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanRuneArg_TrailingRunes_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimRunes = new Rune[] { new Rune('o'), new Rune('r'), new Rune('l'), new Rune('d'), new Rune('w') };

            // Act
            var result = sequence.Trim(trimRunes);

            // Assert
            Assert.Equal("hello ", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭と末尾を削除する Rune を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_ReadOnlySpanRuneArg_LeadingAndTrailingRunes_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimRunes = new Rune[] { new Rune('e'), new Rune('l'), new Rune('o'), new Rune('h') };

            // Act
            var result = sequence.Trim(trimRunes);

            // Assert
            Assert.Equal(" world", result.ToString());
        }

        #endregion

        #region Utf8StringSequence Trim(this Utf8StringSequence self, Utf8SearchValues trimValues)

        /// <summary>
        /// Trim - Utf8StringSequence で空の文字列と Utf8SearchValues を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_EmptyString_ReturnsEmpty()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>(), 0, 0);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim - Utf8StringSequence で空白のみを含む文字列と Utf8SearchValues を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_OnlyWhiteSpaces_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32, 32, 9, 10 };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimValues = new Utf8SearchValues(' ', '\t', '\n');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭に指定文字を含む文字列と Utf8SearchValues を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_LeadingSpecifiedChars_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { 32, 32, (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で末尾に指定文字を含む文字列と Utf8SearchValues を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_TrailingSpecifiedChars_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 32 };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で先頭と末尾に指定文字を含む文字列と Utf8SearchValues を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_LeadingAndTrailingSpecifiedChars_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { 32, (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32 };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で指定文字を含まない文字列と Utf8SearchValues を指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_NoSpecifiedChars_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence で複数の文字を削除対象として指定した場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_MultipleCharsToRemove_ReturnsTrimmed()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 32, (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'z' };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimValues = new Utf8SearchValues('a', 'z', ' ');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim - Utf8StringSequence ですべての文字が削除対象の場合
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSequence_Utf8SearchValues_AllCharsAreTrimChars_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32 };
            var sequence = new Utf8StringSequence(input, 0, input.Length);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = sequence.Trim(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion

    }
}
