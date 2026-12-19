// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using System.Text.Unicode;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.LastIndexOfAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_LastIndexOfAnyTests
    {
        #region Helper Methods

        /// <summary>
        /// Creates a 3-segment Utf8StringSequence using Utf8StringBuilder.
        /// Utf8StringBuilder を使用して 3 セグメントの Utf8StringSequence を作成します。
        /// </summary>
        private static Utf8StringSequence CreateThreeSegmentSequence(byte[] segment1, byte[] segment2, byte[] segment3)
        {
            var builder = new Utf8StringBuilder();

            builder.Append(new Utf8StringMemory(segment1));
            builder.Append(new Utf8StringMemory(segment2));
            builder.Append(new Utf8StringMemory(segment3));

            return builder.AsStringSequence();
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringMemory self, SearchValues<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値が存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_MultipleValues_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'b', (byte)'d' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値（順序逆）が存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_MultipleValuesReversed_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'d', (byte)'b', (byte)'c' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一のバイト値を指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValue_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数のバイト値（順序逆）を指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_MultipleValuesReversed_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'d', (byte)'b', (byte)'c' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<char> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_MultipleChars_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'b', 'd' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の文字（順序逆）を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_MultipleCharsReversed_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'b', 'c' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }


        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Japanese_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Japanese_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc def あいう");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc def " は 8 バイト、"あ" は 3 バイトなので、"あ" の開始位置は 8
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Japanese_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " は 4 バイト、"あ" は 3 バイトなので、"あ" の開始位置は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が複数存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Japanese_Multiple_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'い', 'う' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "あ"=0-2, "い"=3-5, "う"=6-8, "え"=9-11, "お"=12-14
            // "う" の開始位置は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Japanese_BoundarySearch_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var memory = new Utf8StringMemory(input);
            // "い" は 3 バイト目から始まる（"abc " = 4 バイト + "あ" = 3 バイト = 7 バイト目）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'い', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" の開始位置は 7
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字（2 バイト）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Arabic_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("أبجده");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字（2 バイト）が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Arabic_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc def أ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc def " は 8 バイト（"abc"=3 + " "=1 + "def"=3 + " "=1）、"أ" は 2 バイトなので、"أ" の開始位置は 8
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字（2 バイト）が末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Arabic_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc أ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " は 4 バイト、"أ" は 2 バイトなので、"أ" の開始位置は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字（2 バイト）が複数存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Arabic_Multiple_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("أبجدهوز");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'ب', 'ج' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "أ"=0-1, "ب"=2-3, "ج"=4-5, "د"=6-7, "ه"=8-9, "و"=10-11, "ز"=12-13
            // "ج" の開始位置は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字（2 バイト）の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Arabic_BoundarySearch_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc أ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"أ" の開始位置は 4
            Assert.Equal(4, result);
        }


        /// <summary>
        /// LastIndexOfAny - Utf8StringMemory で日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Japanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'う', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }


        /// <summary>
        /// LastIndexOfAny - Utf8StringMemory でアラビア語文字（2 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Arabic_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc أ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"أ" = 2 バイト
            Assert.Equal(4, result);
        }


        /// <summary>
        /// LastIndexOfAny - 日本語文字が文字列のちょうど中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Japanese_ExactlyInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            // "abc " (4 バイト) + "あ" (3 バイト) + "def" (3 バイト) = 10 バイト
            var input = Encoding.UTF8.GetBytes("abc あ def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字が文字列のちょうど中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Arabic_ExactlyInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            // "abc" (3 バイト) + "أ" (2 バイト) + "def" (3 バイト) = 8 バイト
            var input = Encoding.UTF8.GetBytes("abcأdef");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Japanese_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }


        /// <summary>
        /// LastIndexOfAny - アラビア語文字が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Arabic_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }


        /// <summary>
        /// LastIndexOfAny - 空の文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_EmptyString_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の日本語文字の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_SingleJapaneseChar_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一のアラビア語文字の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_SingleArabicChar_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("أ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<Rune> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の Rune を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_MultipleRunes_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('b'), new Rune('d') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の Rune（順序逆）を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_MultipleRunesReversed_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('b'), new Rune('c') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Japanese_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Japanese_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイトなので、"あ" の開始位置は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Japanese_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイトなので、"あ" の開始位置は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Emoji4Byte_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Emoji4Byte_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイトなので、"😀" の開始位置は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Emoji4Byte_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイトなので、"😀" の開始位置は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字（2 バイト）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Arabic_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("أبجده");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('أ'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語文字（2 バイト）が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Arabic_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc أ");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('أ'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"أ" = 2 バイトなので、"أ" の開始位置は 4
            Assert.Equal(4, result);
        }


        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Emoji4Byte_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Emoji4Byte_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" は 3 バイト、"😀" は 4 バイトなので、"😀" の開始位置は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Emoji4Byte_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" は 3 バイト、"😀" は 4 バイトなので、"😀" の開始位置は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が複数存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Emoji4Byte_Multiple_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀abc😀def😀");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 1 番目の"😀"=0, "abc"=4-6, 2 番目の"😀"=7, "def"=11-13, 3 番目の"😀"=14
            Assert.Equal(14, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Emoji4Byte_BoundarySearch_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ab😀c");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "ab" = 2 バイト、"😀" の開始位置は 2
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringMemory で 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Emoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が文字列のちょうど中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Emoji4Byte_ExactlyInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            // "abc" (3 バイト) + "😀" (4 バイト) + "def" (3 バイト) = 10 バイト
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Emoji4Byte_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の 4 バイト絵文字の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_SingleEmoji4Byte_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }


        /// <summary>
        /// LastIndexOfAny - 英字、日本語、アラビア語、絵文字が混合した文字列
        /// </summary>
        [Fact]
        public void LastIndexOfAny_MixedCharacters_ReturnsLastMatch()
        {
            // Arrange
            // "abc" (3 バイト) + " " (1 バイト) + "あ" (3 バイト) + " " (1 バイト) + "def" (3 バイト) + "أ" (2 バイト) + "ghi" (3 バイト) + "😀" (4 バイト)
            var input = Encoding.UTF8.GetBytes("abc あ defأghi😀");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3, " " = 1, "あ" = 3, " " = 1, "def" = 3, "أ" = 2, "ghi" = 3, "😀" = 4
            // "😀" の開始位置は 3 + 1 + 3 + 1 + 3 + 2 + 3 = 16
            Assert.Equal(16, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の 4 バイト絵文字が混合した文字列
        /// </summary>
        [Fact]
        public void LastIndexOfAny_MultipleEmoji4Byte_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀abc😎def🎉");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune(0x1F60E), new Rune(0x1F389), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "😀" = 0, "abc" = 4-6, "😎" = 7, "def" = 11-13, "🎉" = 14
            Assert.Equal(14, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<Utf8StringMemory> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] 
            { 
                new Utf8StringMemory(new byte[] { (byte)'b' }), 
                new Utf8StringMemory(new byte[] { (byte)'x' }) 
            });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最後の出現は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：文字列長さが 1 の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptySearchValue_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Array.Empty<byte>()) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] 
            { 
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")), 
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringMemory self, Utf8SearchValues searchValues)

        /// <summary>
        /// LastIndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最後の出現は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：文字列長さが 1 の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }

        #endregion

    }
}
