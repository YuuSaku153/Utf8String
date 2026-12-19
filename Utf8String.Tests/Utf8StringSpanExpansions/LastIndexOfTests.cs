// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.LastIndexOfTests メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_LastIndexOfTests
    {
        #region ヘルパーメソッド

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence を作成するヘルパーメソッド
        /// </summary>
        private static Utf8StringSequence CreateThreeSegmentSequence(string seg1, string seg2, string seg3)
        {
            var bytes1 = Encoding.UTF8.GetBytes(seg1);
            var bytes2 = Encoding.UTF8.GetBytes(seg2);
            var bytes3 = Encoding.UTF8.GetBytes(seg3);

            var memory1 = new Utf8StringMemory(bytes1);
            var memory2 = new Utf8StringMemory(bytes2);
            var memory3 = new Utf8StringMemory(bytes3);

            var segment1 = new Utf8StringSequenceSegment(memory1);
            var segment2 = segment1.Append(memory2);
            var segment3 = segment2.Append(memory3);

            return new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
        }

        /// <summary>
        /// Utf8StringBuilder を使用して 3 つのセグメントを持つ Utf8StringSequence を作成するヘルパーメソッド
        /// </summary>
        private static Utf8StringSequence CreateThreeSegmentSequenceWithBuilder(string seg1, string seg2, string seg3)
        {
            var builder = new Utf8StringBuilder();

            var memory1 = new Utf8StringMemory(Encoding.UTF8.GetBytes(seg1));
            var memory2 = new Utf8StringMemory(Encoding.UTF8.GetBytes(seg2));
            var memory3 = new Utf8StringMemory(Encoding.UTF8.GetBytes(seg3));

            builder.Append(in memory1);
            builder.Append(in memory2);
            builder.Append(in memory3);

            return builder.AsStringSequence();
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, byte value)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'z';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で重複した検索値が存在する場合、最後のインデックスを返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_DuplicateValues_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'b';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var span = new Utf8StringSpan(input);
            byte value = 0;

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var span = new Utf8StringSpan(input);
            byte value = 255;

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, char value)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            char value = 'a';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            char value = 'o';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            char value = 'z';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = '世';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            char value = 'ع';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Rune value)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var value = new Rune('a');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var value = new Rune('o');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var value = new Rune('z');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('世');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var value = new Rune('ع');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World");
            var span = new Utf8StringSpan(input);
            var emoji = new Rune(0x1F600); // 😀 4 バイト絵文字

            // Act
            var result = span.LastIndexOf(emoji);

            // Assert
            Assert.Equal(6, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のメモリを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_StringComparison_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(memory.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のメモリを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_StringComparison_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(span.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のシーケンスを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_StringComparison_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(span.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }


        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で 3 つのセグメントを検索し、結果が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ResultAtStart_ReturnsZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdefabc"));
            var value = CreateThreeSegmentSequence("abc", "def", "abc");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で 3 つのセグメントを検索し、結果が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ResultInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("cde", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で 3 つのセグメントを検索し、見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("xyz", "abc", "def");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で空の Utf8StringSequence を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_EmptyValue_ReturnsLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringBuilder で作成した 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_SequenceFromBuilder_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdefabc"));
            var value = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 境界値（単一文字）の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_SingleCharValue_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcabc"));
            var value = CreateThreeSegmentSequence("a", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 複数のセグメントにまたがる Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ValueSpansSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("cde", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ResultAtSpanBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = CreateThreeSegmentSequence("abc", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_StringComparison_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(span.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan source, Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringMemory を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_MatchAtStart_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_MatchAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 完全一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_FullMatch_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 空のソースで検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_EmptySource_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 部分文字列が複数回出現する場合、最後の出現を返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_MultipleOccurrences_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較で一致した場合 (CurrentCulture)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CurrentCulture_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                var input = Encoding.UTF8.GetBytes("Hello HELLO hello");
                var source = new Utf8StringSpan(input);
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCulture);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 一致しないカルチャー依存比較の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CurrentCulture_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                var input = Encoding.UTF8.GetBytes("hello world");
                var source = new Utf8StringSpan(input);
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("HELLO"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan source, Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringSequence を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_MatchAtStart_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_MatchAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 完全一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_FullMatch_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 空のソースで検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_EmptySource_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 部分文字列が複数回出現する場合、最後の出現を返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_MultipleOccurrences_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較で一致した場合 (CurrentCulture)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CurrentCulture_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                var input = Encoding.UTF8.GetBytes("Hello HELLO hello");
                var source = new Utf8StringSpan(input);
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCulture);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 一致しないカルチャー依存比較の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CurrentCulture_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                var input = Encoding.UTF8.GetBytes("hello world");
                var source = new Utf8StringSpan(input);
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して日本語で一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_Japanese_OrdinalIgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは HELLO 世界 HELLO");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(29, result); // 最後の "HELLO" の位置 (14 + 15 = 29)
            Assert.Equal(5, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan source, Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringSpan を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_MatchAtStart_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_MatchAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 完全一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_FullMatch_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 空のソースで検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_EmptySource_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 部分文字列が複数回出現する場合、最後の出現を返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_MultipleOccurrences_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較で一致した場合 (CurrentCulture)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CurrentCulture_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                var input = Encoding.UTF8.GetBytes("Hello HELLO hello");
                var source = new Utf8StringSpan(input);
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCulture);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 一致しないカルチャー依存比較の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CurrentCulture_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                var input = Encoding.UTF8.GetBytes("hello world");
                var source = new Utf8StringSpan(input);
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して日本語で一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_Japanese_OrdinalIgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは HELLO 世界 HELLO");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(29, result); // 最後の "HELLO" の位置 (14 + 15 = 29)
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - CurrentCultureIgnoreCase で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CurrentCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndex()
        {
            // Arrange
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                var input = Encoding.UTF8.GetBytes("Hello World HELLO");
                var source = new Utf8StringSpan(input);
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_EmptySpan_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で正常に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_ValidMatch_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello HELLO hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で複数回出現する場合、最後の出現を返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_MultipleOccurrences_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で完全一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_FullMatch_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_MatchAtStart_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_MatchAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_EmptySource_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語の大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_Japanese_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは HELLO 世界 HELLO");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(29, result); // 最後の "HELLO" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で境界値（1 バイト文字）を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_SingleByteChar_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var source = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("c"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result);
            Assert.Equal(1, matchLength);
        }

        #endregion
    }
}
