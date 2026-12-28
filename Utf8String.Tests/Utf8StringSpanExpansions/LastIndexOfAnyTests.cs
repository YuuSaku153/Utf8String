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


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、3 バイト文字がソース中に存在しない場合、1 バイト文字の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'a' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した 'あ' (3 バイト) は "xa" 中に存在しないため、'a' の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'x' は "abcあいう" 中に存在せず、'あ' はバイト位置 3 に出現する
            Assert.Equal(3, result);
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


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの Rune と 1 バイトの Rune を指定し、3 バイトの Rune がソース中に存在しない場合、1 バイトの Rune の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ThreeByteAndOneByteRune_ThreeByteRuneAbsent_ReturnsOneByteRuneIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('a') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した Rune('あ') (3 バイト) は "xa" 中に存在しないため、Rune('a') の位置 1 が返る
            Assert.Equal(1, result);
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


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }


        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が自身と同じ先頭バイトを後続に持つ場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_RepeatedFirstByteInValue_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("ll")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "hello" の 2 番目と 3 番目が 'l' だが、"ll" が一致するのは位置 2 のみ
            Assert.Equal(2, result);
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


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var span = new Utf8StringSpan(input);
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, Utf8SearchValues searchValues) - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'x' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            ));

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
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("う"))));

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
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))));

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
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            ));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var span = new Utf8StringSpan(input);
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("aba"))));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        #endregion

        #region int LastIndexOfAny(in this Utf8StringSpan source, Utf8StringMultiSpan searchValues)

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が末尾にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var span = ToSpan("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("de"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が先頭にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var span = ToSpan("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("xy"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("xxabcyy");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("qrs"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一の検索値が複数回出現する場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MultipleOccurrences_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("abcabcabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" は 0, 3, 6 に出現し、最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値のうち最も後ろの出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MultipleSearchValues_ReturnsLastPositionAcrossValues()
        {
            // Arrange
            var span = ToSpan("zzabzzcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("cd"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "ab" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 1 つだけの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var span = ToSpan("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ll"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MultiByteUtf8String_Found()
        {
            // Arrange
            var span = ToSpan("Hello 世界");
            var searchValues = new Utf8StringMultiSpan(ToSpan("世界"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "Hello " は 6 バイト
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：4 バイトの絵文字を含む検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_FourByteEmoji_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("😀😁🐰😂😃");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😁"), ToSpan("😂😃"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "😁" = 位置 4、"😂😃" = 位置 12 のうち最後は 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：ASCII と複数バイト文字が混在する検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MixedAsciiAndMultiByte_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("ab😀cd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😀"), ToSpan("cd"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "😀" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一の検索値を重複指定した場合に最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_DuplicateSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("abab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("ab"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：上限の 16 個の検索値を指定し最後の検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SixteenSearchValues_LastValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("hello Gx");
            var searchValues = new Utf8StringMultiSpan(
                ToSpan("0x"), ToSpan("1x"), ToSpan("2x"), ToSpan("3x"),
                ToSpan("4x"), ToSpan("5x"), ToSpan("6x"), ToSpan("7x"),
                ToSpan("8x"), ToSpan("Ax"), ToSpan("Bx"), ToSpan("Cx"),
                ToSpan("Dx"), ToSpan("Ex"), ToSpan("Fx"), ToSpan("Gx"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一位置に一致する長さの異なる検索値を指定した場合に位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_OverlappingValuesAtSamePosition_ReturnsPosition()
        {
            // Arrange
            var span = ToSpan("abcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("abcd"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭バイトが同一で長さが異なる検索値のうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SameStartByteShorterValueMatches_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("aXbaXc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は "abc" には一致しないが "a" には一致する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("x"), ToSpan("y"), ToSpan("z"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：空のスパンを検索対象にした場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("b"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも設定されていない（default）場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = default(Utf8StringMultiSpan);

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値の先頭バイトが一致しても後続が一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_StartByteMatchesButRemainderDiffers_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("aXb");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：すべての検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_AllSearchValuesLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("ab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcd"), ToSpan("abef"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：単一バイトのソースで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("b"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一バイトのソースと検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SingleByteSourceAndValue_ReturnsZero()
        {
            // Arrange
            var span = ToSpan("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースの最終バイトが一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MatchAtLastByteOfSource_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("c"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースと検索値が完全に一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SourceEqualsSearchValue_ReturnsZero()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾に先頭バイトだけが残って後続バイトが不足する場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_StartByteAtEndWithInsufficientRemainingBytes_ReturnsEarlierMatch()
        {
            // Arrange
            var span = ToSpan("abca");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は残り 1 バイトで "abc" に一致しないため、位置 0 を返す
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾が検索値の部分一致の場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_PartialMatchAtEnd_ReturnsEarlierFullMatch()
        {
            // Arrange
            var span = ToSpan("xxabcab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値の長さ上限（255 バイト）が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MaxSearchValueLength255Bytes_Found()
        {
            // Arrange
            var searchValue = new string('a', 255);
            var span = ToSpan("z" + searchValue);
            var searchValues = new Utf8StringMultiSpan(ToSpan(searchValue));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：空の検索値を指定した場合、検索値の構築時に ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_EmptySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var span = ToSpan("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            // Utf8StringMultiSpan は空のスパンを保持できないため、LastIndexOfAny に渡す検索値の生成時点で拒否される
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(string.Empty));
                span.LastIndexOfAny(searchValues);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
            Assert.Equal("span0", exception!.ParamName);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：検索値の長さ上限（255 バイト）を超える検索値を指定した場合、ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SearchValueLongerThan255Bytes_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var span = ToSpan("abc");
            var tooLong = new string('a', 256);
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(tooLong));
                span.LastIndexOfAny(searchValues);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
            Assert.Equal("span0", exception!.ParamName);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：複数の検索値のうち 2 番目が空の場合、ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SecondSearchValueEmpty_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var span = ToSpan("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan(string.Empty));
                span.LastIndexOfAny(searchValues);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
            Assert.Equal("span1", exception!.ParamName);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var span = ToSpan("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("lll"), ToSpan("o"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var span = ToSpan("ababa");
            var searchValues = new Utf8StringMultiSpan(ToSpan("aba"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var span = ToSpan("abcあいう");
            var searchValues = new Utf8StringMultiSpan(ToSpan("あ"), ToSpan("x"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// 文字列から UTF-8 の <see cref="Utf8StringSpan"/> を生成するヘルパー
        /// </summary>
        private static Utf8StringSpan ToSpan(string value)
        {
            return new Utf8StringSpan(Encoding.UTF8.GetBytes(value));
        }

        #endregion

        #region 1つ目の検索値がターゲットより長くても2つ目がマッチする

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("あ", 0)]
        public void LastIndexOfAny_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var anyOf = new char[] { 'あ', 'x' };

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("あ", 0)]
        public void LastIndexOfAny_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var anyOf = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("abcdefgh", 0)]
        public void LastIndexOfAny_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("abcdefgh", 0)]
        public void LastIndexOfAny_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var searchValues = new Utf8SearchValues([
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            ]);

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringMultiSpanで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("abcdefgh", 0)]
        public void LastIndexOfAny_Utf8StringMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcdefgh"), ToSpan("x"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        #endregion

    }
}
