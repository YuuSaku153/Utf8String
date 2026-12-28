// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.TrimEnd メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_TrimEndTests
    {
        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self)

        /// <summary>
        /// TrimEnd - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_EmptyMemory_ReturnsEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimEnd - 末尾に空白文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingSpaces_RemovesAllTrailingSpaces()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 32, 32 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾にタブ文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingTabs_RemovesAllTrailingTabs()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 9, 9 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾に改行文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingNewlines_RemovesAllTrailingNewlines()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 10, 13, 10 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾に複数の異なる空白文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingMixedWhitespace_RemovesAllTrailingWhitespace()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 9, 10, 13 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾に空白文字が存在しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_NoTrailingSpaces_ReturnsOriginalString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 空白文字のみで構成される文字列の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_OnlyWhitespace_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32, 9, 9, 10, 13 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimEnd - 単一の非空白文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SingleNonWhitespaceChar_ReturnsSameChar()
        {
            // Arrange
            var input = new byte[] { (byte)'A' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("A", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 単一の空白文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SingleWhitespaceChar_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimEnd - 境界値として 0 バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingZeroByte_NotRemovedAsWhitespace()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 0 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span.Slice(0, 5)));
            Assert.Equal(0, result.Span[5]);
        }

        /// <summary>
        /// TrimEnd - 境界値として 255 バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingByte255_NotRemovedAsWhitespace()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 255 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span.Slice(0, 5)));
            Assert.Equal(255, result.Span[5]);
        }

        /// <summary>
        /// TrimEnd - 日本語文字列の末尾に空白が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_JapaneseStringWithTrailingSpaces_RemovesTrailingSpaces()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは   ");
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("こんにちは", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾に連続した空白が存在する場合すべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ManyTrailingSpaces_RemovesAllOfThem()
        {
            // Arrange
            var input = new byte[] { (byte)'T', (byte)'e', (byte)'s', (byte)'t', 32, 32, 32, 32, 32, 32, 32, 32 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimEnd();

            // Assert
            Assert.Equal("Test", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self, Utf8StringMemory trimString)

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列と一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8StringMemoryArg_EndsWithTrimString_RemovesIt()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = memory.TrimEnd(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8StringMemoryArg_NotEndsWithTrimString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = memory.TrimEnd(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8StringMemoryArg_EmptyTrimString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.TrimEnd(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 文字列全体が trimString と一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8StringMemoryArg_EntireStringMatches_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = memory.TrimEnd(trimString);

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        #endregion

        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self, Utf8StringSpan trimString)

        /// <summary>
        /// TrimEnd - 末尾が指定されたスパンと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8StringSpanArg_EndsWithTrimSpan_RemovesIt()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var trimSpan = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = memory.TrimEnd(trimSpan);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定されたスパンと一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8StringSpanArg_NotEndsWithTrimSpan_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimSpan = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = memory.TrimEnd(trimSpan);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimEnd - 末尾が指定されたバイト配列のいずれかのバイトと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanByteArg_TrailingMatchingBytes_RemovesThem()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 9, 32, 9 };
            var memory = new Utf8StringMemory(input);
            var trimBytes = new byte[] { 32, 9 };

            // Act
            var result = memory.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定されたバイト配列と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanByteArg_NoMatchingTrailingBytes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X' };
            var memory = new Utf8StringMemory(input);
            var trimBytes = new byte[] { 32, 9 };

            // Act
            var result = memory.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("HelloX", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 空のバイト配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanByteArg_EmptyTrimBytes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 32 };
            var memory = new Utf8StringMemory(input);
            var trimBytes = Array.Empty<byte>();

            // Act
            var result = memory.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("Hello  ", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self, params ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimEnd - 末尾が指定された文字のいずれかと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanCharArg_TrailingMatchingChars_RemovesThem()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'!', (byte)'?', (byte)'!' };
            var memory = new Utf8StringMemory(input);
            var trimChars = new char[] { '!', '?' };

            // Act
            var result = memory.TrimEnd(trimChars);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された文字と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanCharArg_NoMatchingTrailingChars_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X' };
            var memory = new Utf8StringMemory(input);
            var trimChars = new char[] { '!', '?' };

            // Act
            var result = memory.TrimEnd(trimChars);

            // Assert
            Assert.Equal("HelloX", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self, params ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimEnd - 末尾が指定された Rune のいずれかと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanRuneArg_TrailingMatchingRunes_RemovesThem()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'-', (byte)'-', (byte)'-' };
            var memory = new Utf8StringMemory(input);
            var trimRunes = new Rune[] { new Rune('-') };

            // Act
            var result = memory.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された Rune と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanRuneArg_NoMatchingTrailingRunes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X' };
            var memory = new Utf8StringMemory(input);
            var trimRunes = new Rune[] { new Rune('-') };

            // Act
            var result = memory.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("HelloX", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列のいずれかで終わる場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryArg_TrailingMatchingString_RemovesIt()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列のいずれかで終わらない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryArg_NoMatchingTrailingString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'U', (byte)'n', (byte)'i', (byte)'v', (byte)'e', (byte)'r', (byte)'s', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("HelloUniverse", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 日本語文字列で末尾が指定された文字列で終わる場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryArg_JapaneseString_EndsWithMatchingString_RemovesIt()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("世界")) };

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("こんにちは", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 境界値として文字列全体が一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryArg_EntireStringMatches_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimEnd - 複数の文字列を指定し、末尾がそのいずれかでも終わらない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryArg_MultipleTrimStrings_EndsWithNone_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'G', (byte)'a', (byte)'l', (byte)'a', (byte)'x', (byte)'y' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }),
                new Utf8StringMemory(new byte[] { (byte)'U', (byte)'n', (byte)'i', (byte)'v', (byte)'e', (byte)'r', (byte)'s', (byte)'e' })
            };

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("HelloGalaxy", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 空の文字列配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryArg_EmptyTrimStrings_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("HelloWorld", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾が複数の文字列の繰り返しで終わる場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryArg_MultipleRepetitions_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimEnd(this Utf8StringMemory self, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimEnd - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_EmptyMemory_ReturnsEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 末尾に削除対象の文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_TrailingSpaces_RemovesAllTrailingSpaces()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 32, 32 };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾に削除対象の文字が存在しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_NoTrailingSpaces_ReturnsOriginalString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 末尾に複数の異なる削除対象文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_TrailingMultipleDifferentValues_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 9, 10, 13 };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ', '\t', '\n', '\r');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 文字列全体が削除対象の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_EntireStringMatches_RemovesAll()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32 };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 単一の非削除対象文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_SingleNonTargetChar_ReturnsSameChar()
        {
            // Arrange
            var input = new byte[] { (byte)'A' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal("A", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 単一の削除対象文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_SingleTargetChar_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32 };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 削除対象文字が中間にある場合（末尾にはない）
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_TargetCharInMiddle_NotRemoved()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello World", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 境界値：0 バイトのメモリの場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_ZeroLengthMemory_ReturnsZeroLength()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 日本語文字列の末尾を切り詰めする場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_JapaneseStringWithTrailingSpaces_RemovesSpaces()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは   ");
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal("こんにちは", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 削除対象文字列が複数バイトの場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_Utf8SearchValues_MultiByteTarget_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X', (byte)'X' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues('X');

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region 1つ目の検索値がターゲットより長くても2つ目がマッチする

        /// <summary>
        /// TrimEnd - 1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        [InlineData("abcdefgh", "")]
        public void TrimEnd_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            });

            // Act
            var result = memory.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        public void TrimEnd_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimChars = new char[] { 'あ', 'x' };

            // Act
            var result = memory.TrimEnd(trimChars);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        public void TrimEnd_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimRunes = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = memory.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - Utf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        [InlineData("abcdefgh", "")]
        public void TrimEnd_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimValues = new Utf8SearchValues([
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            ]);

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimEnd - Utf8StringMultiSpan由来のUtf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        public void TrimEnd_Utf8SearchValuesFromMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var multiSpan = new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            );
            var trimValues = new Utf8SearchValues(multiSpan);

            // Act
            var result = memory.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        #endregion

    }
}
