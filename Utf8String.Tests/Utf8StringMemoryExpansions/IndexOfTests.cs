// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.IndexOf メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_IndexOfTests
    {
        #region int IndexOf(this Utf8StringMemory self, byte value)

        /// <summary>
        /// IndexOf - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'z';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 重複した検索値が存在する場合、最初のインデックスを返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_DuplicateValues_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOf - 単一要素で一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_SingleElementMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一要素で不一致の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_SingleElementNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            byte value = 0;

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 境界値 255 が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Value255_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, char value)

        /// <summary>
        /// IndexOf - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 先頭に ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_AtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 中央に ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            char value = 'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 末尾に ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            char value = 'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - ASCII 文字が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            char value = 'z';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 重複した文字が存在する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_Duplicate_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'a', (byte)'c', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（ラテン付加記号）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_TwoByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("café");
            var memory = new Utf8StringMemory(input);
            char value = 'é'; // 2 バイト文字

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            char value = 'に'; // 3 バイト文字

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(6, result); // "こ" は 0-2 バイト、"ん" は 3-5 バイト、"に" は 6-8 バイト
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            char value = 'x';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var memory = new Utf8StringMemory(input);
            char value = '世';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）が末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_AtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            char value = '界';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_TwoByteArabic_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            char value = 'ر'; // 2 バイト文字

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result); // "م" は 0-1 バイト、"ر" は 2-3 バイト目
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_TwoByteArabic_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("عالم");
            var memory = new Utf8StringMemory(input);
            char value = 'ع';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_SingleChar_Matches()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリで一致しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_SingleChar_NotMatches_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            char value = 'b';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Rune value)

        /// <summary>
        /// IndexOf - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 先頭に ASCII 文字の Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_AtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 中央に ASCII 文字の Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('c');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 末尾に ASCII 文字の Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('c');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - ASCII 文字の Rune が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('z');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 重複した Rune が存在する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_Duplicate_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'a', (byte)'c', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（ラテン付加記号）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_TwoByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("café");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('é');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('に');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('x');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('世');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune が末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_AtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('界');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_TwoByteArabic_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('ر');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result); // "م" は 0-1 バイト、"ر" は 2-3 バイト目
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）の Rune が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_TwoByteArabic_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("عالم");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('ع');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀HelloWorld");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_AtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HelloWorld😀");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(10, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HelloWorld");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリで Rune が一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_SingleChar_Matches()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリで Rune が一致しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_SingleChar_NotMatches_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('b');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSequence を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSequence を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSequence を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = memory.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSpan を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSpan を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'x', (byte)'y' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSpan を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringMemory を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringMemory(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringMemory を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'x', (byte)'y' };
            var value = new Utf8StringMemory(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringMemory を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringMemory(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory source, Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のシーケンスを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あİbcİdef"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.IndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.IndexOf(in sequence, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory source, Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のスパンを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あİbcİdef"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.IndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.IndexOf(in span, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory source, Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のメモリを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あİbcİdef"));
                var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.IndexOf(in valueMemory, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringMemory(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int IndexOf(in this Utf8StringMemory source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringSequence で正常に一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_OrdinalMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で大文字小文字を区別しない一致（IgnoreCase）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_IgnoreCaseMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.IgnoreCase);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で空のソースを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で空の検索値の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_EmptyValue_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Array.Empty<byte>());
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で日本語文字の一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_JapaneseMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(15, result);
            Assert.Equal(6, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で境界値：ソースと検索値が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で特殊文字の一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_Options_SpecialCharsMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello\nWorld");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("\nWorld"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(5, result);
            Assert.Equal(6, matchLength);
        }

        #endregion

        #region int IndexOf(in this Utf8StringMemory source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringSpan で正常に一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_OrdinalMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で大文字小文字を区別しない一致（IgnoreCase）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_IgnoreCaseMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.IgnoreCase);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で空のソースを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で空の検索値の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_EmptyValue_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で日本語文字の一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_JapaneseMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(15, result);
            Assert.Equal(6, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で境界値：ソースと検索値が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で特殊文字の一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_SpecialCharsMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello\nWorld");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("\nWorld"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(5, result);
            Assert.Equal(6, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan でカルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_Options_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.InvariantCulture.LCID);
                int matchLength;

                // Act
                var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.IgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        #endregion

        #region int IndexOf(in this Utf8StringMemory source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringMemory で正常に一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_OrdinalMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で大文字小文字を区別しない一致（IgnoreCase）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_IgnoreCaseMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.IgnoreCase);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で空のソースを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で空の検索値の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_EmptyValue_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Array.Empty<byte>());
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で日本語文字の一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_JapaneseMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(15, result);
            Assert.Equal(6, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で境界値：ソースと検索値が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で特殊文字の一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_SpecialCharsMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello\nWorld");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("\nWorld"));
            var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.CurrentCulture.LCID);
            int matchLength;

            // Act
            var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(5, result);
            Assert.Equal(6, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory でカルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_Options_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                var compareInfo = CompareInfo.GetCompareInfo(CultureInfo.InvariantCulture.LCID);
                int matchLength;

                // Act
                var result = memory.IndexOf(in value, out matchLength, compareInfo, CompareOptions.IgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        #endregion
    }
}
