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

        /// <summary>
        /// LastIndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0 }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 127 }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 255 }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(Array.Empty<byte>()));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 重複する検索値の場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_DuplicateValues_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 'b' は 1 と 3 に出現し、最後は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - すべてのバイトが一致する場合、最後の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_AllBytesMatch_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xC3 }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xE4 }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_SearchValuesByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xF0 }));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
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

        /// <summary>
        /// LastIndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0 });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 127 });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 255 });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(Array.Empty<byte>());

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 重複する検索値の場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_DuplicateValues_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 'b' は 1 と 3 に出現し、最後は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - すべてのバイトが一致する場合、最後の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_AllBytesMatch_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xC3 });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xE4 });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xF0 });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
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


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、3 バイト文字がソース中に存在しない場合、1 バイト文字の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'a' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した 'あ' (3 バイト) は "xa" 中に存在しないため、'a' の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 'x' は "abcあいう" 中に存在せず、'あ' はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 混合文字（ASCII、日本語、アラビア語）の境界値チェック
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanChar_MixedCharacters_BoundaryCheck_ReturnsLastIndex()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم");
            var memory = new Utf8StringMemory(input);
            // 各文字のバイト位置：A=0, あ=1, م=4
            var searchValues = new ReadOnlySpan<char>(new char[] { 'M', 'あ', 'م' });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 'あ' = 位置 1、'م' = 位置 4 のうち最後は 4
            Assert.Equal(4, result);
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


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの Rune と 1 バイトの Rune を指定し、3 バイトの Rune がソース中に存在しない場合、1 バイトの Rune の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ThreeByteAndOneByteRune_ThreeByteRuneAbsent_ReturnsOneByteRuneIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('a') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した Rune('あ') (3 バイト) は "xa" 中に存在しないため、Rune('a') の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 混合文字（ASCII、日本語、アラビア語、絵文字）の境界値チェック
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_MixedCharacters_BoundaryCheck_ReturnsLastIndex()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト) + 絵文字 (4 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم😀");
            var memory = new Utf8StringMemory(input);
            // 各文字のバイトインデックス：A=0, あ=1, م=4, 😀=6
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('M'), new Rune('あ'), new Rune(0x1F600) });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // Rune('あ') = 位置 1、Rune(😀) = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語の境界値（文字の中間バイト位置）で検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_ReadOnlySpanRune_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ABC 日本語 DEF");
            var memory = new Utf8StringMemory(input);
            // "本" はバイトインデックス 7（文字インデックス 5）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('本'), new Rune('x') });

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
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


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var memory = new Utf8StringMemory(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }


        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が自身と同じ先頭バイトを後続に持つ場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_RepeatedFirstByteInValue_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("ll")) });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "hello" の 2 番目と 3 番目が 'l' だが、"ll" が一致するのは位置 2 のみ
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索リストを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var anyOf = Array.Empty<Utf8StringMemory>();

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値の中で最後に見つかるものが 1 番目の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_FirstSearchValueFoundLast_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // 'x' = 位置 0、'a' = 位置 1 のうち最後は 1
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // 'l' は位置 2 と 3 に出現し、最後は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：1 つ目の検索値が空文字列の場合、<see cref="string.LastIndexOf(string)"/> と同じくソースの長さを返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptySearchValueAsFirstValue_ReturnsSourceLength()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // 空文字列は他の検索値より優先され、ソースのバイト長 3 が返る
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：2 つ目の検索値が空文字列の場合、1 つ目が位置 2 で一致しても空文字列が優先されソースの長さを返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptySearchValueAsSecondValue_ReturnsSourceLength()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcabc"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ca"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "ca" は位置 2 で一致するが、空文字列が優先されソースのバイト長 6 が返る
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空文字列以外の検索値が一致しない場合でも、空文字列が優先されソースの長さを返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptySearchValueWithNonMatchingValues_ReturnsSourceLength()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var search3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("qq"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空文字列の検索値が複数ある場合、ソースの長さを返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_MultipleEmptySearchValues_ReturnsSourceLength()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var search3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空のメモリに空文字列の検索値を指定した場合、0 を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptyMemoryWithEmptySearchValue_ReturnsZero()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空文字列を含む検索値の組は、<see cref="string.LastIndexOf(string)"/> と同じくバイト単位のソース長を返す
        /// </summary>
        [Theory]
        [InlineData("", 0)]
        [InlineData("a", 1)]
        [InlineData("abc", 3)]
        [InlineData("あいう", 9)]
        [InlineData("😀😁", 8)]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptySearchValue_MatchesStringLastIndexOf(string source, int expected)
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes(source));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("zz")),
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("qq"))
            });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // string.LastIndexOf(string.Empty) と同じ「末尾」だが、先頭バイト位置で返すため期待値はバイト長になる
            Assert.Equal(expected, result);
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


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var memory = new Utf8StringMemory(input);
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値の中で最後に見つかるものが 1 番目の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_FirstSearchValueFoundLast_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "x" = 位置 0、"a" = 位置 1 のうち最後は 1
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "l" は位置 2 と 3 に出現し、最後は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValues_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringMemory self, Utf8SearchValues searchValues) - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// LastIndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' })));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            ));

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
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("う"))));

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
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))));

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
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var memory = new Utf8StringMemory(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            ));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var memory = new Utf8StringMemory(input);
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("aba"))));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値の中で最後に見つかるものが 1 番目の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_FirstSearchValueFoundLast_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "x" = 位置 0、"a" = 位置 1 のうち最後は 1
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            // "l" は位置 2 と 3 に出現し、最後は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8SearchValuesFromMultiSpan_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = memory.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int LastIndexOfAny(in this Utf8StringMemory source, Utf8StringMultiSpan searchValues)

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が末尾にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var memory = ToMemory("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("de"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が先頭にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var memory = ToMemory("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("xy"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = ToMemory("xxabcyy");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("qrs"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一の検索値が複数回出現する場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_MultipleOccurrences_ReturnsLastOccurrence()
        {
            // Arrange
            var memory = ToMemory("abcabcabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "abc" は 0, 3, 6 に出現し、最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値のうち最も後ろの出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_MultipleSearchValues_ReturnsLastPositionAcrossValues()
        {
            // Arrange
            var memory = ToMemory("zzabzzcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("cd"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "ab" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 1 つだけの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var memory = ToMemory("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ll"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_MultiByteUtf8String_Found()
        {
            // Arrange
            var memory = ToMemory("Hello 世界");
            var searchValues = new Utf8StringMultiSpan(ToSpan("世界"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "Hello " は 6 バイト
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：4 バイトの絵文字を含む検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_FourByteEmoji_ReturnsLastOccurrence()
        {
            // Arrange
            var memory = ToMemory("😀😁🐰😂😃");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😁"), ToSpan("😂😃"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "😁" = 位置 4、"😂😃" = 位置 12 のうち最後は 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：ASCII と複数バイト文字が混在する検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_MixedAsciiAndMultiByte_ReturnsLastOccurrence()
        {
            // Arrange
            var memory = ToMemory("ab😀cd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😀"), ToSpan("cd"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "😀" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一の検索値を重複指定した場合に最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_DuplicateSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var memory = ToMemory("abab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("ab"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：上限の 16 個の検索値を指定し最後の検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SixteenSearchValues_LastValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = ToMemory("hello Gx");
            var searchValues = new Utf8StringMultiSpan(
                ToSpan("0x"), ToSpan("1x"), ToSpan("2x"), ToSpan("3x"),
                ToSpan("4x"), ToSpan("5x"), ToSpan("6x"), ToSpan("7x"),
                ToSpan("8x"), ToSpan("Ax"), ToSpan("Bx"), ToSpan("Cx"),
                ToSpan("Dx"), ToSpan("Ex"), ToSpan("Fx"), ToSpan("Gx"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一位置に一致する長さの異なる検索値を指定した場合に位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_OverlappingValuesAtSamePosition_ReturnsPosition()
        {
            // Arrange
            var memory = ToMemory("abcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("abcd"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭バイトが同一で長さが異なる検索値のうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SameStartByteShorterValueMatches_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = ToMemory("aXbaXc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("abc"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は "abc" には一致しないが "a" には一致する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var memory = ToMemory("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("x"), ToSpan("y"), ToSpan("z"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：空のメモリーを検索対象にした場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("b"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも設定されていない（default）場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var memory = ToMemory("abc");
            var searchValues = default(Utf8StringMultiSpan);

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値の先頭バイトが一致しても後続が一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_StartByteMatchesButRemainderDiffers_ReturnsMinusOne()
        {
            // Arrange
            var memory = ToMemory("aXb");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：すべての検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_AllSearchValuesLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            var memory = ToMemory("ab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcd"), ToSpan("abef"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：単一バイトのソースで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var memory = ToMemory("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("b"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一バイトのソースと検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SingleByteSourceAndValue_ReturnsZero()
        {
            // Arrange
            var memory = ToMemory("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースの最終バイトが一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_MatchAtLastByteOfSource_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = ToMemory("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("c"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースと検索値が完全に一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SourceEqualsSearchValue_ReturnsZero()
        {
            // Arrange
            var memory = ToMemory("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾に先頭バイトだけが残って後続バイトが不足する場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_StartByteAtEndWithInsufficientRemainingBytes_ReturnsEarlierMatch()
        {
            // Arrange
            var memory = ToMemory("abca");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は残り 1 バイトで "abc" に一致しないため、位置 0 を返す
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾が検索値の部分一致の場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_PartialMatchAtEnd_ReturnsEarlierFullMatch()
        {
            // Arrange
            var memory = ToMemory("xxabcab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値の長さ上限（255 バイト）が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_MaxSearchValueLength255Bytes_Found()
        {
            // Arrange
            var searchValue = new string('a', 255);
            var memory = ToMemory("z" + searchValue);
            var searchValues = new Utf8StringMultiSpan(ToSpan(searchValue));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：空の検索値を指定した場合、検索値の構築時に ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_EmptySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var memory = ToMemory("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            // Utf8StringMultiSpan は空のスパンを保持できないため、LastIndexOfAny に渡す検索値の生成時点で拒否される
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(string.Empty));
                memory.LastIndexOfAny(searchValues);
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
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SearchValueLongerThan255Bytes_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var memory = ToMemory("abc");
            var tooLong = new string('a', 256);
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(tooLong));
                memory.LastIndexOfAny(searchValues);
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
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_SecondSearchValueEmpty_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var memory = ToMemory("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan(string.Empty));
                memory.LastIndexOfAny(searchValues);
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
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var memory = ToMemory("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("lll"), ToSpan("o"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var memory = ToMemory("ababa");
            var searchValues = new Utf8StringMultiSpan(ToSpan("aba"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringMemory_Utf8StringMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var memory = ToMemory("abcあいう");
            var searchValues = new Utf8StringMultiSpan(ToSpan("あ"), ToSpan("x"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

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

        /// <summary>
        /// 文字列から UTF-8 の <see cref="Utf8StringMemory"/> を生成するヘルパー
        /// </summary>
        private static Utf8StringMemory ToMemory(string value)
        {
            return new Utf8StringMemory(Encoding.UTF8.GetBytes(value));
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
            var memory = ToMemory(source);
            var anyOf = new char[] { 'あ', 'x' };

            // Act
            var result = memory.LastIndexOfAny(anyOf);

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
            var memory = ToMemory(source);
            var anyOf = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = memory.LastIndexOfAny(anyOf);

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
            var memory = ToMemory(source);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { ToMemory("abcdefgh"), ToMemory("x") });

            // Act
            var result = memory.LastIndexOfAny(anyOf);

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
            var memory = ToMemory(source);
            var searchValues = new Utf8SearchValues([ToMemory("abcdefgh"), ToMemory("x")]);

            // Act
            var result = memory.LastIndexOfAny(searchValues);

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
            var memory = ToMemory(source);
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcdefgh"), ToSpan("x"));

            // Act
            var result = memory.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }
        #endregion

    }
}
