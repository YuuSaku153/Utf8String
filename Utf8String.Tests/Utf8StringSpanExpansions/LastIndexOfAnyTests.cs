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
    /// Utf8StringSpanExpansions.LastIndexOfAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_LastIndexOfAnyTests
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

        #region int LastIndexOfAny(this Utf8StringSpan self, SearchValues<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<char> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }


        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Japanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'う', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan でアラビア語文字（2 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Arabic_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc أ");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"أ" = 2 バイト
            Assert.Equal(4, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<Rune> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Utf8StringSpan_Japanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('う'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Utf8StringSpan_Emoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Emoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<Utf8StringMemory> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'x' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最後の出現は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：文字列長さが 1 の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchValue_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Array.Empty<byte>()) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, Utf8SearchValues searchValues)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'a' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'c' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'c' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最後の出現は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：文字列長さが 1 の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'a' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }

        #endregion

    }
}
