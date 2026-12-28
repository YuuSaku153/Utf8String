// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.TrimStart メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_TrimStartTests
    {
        #region Utf8StringMemory TrimStart(this Utf8StringMemory self)

        /// <summary>
        /// TrimStart - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_EmptyMemory_ReturnsEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 先頭に空白文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingSpaces_RemovesAllLeadingSpaces()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭にタブ文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingTabs_RemovesAllLeadingTabs()
        {
            // Arrange
            var input = new byte[] { 9, 9, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭に改行文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingNewlines_RemovesAllLeadingNewlines()
        {
            // Arrange
            var input = new byte[] { 10, 13, 10, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭に複数の異なる空白文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingMixedWhitespace_RemovesAllLeadingWhitespace()
        {
            // Arrange
            var input = new byte[] { 32, 9, 10, 13, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭に空白文字が存在しない場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_NoLeadingSpaces_ReturnsOriginalString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 空白文字のみで構成される文字列の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_OnlyWhitespace_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32, 9, 9, 10, 13 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimStart - 単一の非空白文字の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_SingleNonWhitespaceChar_ReturnsSameChar()
        {
            // Arrange
            var input = new byte[] { (byte)'A' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal("A", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 単一の空白文字の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_SingleWhitespaceChar_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimStart - 境界値として 0 バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingZeroByte_NotRemovedAsWhitespace()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(0, result.Span[0]);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span.Slice(1)));
        }

        /// <summary>
        /// TrimStart - 境界値として 255 バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingByte255_NotRemovedAsWhitespace()
        {
            // Arrange
            var input = new byte[] { 255, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(255, result.Span[0]);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span.Slice(1)));
        }

        /// <summary>
        /// TrimStart - 中間に空白文字が存在する場合（先頭のみ削除される）
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_WhitespaceInMiddle_NotRemoved()
        {
            // Arrange
            var input = new byte[] { 32, 32, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal("Hello World", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 境界値として長さ 0 の文字列
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LengthZero_ReturnsEmpty()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimStart - 境界値として長さ 1 の空白文字列
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LengthOneWhitespace_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32 };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimStart - 境界値として長さ 1 の非空白文字列
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LengthOneNonWhitespace_ReturnsSame()
        {
            // Arrange
            var input = new byte[] { (byte)'A' };
            var memory = new Utf8StringMemory(input);

            // Act
            var result = memory.TrimStart();

            // Assert
            Assert.Equal(1, result.Span.Length);
            Assert.Equal((byte)'A', result.Span[0]);
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, Utf8StringMemory trimString)

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringMemoryTrimString_LeadingMatch_RemovesString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' });

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭不一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringMemoryTrimString_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'X', (byte)'Y' });

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で空の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringMemoryTrimString_EmptyTrimString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で完全一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringMemoryTrimString_FullMatch_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭の一部のみ一致した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringMemoryTrimString_PartialMatch_RemovesOnlyMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l' });

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal("lo", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で空の文字列に対して Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringMemoryTrimString_EmptyInput_ReturnsEmpty()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, Utf8StringSpan trimString)

        /// <summary>
        /// TrimStart - Utf8StringMemory で Utf8StringSpan 一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringSpanTrimString_LeadingMatch_RemovesString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimBytes = new byte[] { (byte)'H', (byte)'e' };
            var trimString = new Utf8StringSpan(trimBytes);

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で Utf8StringSpan 不一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8StringSpanTrimString_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimBytes = new byte[] { (byte)'X', (byte)'Y' };
            var trimString = new Utf8StringSpan(trimBytes);

            // Act
            var result = memory.TrimStart(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimStart - Utf8StringMemory で複数の Utf8StringMemory のうち 1 つが一致した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryTrimStrings_OneMatch_RemovesMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(new byte[] { (byte)'X' }),
                new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' }),
                new Utf8StringMemory(new byte[] { (byte)'Y' })
            });

            // Act
            var result = memory.TrimStart(trimStrings);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で複数の Utf8StringMemory のいずれも一致しない場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryTrimStrings_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(new byte[] { (byte)'X' }),
                new Utf8StringMemory(new byte[] { (byte)'Y' }),
                new Utf8StringMemory(new byte[] { (byte)'Z' })
            });

            // Act
            var result = memory.TrimStart(trimStrings);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で空の配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryTrimStrings_EmptyArray_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = ReadOnlySpan<Utf8StringMemory>.Empty;

            // Act
            var result = memory.TrimStart(trimStrings);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭が連続して一致する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanUtf8StringMemoryTrimStrings_ContinuousMatch_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' }),
                new Utf8StringMemory(new byte[] { (byte)'l', (byte)'l' })
            });

            // Act
            var result = memory.TrimStart(trimStrings);

            // Assert
            Assert.Equal("o", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭一致バイト列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanByteTrimBytes_LeadingMatch_RemovesBytes()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimBytes = new byte[] { (byte)'H', (byte)'e' };

            // Act
            var result = memory.TrimStart(trimBytes);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭不一致バイト列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanByteTrimBytes_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimBytes = new byte[] { (byte)'X', (byte)'Y' };

            // Act
            var result = memory.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で空のバイト列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanByteTrimBytes_EmptyTrimBytes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimBytes = Array.Empty<byte>();

            // Act
            var result = memory.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で完全一致バイト列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanByteTrimBytes_FullMatch_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimBytes = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };

            // Act
            var result = memory.TrimStart(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimStart - Utf8StringSequence で先頭一致バイト列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSequence_ReadOnlySpanByteTrimBytes_LeadingMatch_RemovesBytes()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var trimBytes = new byte[] { (byte)'H', (byte)'e' };

            // Act
            var result = sequence.TrimStart(trimBytes);

            // Assert
            Assert.Equal("llo", result.ToString());
        }

        /// <summary>
        /// TrimStart - Utf8StringSequence で先頭不一致バイト列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSequence_ReadOnlySpanByteTrimBytes_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var trimBytes = new byte[] { (byte)'X', (byte)'Y' };

            // Act
            var result = sequence.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimStart - Utf8StringSequence で空のバイト列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSequence_ReadOnlySpanByteTrimBytes_EmptyTrimBytes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var trimBytes = Array.Empty<byte>();

            // Act
            var result = sequence.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, params ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭一致文字を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanCharTrimChars_LeadingMatch_RemovesChars()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimChars = new char[] { 'H', 'e' };

            // Act
            var result = memory.TrimStart(trimChars);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭不一致文字を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanCharTrimChars_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimChars = new char[] { 'X', 'Y' };

            // Act
            var result = memory.TrimStart(trimChars);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で空の文字配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanCharTrimChars_EmptyTrimChars_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimChars = Array.Empty<char>();

            // Act
            var result = memory.TrimStart(trimChars);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で複数の文字のいずれかが先頭にある場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanCharTrimChars_MultipleChars_RemovesAnyMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimChars = new char[] { 'H', 'X', 'Y' };

            // Act
            var result = memory.TrimStart(trimChars);

            // Assert
            Assert.Equal("ello", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, params ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭一致 Rune を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanRuneTrimRunes_LeadingMatch_RemovesRunes()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimRunes = new Rune[] { new Rune('H'), new Rune('e') };

            // Act
            var result = memory.TrimStart(trimRunes);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で先頭不一致 Rune を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanRuneTrimRunes_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimRunes = new Rune[] { new Rune('X'), new Rune('Y') };

            // Act
            var result = memory.TrimStart(trimRunes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMemory で空の Rune 配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_ReadOnlySpanRuneTrimRunes_EmptyTrimRunes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimRunes = Array.Empty<Rune>();

            // Act
            var result = memory.TrimStart(trimRunes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimStart - 空の Utf8StringMemory を Utf8SearchValues でトリムした場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_EmptyMemory_ReturnsOriginal()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 先頭に削除対象のバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_LeadingMatch_RemovesAllLeadingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭に複数の異なる削除対象バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_LeadingMultipleValues_RemovesAllMatchingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)'\t', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ]), new Utf8StringMemory([ (byte)'\t' ])]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭に一致しないバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_NoLeadingMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭から全て削除対象の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_AllMatch_RemovesAllBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)' ' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 多バイト文字（日本語）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_MultibyteJapanese_RemovesLeadingJapanese()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory(Encoding.UTF8.GetBytes("こ"))]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("んにちは世界", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 多バイト文字（絵文字）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_MultibyteEmoji_RemovesLeadingEmoji()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("😁😂", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで一致する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_SingleByteMatch_RemovesSingleByte()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)'A' ])]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("BC", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで不一致の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValues_SingleByteNoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)'X' ])]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("ABC", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringMemory TrimStart(this Utf8StringMemory self, Utf8SearchValues trimValues) - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// TrimStart - 空の Utf8StringMemory を Utf8SearchValues でトリムした場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_EmptyMemory_ReturnsOriginal()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 先頭に削除対象のバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_LeadingMatch_RemovesAllLeadingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭に複数の異なる削除対象バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_LeadingMultipleValues_RemovesAllMatchingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)'\t', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory([ (byte)' ' ]),
                new Utf8StringMemory([ (byte)'\t' ])
            ));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭に一致しないバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_NoLeadingMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 先頭から全て削除対象の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_AllMatch_RemovesAllBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)' ' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 多バイト文字（日本語）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_MultibyteJapanese_RemovesLeadingJapanese()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("こ"))));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("んにちは世界", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 多バイト文字（絵文字）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_MultibyteEmoji_RemovesLeadingEmoji()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("😁😂", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで一致する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_SingleByteMatch_RemovesSingleByte()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)'A' ])));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("BC", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで不一致の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_SingleByteNoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var memory = new Utf8StringMemory(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)'X' ])));

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal("ABC", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region 1つ目の検索値がターゲットより長くても2つ目がマッチする

        /// <summary>
        /// TrimStart - 1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("ax", "ax")]
        [InlineData("abc", "abc")]
        public void TrimStart_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            });

            // Act
            var result = memory.TrimStart(trimStrings);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("qx", "qx")]
        public void TrimStart_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimChars = new char[] { 'あ', 'x' };

            // Act
            var result = memory.TrimStart(trimChars);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("qx", "qx")]
        public void TrimStart_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimRunes = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = memory.TrimStart(trimRunes);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("ax", "ax")]
        public void TrimStart_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var trimValues = new Utf8SearchValues([
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            ]);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimStart - Utf8StringMultiSpan由来のUtf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("ax", "ax")]
        public void TrimStart_Utf8SearchValuesFromMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(target));
            var multiSpan = new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            );
            var trimValues = new Utf8SearchValues(multiSpan);

            // Act
            var result = memory.TrimStart(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.Span));
        }

        #endregion

    }
}
