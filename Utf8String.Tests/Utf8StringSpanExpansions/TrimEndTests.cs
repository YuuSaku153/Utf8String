// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.TrimEnd メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_TrimEndTests
    {
        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self)

        /// <summary>
        /// TrimEnd - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_EmptySpan_ReturnsEmpty()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = span.TrimEnd();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 末尾に空白文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_TrailingSpaces_RemovesAllTrailingSpaces()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 32, 32 };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾に空白文字が存在しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_NoTrailingSpaces_ReturnsOriginalString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimEnd();

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 空白文字のみで構成される文字列の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_OnlyWhitespace_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32, 9, 9, 10, 13 };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimEnd();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 単一の非空白文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_SingleNonWhitespaceChar_ReturnsSameChar()
        {
            // Arrange
            var input = new byte[] { (byte)'A' };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimEnd();

            // Assert
            Assert.Equal("A", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 単一の空白文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_SingleWhitespaceChar_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32 };
            var span = new Utf8StringSpan(input);

            // Act
            var result = span.TrimEnd();

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self, Utf8StringMemory trimString)

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列と一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8StringMemoryArg_EndsWithTrimString_RemovesIt()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = span.TrimEnd(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8StringMemoryArg_NotEndsWithTrimString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimString = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = span.TrimEnd(trimString);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self, Utf8StringSpan trimString)

        /// <summary>
        /// TrimEnd - 末尾が指定されたスパンと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8StringSpanArg_EndsWithTrimSpan_RemovesIt()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var trimSpan = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = span.TrimEnd(trimSpan);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定されたスパンと一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8StringSpanArg_NotEndsWithTrimSpan_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimSpan = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = span.TrimEnd(trimSpan);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimEnd - 末尾が指定されたバイト配列のいずれかのバイトと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanByteArg_TrailingMatchingBytes_RemovesThem()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 9, 32, 9 };
            var span = new Utf8StringSpan(input);
            var trimBytes = new byte[] { 32, 9 };

            // Act
            var result = span.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定されたバイト配列と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanByteArg_NoMatchingTrailingBytes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X' };
            var span = new Utf8StringSpan(input);
            var trimBytes = new byte[] { 32, 9 };

            // Act
            var result = span.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("HelloX", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self, params ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimEnd - 末尾が指定された文字のいずれかと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanCharArg_TrailingMatchingChars_RemovesThem()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'!', (byte)'?', (byte)'!' };
            var span = new Utf8StringSpan(input);
            var trimChars = new char[] { '!', '?' };

            // Act
            var result = span.TrimEnd(trimChars);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された文字と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanCharArg_NoMatchingTrailingChars_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X' };
            var span = new Utf8StringSpan(input);
            var trimChars = new char[] { '!', '?' };

            // Act
            var result = span.TrimEnd(trimChars);

            // Assert
            Assert.Equal("HelloX", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self, params ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimEnd - 末尾が指定された Rune のいずれかと一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanRuneArg_TrailingMatchingRunes_RemovesThem()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'-', (byte)'-', (byte)'-' };
            var span = new Utf8StringSpan(input);
            var trimRunes = new Rune[] { new Rune('-') };

            // Act
            var result = span.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された Rune と一致しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanRuneArg_NoMatchingTrailingRunes_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X' };
            var span = new Utf8StringSpan(input);
            var trimRunes = new Rune[] { new Rune('-') };

            // Act
            var result = span.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("HelloX", Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列のいずれかで終わる場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryArg_TrailingMatchingString_RemovesIt()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = span.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾が指定された文字列のいずれかで終わらない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryArg_NoMatchingTrailingString_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'U', (byte)'n', (byte)'i', (byte)'v', (byte)'e', (byte)'r', (byte)'s', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = span.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("HelloUniverse", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 複数の文字列を指定し、末尾がそのいずれかでも終わらない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryArg_MultipleTrimStrings_EndsWithNone_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'G', (byte)'a', (byte)'l', (byte)'a', (byte)'x', (byte)'y' };
            var span = new Utf8StringSpan(input);
            var trimStrings = new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }),
                new Utf8StringMemory(new byte[] { (byte)'U', (byte)'n', (byte)'i', (byte)'v', (byte)'e', (byte)'r', (byte)'s', (byte)'e' })
            };

            // Act
            var result = span.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("HelloGalaxy", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 空の文字列配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryArg_EmptyTrimStrings_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = span.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("HelloWorld", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾が複数の文字列の繰り返しで終わる場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryArg_MultipleRepetitions_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = span.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 境界値として文字列全体が一致する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanUtf8StringMemoryArg_EntireStringMatches_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var trimStrings = new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' }) };

            // Act
            var result = span.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Utf8StringSpan TrimEnd(this Utf8StringSpan self, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimEnd - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_EmptySpan_ReturnsEmpty()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 末尾に削除対象の文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_TrailingSpaces_RemovesAllTrailingSpaces()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 32, 32 };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾に削除対象の文字が存在しない場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_NoTrailingSpaces_ReturnsOriginalString()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 末尾に複数の異なる削除対象文字が存在する場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_TrailingMultipleDifferentValues_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, 9, 10, 13 };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ', '\t', '\n', '\r');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 文字列全体が削除対象の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_EntireStringMatches_RemovesAll()
        {
            // Arrange
            var input = new byte[] { 32, 32, 32 };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 単一の非削除対象文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_SingleNonTargetChar_ReturnsSameChar()
        {
            // Arrange
            var input = new byte[] { (byte)'A' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal("A", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 単一の削除対象文字の場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_SingleTargetChar_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { 32 };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 削除対象文字が中間にある場合（末尾にはない）
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_TargetCharInMiddle_NotRemoved()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32, (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello World", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 境界値：0 バイトのスパンの場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_ZeroLengthSpan_ReturnsZeroLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd - 日本語文字列の末尾を切り詰めする場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_JapaneseStringWithTrailingSpaces_RemovesSpaces()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは   ");
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues(' ');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal("こんにちは", Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 削除対象文字列が複数バイトの場合
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_MultiByteTarget_RemovesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'X', (byte)'X' };
            var span = new Utf8StringSpan(input);
            var trimValues = new Utf8SearchValues('X');

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.ToArray()));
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
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimStrings = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            });

            // Act
            var result = span.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimChars = new char[] { 'あ', 'x' };

            // Act
            var result = span.TrimEnd(trimChars);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        public void TrimEnd_Utf8StringSpan_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimRunes = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = span.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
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
        public void TrimEnd_Utf8StringSpan_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var trimValues = new Utf8SearchValues([
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            ]);

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        /// <summary>
        /// TrimEnd - Utf8StringMultiSpan由来のUtf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", "")]
        [InlineData("abx", "ab")]
        [InlineData("xx", "")]
        [InlineData("xab", "xab")]
        public void TrimEnd_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string target, string expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(target));
            var multiSpan = new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            );
            var trimValues = new Utf8SearchValues(multiSpan);

            // Act
            var result = span.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(result.ToArray()));
        }

        #endregion

    }
}
