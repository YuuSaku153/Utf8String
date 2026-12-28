// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.TrimStart メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_TrimStartTests
    {
        #region Utf8StringSpan TrimStart(this Utf8StringSpan self)

        /// <summary>
        /// TrimStart - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_EmptySpan_ReturnsEmpty()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭に空白文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingSpaces_RemovesAllLeadingSpaces()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭にタブ文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingTabs_RemovesAllLeadingTabs()
        {
            // Arrange
            var input = new byte[] { 9, 9, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭に改行文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingNewlines_RemovesAllLeadingNewlines()
        {
            // Arrange
            var input = new byte[] { 10, 13, 10, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭に複数の異なる空白文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingMixedWhitespace_RemovesAllLeadingWhitespace()
        {
            // Arrange
            var input = new byte[] { 32, 9, 10, 13, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭に空白文字が存在しない場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_NoLeadingSpaces_ReturnsOriginalString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で空白文字のみで構成される文字列の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_OnlyWhitespace_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32, 9, 9, 10, 13 };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で単一の非空白文字の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_SingleNonWhitespaceChar_ReturnsSameChar()
        {
            // Arrange
            var input = new byte[] { (byte)'A' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal("A", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で単一の空白文字の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_SingleWhitespaceChar_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32 };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で境界値として 0 バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingZeroByte_NotRemovedAsWhitespace()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal(0, result.ToArray()[0]);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Slice(1).ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で境界値として 255 バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingByte255_NotRemovedAsWhitespace()
        {
            // Arrange
            var input = new byte[] { 255, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal(255, result.ToArray()[0]);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Slice(1).ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で中間に空白文字が存在する場合（先頭のみ削除される）
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_WhitespaceInMiddle_NotRemoved()
        {
            // Arrange
            var input = new byte[] { 32, 32, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimStart();

            // Assert
            Assert.Equal("Hello World", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, Utf8StringMemory trimString)

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8StringMemoryTrimString_LeadingMatch_RemovesString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' });

            // Act
            var result = span.TrimStart(trimString);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭不一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8StringMemoryTrimString_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'X', (byte)'Y' });

            // Act
            var result = span.TrimStart(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で空の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8StringMemoryTrimString_EmptyTrimString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimString = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = span.TrimStart(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で完全一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8StringMemoryTrimString_FullMatch_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = span.TrimStart(trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, Utf8StringSpan trimString)

        /// <summary>
        /// TrimStart - Utf8StringSpan で Utf8StringSpan 一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8StringSpanTrimString_LeadingMatch_RemovesString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimBytes = new byte[] { (byte)'H', (byte)'e' };
            var trimString = new Utf8StringSpan(trimBytes);

            // Act
            var result = span.TrimStart(trimString);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で Utf8StringSpan 不一致文字列を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8StringSpanTrimString_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimBytes = new byte[] { (byte)'X', (byte)'Y' };
            var trimString = new Utf8StringSpan(trimBytes);

            // Act
            var result = span.TrimStart(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimStart - Utf8StringSpan で複数の Utf8StringMemory のうち 1 つが一致した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryTrimStrings_OneMatch_RemovesMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(new byte[] { (byte)'X' }),
                new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' }),
                new Utf8StringMemory(new byte[] { (byte)'Y' })
            });

            // Act
            var result = span.TrimStart(trimStrings);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で複数の Utf8StringMemory のいずれも一致しない場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryTrimStrings_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(new byte[] { (byte)'X' }),
                new Utf8StringMemory(new byte[] { (byte)'Y' }),
                new Utf8StringMemory(new byte[] { (byte)'Z' })
            });

            // Act
            var result = span.TrimStart(trimStrings);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭一致バイト集合を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanByteTrimBytes_LeadingMatch_RemovesBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimBytes = new ReadOnlySpan<byte>(new byte[] { (byte)' ' });

            // Act
            var result = span.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で複数の先頭一致バイト集合を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanByteTrimBytes_LeadingMultipleBytes_RemovesBytes()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimBytes = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = span.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭不一致バイト集合を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanByteTrimBytes_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimBytes = new ReadOnlySpan<byte>(new byte[] { (byte)'X', (byte)'Y' });

            // Act
            var result = span.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭から全て削除対象バイトの場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanByteTrimBytes_AllMatch_RemovesAllBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)' ' };
            var span = new Utf8StringSpan(input);
            var trimBytes = new ReadOnlySpan<byte>(new byte[] { (byte)' ' });

            // Act
            var result = span.TrimStart(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, params ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭一致文字を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanCharTrimChars_LeadingMatch_RemovesChars()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimChars = new char[] { 'H', 'e' };

            // Act
            var result = span.TrimStart(trimChars);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭不一致文字を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanCharTrimChars_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimChars = new char[] { 'X', 'Y' };

            // Act
            var result = span.TrimStart(trimChars);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimStart - 空の Utf8StringSpan を Utf8SearchValues でトリムした場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_EmptySpan_ReturnsOriginal()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 先頭に削除対象のバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_LeadingMatch_RemovesAllLeadingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 先頭に複数の異なる削除対象バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_LeadingMultipleValues_RemovesAllMatchingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)'\t', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ]), new Utf8StringMemory([ (byte)'\t' ])]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 先頭に一致しないバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_NoLeadingMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 先頭から全て削除対象の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_AllMatch_RemovesAllBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)' ' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)' ' ])]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 多バイト文字（日本語）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_MultibyteJapanese_RemovesLeadingJapanese()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory(Encoding.UTF8.GetBytes("こ"))]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("んにちは世界", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 多バイト文字（絵文字）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_MultibyteEmoji_RemovesLeadingEmoji()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("😁😂", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで一致する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_SingleByteMatch_RemovesSingleByte()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)'A' ])]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("BC", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで不一致の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_SingleByteNoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues([new Utf8StringMemory([ (byte)'X' ])]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("ABC", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, Utf8SearchValues trimValues) - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// TrimStart - 空の Utf8StringSpan を Utf8SearchValues でトリムした場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_EmptySpan_ReturnsOriginal()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 先頭に削除対象のバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_LeadingMatch_RemovesAllLeadingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 先頭に複数の異なる削除対象バイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_LeadingMultipleValues_RemovesAllMatchingBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)'\t', (byte)' ', (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory([ (byte)' ' ]),
                new Utf8StringMemory([ (byte)'\t' ])
            ));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 先頭に一致しないバイトが存在する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_NoLeadingMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 先頭から全て削除対象の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_AllMatch_RemovesAllBytes()
        {
            // Arrange
            var input = new byte[] { (byte)' ', (byte)' ', (byte)' ' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)' ' ])));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart - 多バイト文字（日本語）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultibyteJapanese_RemovesLeadingJapanese()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("こ"))));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("んにちは世界", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 多バイト文字（絵文字）の先頭削除
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultibyteEmoji_RemovesLeadingEmoji()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("😁😂", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで一致する場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SingleByteMatch_RemovesSingleByte()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)'A' ])));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("BC", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 境界値：1 バイトのみで不一致の場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SingleByteNoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory([ (byte)'X' ])));

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal("ABC", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimStart(this Utf8StringSpan self, params ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭一致 Rune を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanRuneTrimRunes_LeadingMatch_RemovesRunes()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimRunes = new Rune[] { new Rune('H'), new Rune('e') };

            // Act
            var result = span.TrimStart(trimRunes);

            // Assert
            Assert.Equal("llo", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringSpan で先頭不一致 Rune を指定した場合
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanRuneTrimRunes_NoMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimRunes = new Rune[] { new Rune('X'), new Rune('Y') };

            // Act
            var result = span.TrimStart(trimRunes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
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
        public void TrimStart_Utf8StringSpan_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            });

            // Act
            var result = span.TrimStart(trimStrings);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("qx", "qx")]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimChars = new char[] { 'あ', 'x' };

            // Act
            var result = span.TrimStart(trimChars);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("qx", "qx")]
        public void TrimStart_Utf8StringSpan_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimRunes = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = span.TrimStart(trimRunes);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("ax", "ax")]
        public void TrimStart_Utf8StringSpan_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimValues = new Utf8SearchValues([
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            ]);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimStart - Utf8StringMultiSpan由来のUtf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("xabc", "abc")]
        [InlineData("xx", "")]
        [InlineData("ax", "ax")]
        public void TrimStart_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var multiSpan = new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            );
            var trimValues = new Utf8SearchValues(multiSpan);

            // Act
            var result = span.TrimStart(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

    }
}
