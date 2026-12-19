// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Globalization;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.LastIndexOfTests メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_LastIndexOfTests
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

        #region int LastIndexOf(this Utf8StringMemory self, byte value)

        /// <summary>
        /// LastIndexOf - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'z';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - 重複した検索値が存在する場合、最後のインデックスを返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_DuplicateValues_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf - 単一要素で一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_SingleElementMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - 単一要素で不一致の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_SingleElementNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - 境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            byte value = 0;

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - 境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - 境界値 255 が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Value255_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, char value)

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Char_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Char_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            char value = 'o';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result); // "hello world" の最後の 'o' はインデックス 7
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Char_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            char value = 'z';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で UTF-8 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Char_Utf8Char_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            char value = '世';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result); // "世" はバイトインデックス 15 から開始
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で日本語文字を検索する場合（複数出現）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Char_Japanese_MultipleOccurrences()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("日本日本日本");
            var memory = new Utf8StringMemory(input);
            char value = '本';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result); // 最後の「本」はバイトインデックス 15 から開始
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Char_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var memory = new Utf8StringMemory(input);
            char value = 'ع';

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result); // "ع" はバイトインデックス 17 から開始
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, Rune value)

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Rune_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Rune_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('o');

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Rune_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('z');

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で UTF-8 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Rune_Utf8Char_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('世');

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で日本語文字を検索する場合（複数出現）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Rune_Japanese_MultipleOccurrences()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("日本日本日本");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('本');

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Rune_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('ع');

            // Act
            var result = memory.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で 4 バイト絵文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Rune_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World");
            var memory = new Utf8StringMemory(input);
            var emoji = new Rune(0x1F600); // 😀 4 バイト絵文字

            // Act
            var result = memory.LastIndexOf(emoji);

            // Assert
            Assert.Equal(6, result); // 😀はバイトインデックス 6 から開始（4 バイト）
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のシーケンスを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_StringComparison_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(memory.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で大文字小文字を無視して検索する場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_StringComparison_OrdinalIgnoreCase_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のスパンを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_StringComparison_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = memory.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(memory.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = memory.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = memory.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = memory.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = memory.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空のシーケンスを検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(memory.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」の位置 (3 文字×3 バイト×2 + 3 文字×3 バイト = 21)
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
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
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(7, result); // 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                // InvariantCultureIgnoreCase では「HELLO hello HeLLo」の最後の「HeLLo」に一致する
                Assert.Equal(12, result); // 「HeLLo」の位置 (6+6 = 12 バイト)
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (CurrentCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CurrentCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result); // 「HeLLo」の位置 (6+6 = 12 バイト)
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCulture) で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_InvariantCulture_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello");
                var memory = new Utf8StringMemory(input);
                var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.InvariantCulture);

                // Assert
                // InvariantCulture では大文字小文字を区別するため一致しない
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 4 バイト絵文字を含む文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_4ByteEmoji_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("😀"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result); // 2 番目の😀の位置
            Assert.Equal(4, matchLength); // 😀は 4 バイト
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空のスパンを検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(memory.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
            Assert.Equal(15, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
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
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(7, result); // 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in span, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (CurrentCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CurrentCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in span, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCulture) で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_InvariantCulture_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello");
                var memory = new Utf8StringMemory(input);
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in span, out matchLength, StringComparison.InvariantCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 4 バイト絵文字を含む文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_4ByteEmoji_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("😀"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var span = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory self, Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空のメモリを検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(memory.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
            Assert.Equal(15, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あİbcİdef"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(7, result); // 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (CurrentCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CurrentCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var memory = new Utf8StringMemory(input);
                var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result);
                Assert.Equal(5, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCulture) で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_InvariantCulture_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello");
                var memory = new Utf8StringMemory(input);
                var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
                int matchLength;

                // Act
                var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.InvariantCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 4 バイト絵文字を含む文字列で一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_4ByteEmoji_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_EmptySequence_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("", "", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(memory.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で正常に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_ValidMatch_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("hel", "lo", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("xyz", "", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello HELLO hello");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("hel", "lo", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で複数回出現する場合、最後の出現を返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_MultipleOccurrences_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("a", "", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result); // 最後の "a" の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で完全一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_FullMatch_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("hel", "lo", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_MatchAtStart_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("hel", "lo", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_MatchAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("wor", "ld", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のソースを検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_EmptySource_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("hello", "", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で日本語の大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_Japanese_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは HELLO 世界 HELLO");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("hel", "lo", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(29, result); // 最後の "HELLO" の位置（バイトインデックス）
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で境界値（1 バイト文字）を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_SingleByteChar_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("c", "", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で IgnoreSymbols オプションを使用して記号を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_OutMatchLength_CompareInfo_CompareOptions_IgnoreSymbols_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello-world hello_world");
            var memory = new Utf8StringMemory(input);
            var sequence = CreateThreeSegmentSequence("hello", "world", "");
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreSymbols;

            // Act
            var result = memory.LastIndexOf(in sequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello_world" の位置
            Assert.Equal(11, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_EmptySpan_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(memory.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で正常に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_ValidMatch_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello HELLO hello");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で複数回出現する場合、最後の出現を返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_MultipleOccurrences_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result); // 最後の "a" の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で完全一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_FullMatch_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_MatchAtStart_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_MatchAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のソースを検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_EmptySource_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語の大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_Japanese_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは HELLO 世界 HELLO");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(29, result); // 最後の "HELLO" の位置（バイトインデックス）
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で境界値（1 バイト文字）を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_SingleByteChar_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("c"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で IgnoreWidth オプションを使用して幅を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSpan_OutMatchLength_CompareInfo_CompareOptions_IgnoreWidth_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            // 全角文字「abc」を検索（半角「abc」と幅を無視して一致）
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreWidth;

            // Act
            var result = memory.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringMemory source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_EmptyMemory_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(memory.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で正常に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_ValidMatch_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello HELLO hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result); // 最後の "hello" の位置
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で複数回出現する場合、最後の出現を返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_MultipleOccurrences_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result); // 最後の "a" の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で完全一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_FullMatch_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_MatchAtStart_ReturnsZeroIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_MatchAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のソースを検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_EmptySource_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で日本語の大文字小文字を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_Japanese_IgnoreCase_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは HELLO 世界 HELLO");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(29, result); // 最後の "HELLO" の位置（バイトインデックス）
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で境界値（1 バイト文字）を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_SingleByteChar_Match_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("c"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.Ordinal;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_OutMatchLength_CompareInfo_CompareOptions_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = memory.LastIndexOf(in searchMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        #endregion

    }
}
