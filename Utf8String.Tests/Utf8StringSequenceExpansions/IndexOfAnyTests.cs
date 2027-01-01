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
    /// Utf8StringSequenceExpansions.IndexOfAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_IndexOfAnyTests
    {
        #region long IndexOfAny(this Utf8StringSequence self, SearchValues<byte> anyOf)

        /// <summary>
        /// IndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数のセグメントにまたがって検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAcrossSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'e', (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 複数のセグメントにまたがって検索値（順序逆）が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAcrossSegmentsReversed_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'e' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0 }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 127 }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 255 }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(Array.Empty<byte>()));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 重複する検索値の場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_DuplicateValues_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - すべてのバイトが一致する場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_AllBytesMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xC3 }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xE4 }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_SearchValuesByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xF0 }));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region long IndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// IndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数のセグメントにまたがって検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAcrossSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'e', (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 複数のセグメントにまたがって検索値（順序逆）が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAcrossSegmentsReversed_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'e' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0 });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 127 });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 255 });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(Array.Empty<byte>());

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 重複する検索値の場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_DuplicateValues_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - すべてのバイトが一致する場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_AllBytesMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xC3 });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xE4 });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xF0 });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region long IndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<char> anyOf)

        /// <summary>
        /// IndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'こ', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'は', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<char>(new char[] { '界', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'م', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'ح', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 混合文字（ASCII、日本語、アラビア語）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم");
            var sequence = new Utf8StringSequence(input);
            // 各文字のインデックス：A=0, あ=1,  =2, م=3
            var searchValues = new ReadOnlySpan<char>(new char[] { 'M', 'あ', 'م' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語の境界値（文字の中間バイト位置）で検索した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ABC 日本語 DEF");
            var sequence = new Utf8StringSequence(input);
            // "本" はバイトインデックス 7（文字インデックス 5）
            var searchValues = new ReadOnlySpan<char>(new char[] { '本', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }


        /// <summary>
        /// IndexOfAny - 3 セグメントの空シーケンスを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Array.Empty<byte>()));
            var segment2 = segment1.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var segment3 = segment2.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b', 'c' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの先頭セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの中央セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの末尾セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'g', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの境界（セグメント間）に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // 'd' はセグメント 1 と 2 の境界（インデックス 3）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの日本語文字（3 バイト）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("日本語")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // "本" is at byte index 6 (3 bytes for "ABC" + 3 bytes for "日")
            var searchValues = new ReadOnlySpan<char>(new char[] { '本', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの混合文字（ASCII、日本語、アラビア語）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // セグメント 1: ASCII(1 バイト) + 日本語 (3 バイト)
            // セグメント 2: アラビア語 (2 バイト) + 絵文字 (4 バイト)
            // セグメント 3: ASCII
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("Aあ")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("م😀")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("BC")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // Byte indices: A=0, あ=1, م=4, 😀=6, B=10, C=11
            var searchValues = new ReadOnlySpan<char>(new char[] { 'M', 'あ', 'م' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の検索値を指定した場合（最初の一致を返す）
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_MultipleSearchValues_ReturnsFirstMatch()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'g', 'a', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの末尾（セグメント 3 の最後）に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueAtVeryEnd_ReturnsLastIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'i', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで単一の文字を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_SingleCharacter_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'e' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントのセグメント 2 の境界で検索値が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueAtSegment2Boundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // 'f' はセグメント 2 の最後（インデックス 5）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'f', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントのセグメント 3 の境界で検索値が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeSegments_ValueAtSegment3Boundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // 'h' はセグメント 3 の先頭（インデックス 7）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'h', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }


        /// <summary>
        /// IndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、3 バイト文字がソース中に存在しない場合、1 バイト文字の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'a' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 先に指定した 'あ' (3 バイト) は "xa" 中に存在しないため、'a' の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、両方がソース中に存在する場合、最初に出現した位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeByteAndOneByteValue_BothPresent_ReturnsEarliestOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 'x' は "abcあいう" 中に存在せず、'あ' はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }


        /// <summary>
        /// IndexOfAny - 正常系：セグメント境界をまたいで 3 バイト文字が存在し、1 バイト文字がソース中に存在しない場合、3 バイト文字の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeByteValueAcrossSegments_ReturnsThreeByteValueIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("abc", "あいう");
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 'x' は連結文字列 "abcあいう" 中に存在せず、'あ' はセグメント境界直後のバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        #endregion

        #region long IndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<Rune> anyOf)

        /// <summary>
        /// IndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('こ'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('は'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('界'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('م'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('ح'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmojisAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmojisInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var sequence = new Utf8StringSequence(input);
            // "😁" は 4 バイト文字、バイトインデックス 4（文字インデックス 1）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F601), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmojisAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var sequence = new Utf8StringSequence(input);
            // "😂" は 4 バイト文字、バイトインデックス 8（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// IndexOfAny - 混合文字（ASCII、日本語、アラビア語、絵文字）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト) + 絵文字 (4 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم😀");
            var sequence = new Utf8StringSequence(input);
            // 各文字のバイトインデックス：A=0, あ=1,  =2, م=5,  =6, 😀=8
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('M'), new Rune('あ'), new Rune(0x1F600) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の絵文字を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_MultipleEmojis_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }


        /// <summary>
        /// IndexOfAny - 3 セグメントの空シーケンスを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Array.Empty<byte>()));
            var segment2 = segment1.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var segment3 = segment2.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b'), new Rune('c') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの先頭セグメントに Rune 検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの中央セグメントに Rune 検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの末尾セグメントに Rune 検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('g'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの境界（セグメント間）に Rune 検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // 'd' はセグメント 1 と 2 の境界（インデックス 3）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで Rune 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの日本語文字（3 バイト）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("日本語")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // "本" is at byte index 6 (3 bytes for "ABC" + 3 bytes for "日")
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('本'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の Rune 検索値を指定した場合（最初の一致を返す）
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_MultipleSearchValues_ReturnsFirstMatch()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('g'), new Rune('a'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントの末尾（セグメント 3 の最後）に Rune 検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueAtVeryEnd_ReturnsLastIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('i'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで単一の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_SingleRune_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('e') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントのセグメント 2 の境界で Rune 検索値が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueAtSegment2Boundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // 'f' はセグメント 2 の最後（インデックス 5）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('f'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントのセグメント 3 の境界で Rune 検索値が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueAtSegment3Boundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // 'h' はセグメント 3 の先頭（インデックス 7）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('h'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントのセグメント 1 の最後で Rune 検索値が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeSegments_ValueAtSegment1End_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            // 'c' はセグメント 1 の最後（インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }


        /// <summary>
        /// IndexOfAny - 正常系：3 バイトの Rune と 1 バイトの Rune を指定し、3 バイトの Rune がソース中に存在しない場合、1 バイトの Rune の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeByteAndOneByteRune_ThreeByteRuneAbsent_ReturnsOneByteRuneIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('a') });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 先に指定した Rune('あ') (3 バイト) は "xa" 中に存在しないため、Rune('a') の位置 1 が返る
            Assert.Equal(1, result);
        }

        #endregion

        #region long IndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<Utf8StringMemory> anyOf)

        /// <summary>
        /// IndexOfAny - 空の検索リストを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var anyOf = Array.Empty<Utf8StringMemory>();

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultiByteUtf8String_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'e' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 2 の先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_ValueAtSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'c' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 3 の先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_ValueAtSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'e' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の検索値があり、最初に見つかるのがセグメント 2 の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_MultipleValues_FirstMatchInSegment2_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'c' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'e' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の検索値があり、最初に見つかるのがセグメント 3 の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_MultipleValues_FirstMatchInSegment3_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'e' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで空の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Array.Empty<byte>()));
            var segment2 = segment1.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var segment3 = segment2.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が空の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var anyOf = Array.Empty<Utf8StringMemory>();

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_IndexZero_ReturnsZero()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで境界値として最後のインデックスを検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_LastIndex_ReturnsLastIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'f' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで UTF-8 多バイト文字がセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_MultiByteUtf8AtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // "😀" は 4 バイト (F0 9F 98 80)
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { 0xF0, 0x9F }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { 0x98, 0x80, (byte)'c' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { 0xF0, 0x9F, 0x98, 0x80 });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 1 の末尾とセグメント 2 の先頭またぎの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_SearchValueSpansSegment1EndAndSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'b', (byte)'c' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 2 の末尾とセグメント 3 の先頭またぎの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_SearchValueSpansSegment2EndAndSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'d', (byte)'e' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで各セグメントが 1 バイトの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_EachSegmentOneByte_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'b' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'c' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が 2 つあり、最初に見つかるのが 2 つ目の検索値の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_TwoSearchValues_SecondValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }


        /// <summary>
        /// IndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_OverlappingValueInSource_ReturnsFirstOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var sequence = new Utf8StringSequence(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最初の位置 0 が返る
            Assert.Equal(0, result);
        }


        /// <summary>
        /// IndexOfAny - 境界値：ソースより長い検索値が指定され、後続の短い検索値が先頭に存在する場合、短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueLongerThanSource_ShorterValueAtStart_ReturnsShorterValueIndex()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("ac"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("zzzzz"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ac"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "zzzzz" (5 バイト) は "ac" (2 バイト) より長いため一致せず、"ac" の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：セグメント境界をまたいで重複する検索値が現れる場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_OverlappingValueAcrossSegments_ReturnsFirstOccurrenceIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "ab", "a");
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // 連結すると "ababa" であり、"aba" は 0 番目と 2 番目に重複して出現するため最初の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：検索値が空文字列のみの場合、<see cref="string.IndexOf(string)"/> と同じく先頭で見つかった扱いで 0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValue_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Array.Empty<byte>()) });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：1 つ目の検索値が空文字列の場合、他の検索値より先に見つかった扱いで 0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueAsFirstValue_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：2 つ目の検索値が空文字列の場合、1 つ目が位置 2 で一致しても空文字列が優先され 0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueAsSecondValue_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcabc"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ca"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "ca" は位置 2 で一致するが、空文字列が先頭で見つかるため 0 が返る
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：空文字列以外の検索値が一致しない場合でも、空文字列が先頭で見つかった扱いで 0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueWithNonMatchingValues_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var search3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("qq"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：空文字列の検索値が複数ある場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultipleEmptySearchValues_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var search3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：空のシーケンスに空文字列の検索値を指定した場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySequenceWithEmptySearchValue_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：複数セグメントのシーケンスでも空文字列の検索値が先頭で見つかった扱いで 0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueInMultiSegmentSequence_ReturnsZero()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("zz"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：空文字列を含む検索値の組は、ソースが何であっても <see cref="string.IndexOf(string)"/> と同じ位置を返す
        /// </summary>
        [Theory]
        [InlineData("")]
        [InlineData("a")]
        [InlineData("abc")]
        [InlineData("あいう")]
        [InlineData("😀😁")]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValue_MatchesStringIndexOf(string source)
        {
            // Arrange
            var sequence = ToSequence(source);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("zz")),
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("qq"))
            });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal((long)source.IndexOf(string.Empty), result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：複数の検索値でマルチバイト文字を検索する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultipleMultibyteValues_ReturnsFirstOccurrence()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいうえお")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 3、"う" = 位置 9、"お" = 位置 15 のうち最初に見つかるのは 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：検索値が自身と同じ先頭バイトを後続に持つ場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_RepeatedFirstByteInValue_ReturnsFirstOccurrenceIndex()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("ll")) });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "hello" の 2 番目と 3 番目が 'l' だが、"ll" が一致するのは位置 2 のみ
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：複数の検索値のうち最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultipleSearchValues_ReturnsFirstOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最初の出現は 1
            Assert.Equal(1, result);
        }

        #endregion

        #region long IndexOfAny(this Utf8StringSequence self, Utf8SearchValues searchValues)

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new Utf8SearchValues([ search1, search2 ]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new Utf8SearchValues([search1, search2, search3]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_MultiByteUtf8String_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'e' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 2 の先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_ValueAtSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 3 の先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_ValueAtSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'e' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'x' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の検索値があり、最初に見つかるのがセグメント 2 の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_MultipleValues_FirstMatchInSegment2_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] {
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'c' }),
                new Utf8StringMemory(new byte[] { (byte)'e' })
            });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の検索値があり、最初に見つかるのがセグメント 3 の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_MultipleValues_FirstMatchInSegment3_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] {
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'e' })
            });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで空の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Array.Empty<byte>()));
            var segment2 = segment1.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var segment3 = segment2.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_IndexZero_ReturnsZero()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで境界値として最後のインデックスを検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_LastIndex_ReturnsLastIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'f' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで UTF-8 多バイト文字がセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_MultiByteUtf8AtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // "😀" は 4 バイト (F0 9F 98 80)
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { 0xF0, 0x9F }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { 0x98, 0x80, (byte)'c' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { 0xF0, 0x9F, 0x98, 0x80 }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで各セグメントが 1 バイトの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_EachSegmentOneByte_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'b' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'c' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'b' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が 2 つあり、最初に見つかるのが 2 つ目の検索値の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_TwoSearchValues_SecondValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] {
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'a' })
            });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 1 の末尾とセグメント 2 の先頭またぎの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_SearchValueSpansSegment1EndAndSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'b', (byte)'c' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 2 の末尾とセグメント 3 の先頭またぎの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_SearchValueSpansSegment2EndAndSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'d', (byte)'e' }) });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }


        /// <summary>
        /// IndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_OverlappingValueInSource_ReturnsFirstOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var sequence = new Utf8StringSequence(input);
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最初の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最初に出現した位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeByteAndOneByteValue_BothPresent_ReturnsEarliestOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：複数の検索値でマルチバイト文字を検索する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_MultipleMultibyteValues_ReturnsFirstOccurrence()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいうえお")));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 3、"う" = 位置 9、"お" = 位置 15 のうち最初に見つかるのは 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：複数の検索値のうち最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValues_MultipleSearchValues_ReturnsFirstOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最初の出現は 1
            Assert.Equal(1, result);
        }

        #endregion

        #region long IndexOfAny(this Utf8StringSequence self, Utf8SearchValues searchValues) - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2, search3));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultiByteUtf8String_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'e' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 2 の先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_ValueAtSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 3 の先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_ValueAtSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'e' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'x' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の検索値があり、最初に見つかるのがセグメント 2 の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_MultipleValues_FirstMatchInSegment2_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'c' }),
                new Utf8StringMemory(new byte[] { (byte)'e' })
            ));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで複数の検索値があり、最初に見つかるのがセグメント 3 の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_MultipleValues_FirstMatchInSegment3_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'e' })
            ));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで空の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Array.Empty<byte>()));
            var segment2 = segment1.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var segment3 = segment2.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_IndexZero_ReturnsZero()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで境界値として最後のインデックスを検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_LastIndex_ReturnsLastIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'f' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで UTF-8 多バイト文字がセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_MultiByteUtf8AtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // "😀" は 4 バイト (F0 9F 98 80)
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { 0xF0, 0x9F }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { 0x98, 0x80, (byte)'c' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { 0xF0, 0x9F, 0x98, 0x80 })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで各セグメントが 1 バイトの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_EachSegmentOneByte_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'b' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'c' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'b' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が 2 つあり、最初に見つかるのが 2 つ目の検索値の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_TwoSearchValues_SecondValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'a' })
            ));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 1 の末尾とセグメント 2 の先頭またぎの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_SearchValueSpansSegment1EndAndSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'b', (byte)'c' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 2 の末尾とセグメント 3 の先頭またぎの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_SearchValueSpansSegment2EndAndSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.StringMemory.Length);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'d', (byte)'e' })));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_OverlappingValueInSource_ReturnsFirstOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var sequence = new Utf8StringSequence(input);
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("aba"))));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最初の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最初に出現した位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsEarliestOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：複数の検索値でマルチバイト文字を検索する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultipleMultibyteValues_ReturnsFirstOccurrence()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいうえお")));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            ));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 3、"う" = 位置 9、"お" = 位置 15 のうち最初に見つかるのは 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：複数の検索値のうち最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultipleSearchValues_ReturnsFirstOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            ));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最初の出現は 1
            Assert.Equal(1, result);
        }

        #endregion

        #region long IndexOfAny(in this Utf8StringSequence source, Utf8StringMultiSpan searchValues)

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var sequence = ToSequence("abcabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("xyz"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("xxabcyy");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("qrs"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("hello world");
            var searchValues = new Utf8StringMultiSpan(ToSpan("world"), ToSpan("xyz"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("x"), ToSpan("y"), ToSpan("z"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("b"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 1 つも設定されていない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = default(Utf8StringMultiSpan);

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("xabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("x"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の検索値を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var sequence = ToSequence("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ll"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイトのソースと検索値が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SingleByteSourceAndValue_ReturnsZero()
        {
            // Arrange
            var sequence = ToSequence("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイトのソースで一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("b"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてソースの最終バイトが一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MatchAtLastByteOfSource_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("c"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultiByteUtf8String_Found()
        {
            // Arrange
            var sequence = ToSequence("Hello 世界");
            var searchValues = new Utf8StringMultiSpan(ToSpan("世界"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 4 バイトの絵文字を検索値に指定する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_FourByteEmoji_Found()
        {
            // Arrange
            var sequence = ToSequence("😀😁😂😃🐰");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😂😃"), ToSpan("😁😂"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - ASCII と複数バイト文字が混在する検索値の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MixedAsciiAndMultiByte_Found()
        {
            // Arrange
            var sequence = ToSequence("ab😀cd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("cd"), ToSpan("😀"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result); // "ab" は 2 バイト
        }

        /// <summary>
        /// IndexOfAny - 検索値の先頭バイトが一致しても後続が一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_StartByteMatchesButRemainderDiffers_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("aXb");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SearchValueLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("ab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcd"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭バイトが一致する位置が複数あり、後方の位置で完全一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_RepeatedStartBytesFindsLaterFullMatch_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("aXabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値のうち最も早い位置が見つかる場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EarliestPositionAcrossValuesWins_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("zzabzzcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("cd"), ToSpan("ab"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 同一位置に一致する長さの異なる検索値を指定する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_OverlappingValuesAtSamePosition_ReturnsPosition()
        {
            // Arrange
            var sequence = ToSequence("abcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("abcd"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭バイトが同一で長さが異なる検索値のうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SameStartByteShorterValueMatches_ReturnsZero()
        {
            // Arrange
            var sequence = ToSequence("aXb");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("abc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 重複する検索値を指定する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_DuplicateSearchValues_ReturnsFirstPosition()
        {
            // Arrange
            var sequence = ToSequence("abab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("ab"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 16 個の検索値を指定し最後の検索値が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SixteenSearchValues_LastValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("hello Gx");
            var searchValues = new Utf8StringMultiSpan(
                ToSpan("0x"), ToSpan("1x"), ToSpan("2x"), ToSpan("3x"),
                ToSpan("4x"), ToSpan("5x"), ToSpan("6x"), ToSpan("7x"),
                ToSpan("8x"), ToSpan("Ax"), ToSpan("Bx"), ToSpan("Cx"),
                ToSpan("Dx"), ToSpan("Ex"), ToSpan("Fx"), ToSpan("Gx"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOfAny - 2 セグメントで検索値がセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_TwoSegments_SearchValueSpansSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("bc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値がセグメント 2 の末尾とセグメント 3 の先頭をまたぐ場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ThreeSegments_SearchValueSpansSegment2EndAndSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("de"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントですべてのセグメントをまたぐ検索値の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ThreeSegments_SearchValueSpansAllSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("bcde"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 3 セグメントで検索値が単一セグメント内に存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ThreeSegments_SearchValueWithinSingleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("cd"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 複数セグメントで検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultipleSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("xyz"), ToSpan("qa"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数セグメントで複数の検索値のうち最も早い位置が見つかる場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultipleSegments_EarliestPositionAcrossValuesWins_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("zz", "ab", "cd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("cd"), ToSpan("ab"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }


        /// <summary>
        /// IndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var sequence = ToSequence("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("lll"), ToSpan("o"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_OverlappingValueInSource_ReturnsFirstOccurrenceIndex()
        {
            // Arrange
            var sequence = ToSequence("ababa");
            var searchValues = new Utf8StringMultiSpan(ToSpan("aba"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最初の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最初に出現した位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsEarliestOccurrenceIndex()
        {
            // Arrange
            var sequence = ToSequence("abcあいう");
            var searchValues = new Utf8StringMultiSpan(ToSpan("あ"), ToSpan("x"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }


        /// <summary>
        /// IndexOfAny - 境界値：セグメント境界をまたいで重複する検索値が現れる場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_OverlappingValueAcrossSegments_ReturnsFirstOccurrenceIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "ab", "a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("aba"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 連結すると "ababa" であり、"aba" は 0 番目と 2 番目に重複して出現するため最初の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：検索値が複数回出現する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultipleOccurrences_ReturnsFirstOccurrence()
        {
            // Arrange
            var sequence = ToSequence("abcabcabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "abc" は 0, 3, 6 に出現し、最初 は 0
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：複数の検索値のうち最も前の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultipleSearchValues_ReturnsFirstPositionAcrossValues()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("zzab", "zzcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("cd"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // "ab" = 位置 2、"cd" = 位置 6 のうち最初 は 2
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 正常系：ソース全体が検索値と一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SourceEqualsSearchValue_ReturnsZero()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：すべての検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_AllSearchValuesLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("ab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcd"), ToSpan("abef"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：末尾に先頭バイトだけが残って後続バイトが不足する場合、後方の完全一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_StartByteAtEndWithInsufficientRemainingBytes_ReturnsLaterMatch()
        {
            // Arrange
            var sequence = ToSequence("aabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            // 位置 0 の "a" は残り 1 バイトで "abc" に一致しないため、位置 1 を返す
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：先頭が検索値の部分一致の場合、後方の完全一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_PartialMatchAtStart_ReturnsLaterFullMatch()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "abcxx");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値：検索値の長さ上限（255 バイト）が一致する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MaxSearchValueLength255Bytes_Found()
        {
            // Arrange
            var searchValue = new string('a', 255);
            var sequence = ToMultiSegmentSequence("z", searchValue);
            var searchValues = new Utf8StringMultiSpan(ToSpan(searchValue));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 異常系：空の検索値を指定した場合、ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EmptySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            // Utf8StringMultiSpan は空のスパンを保持できないため、IndexOfAny に渡す検索値の生成時点で拒否される
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(string.Empty));
                sequence.IndexOfAny(searchValues);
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
        /// IndexOfAny - 異常系：検索値の長さ上限（255 バイト）を超える検索値を指定した場合、ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SearchValueLongerThan255Bytes_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var tooLong = new string('a', 256);
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(tooLong));
                sequence.IndexOfAny(searchValues);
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
        /// IndexOfAny - 異常系：複数の検索値のうち 2 番目が空の場合、ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SecondSearchValueEmpty_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan(string.Empty));
                sequence.IndexOfAny(searchValues);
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
        /// 文字列から単一セグメントの UTF-8 <see cref="Utf8StringSequence"/> を生成するヘルパー
        /// </summary>
        private static Utf8StringSequence ToSequence(string value)
        {
            return new Utf8StringSequence(Encoding.UTF8.GetBytes(value));
        }

        /// <summary>
        /// 各要素を 1 セグメントとする UTF-8 <see cref="Utf8StringSequence"/> を生成するヘルパー
        /// </summary>
        private static Utf8StringSequence ToMultiSegmentSequence(params string[] segments)
        {
            var first = new Utf8StringSequenceSegment(ToMemory(segments[0]));
            var last = first;

            for (int i = 1; i < segments.Length; i++)
            {
                last = last.Append(ToMemory(segments[i]));
            }

            return new Utf8StringSequence(first, 0, last, last.StringMemory.Length);
        }

        /// <summary>
        /// 文字列から UTF-8 の <see cref="Utf8StringMemory"/> を生成するヘルパー
        /// </summary>
        private static Utf8StringMemory ToMemory(string value)
        {
            return new Utf8StringMemory(Encoding.UTF8.GetBytes(value));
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
        /// IndexOfAny - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("qxあ", 1L)]
        [InlineData("あ", 0L)]
        public void IndexOfAny_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var anyOf = new char[] { 'あ', 'x' };

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// IndexOfAny - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("qxあ", 1L)]
        [InlineData("あ", 0L)]
        public void IndexOfAny_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var anyOf = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// IndexOfAny - 1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("abcdefgh", 0L)]
        [InlineData("abcdefghx", 0L)]
        public void IndexOfAny_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { ToMemory("abcdefgh"), ToMemory("x") });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// IndexOfAny - 複数セグメントのシーケンスで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Fact]
        public void IndexOfAny_ReadOnlySpanUtf8StringMemory_MultiSegmentFirstValueLongerThanTarget_SecondValueMatches()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("q", "x");
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { ToMemory("abcdefgh"), ToMemory("x") });

            // Act
            var result = sequence.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(1L, result);
        }

        /// <summary>
        /// IndexOfAny - Utf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("abcdefgh", 0L)]
        [InlineData("abcdefghx", 0L)]
        public void IndexOfAny_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var searchValues = new Utf8SearchValues([ToMemory("abcdefgh"), ToMemory("x")]);

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// IndexOfAny - Utf8StringMultiSpanで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("abcdefgh", 0L)]
        [InlineData("abcdefghx", 0L)]
        public void IndexOfAny_Utf8StringMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcdefgh"), ToSpan("x"));

            // Act
            var result = sequence.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        #endregion

    }
}
