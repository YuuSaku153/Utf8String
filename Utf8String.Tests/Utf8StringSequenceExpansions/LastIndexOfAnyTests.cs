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
    /// Utf8StringSequenceExpansions.LastIndexOfAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_LastIndexOfAnyTests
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

        #region long LastIndexOfAny(this Utf8StringSequence self, SearchValues<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数のセグメントにまたがって検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAcrossSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'e', (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数のセグメントにまたがって検索値（順序逆）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueAcrossSegmentsReversed_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'e' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }


        /// <summary>
        /// Test: LastIndexOfAny(SearchValues<byte>) - Normal cases with 3-segment sequence.
        /// テスト：LastIndexOfAny(SearchValues<byte>) - 3 セグメントシーケンスの正常系。
        /// </summary>
        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValidValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 3 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValidValueInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 8 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValidValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 13 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValueAppearsInMultipleSegments_ReturnsLastOccurrence()
        {
            // Arrange
            byte[] segment1 = { 1, 5, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 5, 9, 10 };
            byte[] segment3 = { 11, 12, 5, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 5 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert: Last occurrence is at index 12 (third segment)
            Assert.Equal(12, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 5, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 5 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 5 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert: Last occurrence is at index 14 (end of third segment)
            Assert.Equal(14, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 99 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_MultipleSearchValues_ValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 100, 200, 3 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_MultipleSearchValues_ValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 100, 200, 13 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// Test: LastIndexOfAny(SearchValues<byte>) - Boundary cases with 3-segment sequence.
        /// テスト：LastIndexOfAny(SearchValues<byte>) - 3 セグメントシーケンスの境界値。
        /// </summary>
        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValueAtFirstIndex_ReturnsZero()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 1 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValueAtLastIndex_ReturnsLengthMinusOne()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 15 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(14, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_EmptySegments_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { };
            byte[] segment2 = { };
            byte[] segment3 = { };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 1 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_SingleElementInEachSegment_FindsInThirdSegment()
        {
            // Arrange
            byte[] segment1 = { 1 };
            byte[] segment2 = { 2 };
            byte[] segment3 = { 3 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 3 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_SingleElementInEachSegment_FindsInFirstSegment()
        {
            // Arrange
            byte[] segment1 = { 1 };
            byte[] segment2 = { 2 };
            byte[] segment3 = { 3 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 1 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValueOnlyInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3 };
            byte[] segment2 = { 4, 5, 6 };
            byte[] segment3 = { 7, 8, 9 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 5 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// Test: LastIndexOfAny(SearchValues<byte>) - Negative cases with 3-segment sequence.
        /// テスト：LastIndexOfAny(SearchValues<byte>) - 3 セグメントシーケンスの否定系。
        /// </summary>
        [Fact]
        public void LastIndexOfAny_SearchValuesByte_ValueNotInSequence_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3 };
            byte[] segment2 = { 4, 5, 6 };
            byte[] segment3 = { 7, 8, 9 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 0 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        [Fact]
        public void LastIndexOfAny_SearchValuesByte_AllSegmentsDifferent_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { 10, 20, 30 };
            byte[] segment2 = { 40, 50, 60 };
            byte[] segment3 = { 70, 80, 90 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            var searchValues = System.Buffers.SearchValues.Create(new byte[] { 100 });

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0 }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 127 }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 255 }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空の検索スパンの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(Array.Empty<byte>()));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：重複する検索値の場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_DuplicateValues_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'b' は 1 番目と 3 番目に出現するため、LastIndexOfAny は最後の位置 3 を返す
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：すべてのバイトが一致する場合、最後の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_AllBytesMatch_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xC3 }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xE4 }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_SearchValuesByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = System.Buffers.SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xF0 }));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region long LastIndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数のセグメントにまたがって検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAcrossSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'e', (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数のセグメントにまたがって検索値（順序逆）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueAcrossSegmentsReversed_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'e' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }


        /// <summary>
        /// Test: LastIndexOfAny(ReadOnlySpan<byte>) - Normal cases with 3-segment sequence.
        /// テスト：LastIndexOfAny(ReadOnlySpan<byte>) - 3 セグメントシーケンスの正常系。
        /// </summary>
        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValidValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 3 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValidValueInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 8 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValidValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 13 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValueAppearsInMultipleSegments_ReturnsLastOccurrence()
        {
            // Arrange
            byte[] segment1 = { 1, 5, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 5, 9, 10 };
            byte[] segment3 = { 11, 12, 5, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 5 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert: Last occurrence is at index 12 (third segment)
            Assert.Equal(12, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 5, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 5 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 5 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert: Last occurrence is at index 14 (end of third segment)
            Assert.Equal(14, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 99 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_MultipleSearchValues_ValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 100, 200, 3 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_MultipleSearchValues_ValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 100, 200, 13 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// Test: LastIndexOfAny(ReadOnlySpan<byte>) - Boundary cases with 3-segment sequence.
        /// テスト：LastIndexOfAny(ReadOnlySpan<byte>) - 3 セグメントシーケンスの境界値。
        /// </summary>
        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValueAtFirstIndex_ReturnsZero()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 1 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValueAtLastIndex_ReturnsLengthMinusOne()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3, 4, 5 };
            byte[] segment2 = { 6, 7, 8, 9, 10 };
            byte[] segment3 = { 11, 12, 13, 14, 15 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 15 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(14, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_EmptySegments_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { };
            byte[] segment2 = { };
            byte[] segment3 = { };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 1 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_SingleElementInEachSegment_FindsInThirdSegment()
        {
            // Arrange
            byte[] segment1 = { 1 };
            byte[] segment2 = { 2 };
            byte[] segment3 = { 3 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 3 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_SingleElementInEachSegment_FindsInFirstSegment()
        {
            // Arrange
            byte[] segment1 = { 1 };
            byte[] segment2 = { 2 };
            byte[] segment3 = { 3 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 1 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValueOnlyInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3 };
            byte[] segment2 = { 4, 5, 6 };
            byte[] segment3 = { 7, 8, 9 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 5 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// Test: LastIndexOfAny(ReadOnlySpan<byte>) - Negative cases with 3-segment sequence.
        /// テスト：LastIndexOfAny(ReadOnlySpan<byte>) - 3 セグメントシーケンスの否定系。
        /// </summary>
        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_ValueNotInSequence_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { 1, 2, 3 };
            byte[] segment2 = { 4, 5, 6 };
            byte[] segment3 = { 7, 8, 9 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 0 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        [Fact]
        public void LastIndexOfAny_ReadOnlySpanByte_AllSegmentsDifferent_NoMatch_ReturnsMinusOne()
        {
            // Arrange
            byte[] segment1 = { 10, 20, 30 };
            byte[] segment2 = { 40, 50, 60 };
            byte[] segment3 = { 70, 80, 90 };
            var sequence = CreateThreeSegmentSequence(segment1, segment2, segment3);
            ReadOnlySpan<byte> searchValues = new byte[] { 100 };

            // Act
            long result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0 });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 127 });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 255 });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空の検索スパンの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(Array.Empty<byte>());

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：重複する検索値の場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_DuplicateValues_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'b' は 1 番目と 3 番目に出現するため、LastIndexOfAny は最後の位置 3 を返す
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：すべてのバイトが一致する場合、最後の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_AllBytesMatch_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xC3 });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xE4 });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xF0 });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region long LastIndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<char> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSequence で日本語文字（3 バイト）がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Japanese_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" の開始位置は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSequence でアラビア語文字（2 バイト）がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Arabic_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("أ")));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"أ" の開始位置は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSequence で複数のセグメントにまたがって日本語文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Japanese_AcrossMultipleSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("いう")));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'う', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 3 + 3 + 3 = 9
            Assert.Equal(9, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで先頭セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "a" は先頭セグメントの先頭 (インデックス 0)
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで中央セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'e', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"e" は 2 番目のセグメントでインデックス 1、全体では 3 + 1 = 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで末尾セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'i', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"i" は 3 番目のセグメントでインデックス 2、全体では 3 + 3 + 2 = 8
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスでセグメント境界に検索値が存在する場合 (ASCII)
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueAtSegmentBoundary_ASCII_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"d" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで日本語文字（3 バイト）がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_Japanese_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("えおか")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで日本語文字（3 バイト）が末尾セグメントに存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_Japanese_InThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'う', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"あいう" = 9 バイト
            // "う" は 3 番目のセグメントでバイトインデックス 6 (3 文字目)、全体では 3 + 3 + 6 = 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで複数の検索値が異なるセグメントに存在する場合 (最後に見つかる方)
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_MultipleValuesInDifferentSegments_ReturnsLastFoundIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'b', 'e', 'i' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "b" = インデックス 1、"e" = インデックス 4、"i" = インデックス 8
            // LastIndexOfAny なので最後に見つかる "i" のインデックス 8 を返す
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで空のセグメントをスキップする場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_EmptySegmentSkipped_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'g', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、空セグメントはスキップ、"g" は実質的に 2 番目のセグメント、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 1 つ目のセグメントのみが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_FirstSegmentEmpty_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 空セグメントはスキップ、"d" は実質的に先頭、インデックス 0
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 2 つ目のセグメントのみが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_SecondSegmentEmpty_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'g', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、空セグメントはスキップ、"g" は実質的に 2 番目のセグメント、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで末尾セグメントのみが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_LastSegmentEmpty_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'f', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"f" は 2 番目のセグメントでインデックス 2、全体では 3 + 2 = 5
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで全てが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_AllSegmentsEmpty_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 2 バイト文字（アラビア語）がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_Arabic_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("أبج")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("هـي")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"أ" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 1 バイト文字と 3 バイト文字が混在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_MixedAsciiAndJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あいう" = 9 バイト、"d" は 3 番目のセグメントの先頭、全体では 3 + 9 = 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで検索文字列が複数文字の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_MultipleSearchChars_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z', 'h' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "h" は 3 番目のセグメントでインデックス 1、全体では 3 + 3 + 1 = 7
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで先頭セグメントの末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueAtFirstSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "c" は 1 番目のセグメントでインデックス 2、全体ではインデックス 2
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで中央セグメントの末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueAtSecondSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'f', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"f" は 2 番目のセグメントでインデックス 2、全体では 3 + 2 = 5
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで中央セグメントの先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueAtSecondSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"d" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで末尾セグメントの先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ValueAtThirdSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<char>(new char[] { 'g', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"g" は 3 番目のセグメントの先頭、全体では 3 + 3 = 6
            Assert.Equal(6, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、3 バイト文字がソース中に存在しない場合、1 バイト文字の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'a' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した 'あ' (3 バイト) は "xa" 中に存在しないため、'a' の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'x' は "abcあいう" 中に存在せず、'あ' はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：セグメント境界をまたいで 3 バイト文字が存在し、1 バイト文字がソース中に存在しない場合、3 バイト文字の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ThreeByteValueAcrossSegments_ReturnsThreeByteValueIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("abc", "あいう");
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'x' は連結文字列 "abcあいう" 中に存在せず、'あ' はセグメント境界直後のバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：日本語（3 バイト）が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'こ', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：日本語（3 バイト）が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'は', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "こん" までで 6 バイト、"ち" を飛ばした 'は' はバイト位置 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：日本語（3 バイト）が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { '界', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "こんにちは世" までで 18 バイト
            Assert.Equal(18, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：アラビア語（2 バイト）が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'م', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：アラビア語（2 バイト）が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'ح', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "مر" までで 4 バイト
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ASCII・3 バイト・2 バイトが混在するソースで最後に出現する検索値を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_MixedCharacters_BoundaryCheck_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Aあم");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'M', 'あ', 'م' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // A = 1 バイト、あ = バイト位置 1、م = バイト位置 4。'M' は存在しないため最後に一致する 'م' の 4 を返す
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ASCII と日本語が混在するソースで日本語のバイト境界を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanChar_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ABC 日本語 DEF");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { '本', 'x' });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "ABC " = 4 バイト、"日" = 3 バイトなので '本' はバイト位置 7
            Assert.Equal(7, result);
        }

        #endregion

        #region long LastIndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<Rune> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSequence で 4 バイト絵文字がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Utf8StringSequence_Emoji4Byte_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" の開始位置は 3
            Assert.Equal(3, result);
        }


        /// <summary>
        /// LastIndexOfAny - Utf8StringSequence で 4 バイト絵文字がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Emoji4Byte_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" の開始位置は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSequence で日本語文字（3 バイト）がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Utf8StringSequence_Japanese_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" の開始位置は 3
            Assert.Equal(3, result);
        }


        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで先頭セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "a" は先頭セグメントの先頭 (インデックス 0)
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで中央セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('e'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"e" は 2 番目のセグメントでインデックス 1、全体では 3 + 1 = 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで末尾セグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('i'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"i" は 3 番目のセグメントでインデックス 2、全体では 3 + 3 + 2 = 8
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスでセグメント境界に検索値が存在する場合 (ASCII)
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueAtSegmentBoundary_ASCII_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"d" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで日本語文字（3 バイト）がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_Japanese_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("えおか")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで日本語文字（3 バイト）が末尾セグメントに存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_Japanese_InThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('う'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"あいう" = 9 バイト
            // "う" は 3 番目のセグメントでバイトインデックス 6 (3 文字目)、全体では 3 + 3 + 6 = 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで複数の検索値が異なるセグメントに存在する場合 (最後に見つかる方)
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_MultipleValuesInDifferentSegments_ReturnsLastFoundIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('b'), new Rune('e'), new Rune('i') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "b" = インデックス 1、"e" = インデックス 4、"i" = インデックス 8
            // LastIndexOfAny なので最後に見つかる "i" のインデックス 8 を返す
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで空のセグメントをスキップする場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_EmptySegmentSkipped_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('g'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、空セグメントはスキップ、"g" は実質的に 2 番目のセグメント、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 1 つ目のセグメントのみが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_FirstSegmentEmpty_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 空セグメントはスキップ、"d" は実質的に先頭、インデックス 0
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 2 つ目のセグメントのみが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_SecondSegmentEmpty_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('g'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、空セグメントはスキップ、"g" は実質的に 2 番目のセグメント、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで末尾セグメントのみが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_LastSegmentEmpty_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('f'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"f" は 2 番目のセグメントでインデックス 2、全体では 3 + 2 = 5
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで全てが空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_AllSegmentsEmpty_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 2 バイト文字（アラビア語）がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_Arabic_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("أبج")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("هـي")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('أ'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"أ" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 1 バイト文字と 3 バイト文字が混在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_MixedAsciiAndJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あいう" = 9 バイト、"d" は 3 番目のセグメントの先頭、全体では 3 + 9 = 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで検索文字列が複数 Rune の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_MultipleSearchRunes_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z'), new Rune('h') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "h" は 3 番目のセグメントでインデックス 1、全体では 3 + 3 + 1 = 7
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで先頭セグメントの末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueAtFirstSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "c" は 1 番目のセグメントでインデックス 2、全体ではインデックス 2
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで中央セグメントの末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueAtSecondSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('f'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"f" は 2 番目のセグメントでインデックス 2、全体では 3 + 2 = 5
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで中央セグメントの先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueAtSecondSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"d" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで末尾セグメントの先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_ValueAtThirdSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('g'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"g" は 3 番目のセグメントの先頭、全体では 3 + 3 = 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 4 バイト絵文字がセグメント境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_Emoji4Byte_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" は 2 番目のセグメントの先頭、全体ではインデックス 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringBuilder で作成した 3 セグメントのシーケンスで 4 バイト絵文字が末尾セグメントに存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_3Segments_Utf8StringBuilder_ReadOnlySpanRune_Emoji4Byte_InThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"def" = 3 バイト、"😀" は 3 番目のセグメントの先頭、全体では 3 + 3 = 6
            Assert.Equal(6, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの Rune と 1 バイトの Rune を指定し、3 バイトの Rune がソース中に存在しない場合、1 バイトの Rune の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeByteAndOneByteRune_ThreeByteRuneAbsent_ReturnsOneByteRuneIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('a') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した Rune('あ') (3 バイト) は "xa" 中に存在しないため、Rune('a') の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：日本語（3 バイト）の Rune が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('こ'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：日本語（3 バイト）の Rune が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('は'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'は' はバイト位置 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：日本語（3 バイト）の Rune が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_JapaneseAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('界'), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // '界' はバイト位置 18
            Assert.Equal(18, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：アラビア語（2 バイト）の Rune が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x0645), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：アラビア語（2 バイト）の Rune が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x062D), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "مر" までで 4 バイト
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：4 バイト絵文字の Rune が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmojisAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：4 バイト絵文字の Rune が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmojisInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F601), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 先頭の絵文字が 4 バイトなので '😁' はバイト位置 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：4 バイト絵文字の Rune が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_EmojisAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // '😂' はバイト位置 8
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ASCII・3 バイト・2 バイト・4 バイトが混在するソースで最後に出現する Rune を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_MixedCharacters_BoundaryCheck_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Aあم😀");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('M'), new Rune('あ'), new Rune(0x1F600) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // A = 1 バイト、あ = バイト位置 1、م = バイト位置 4、😀 = バイト位置 6。'M' は存在しないため最後に一致する 😀 の 6 を返す
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の絵文字の中から最後に出現したものを返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_MultipleEmojis_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune(0x1F600), new Rune('x') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 😀 = バイト位置 0、😂 = バイト位置 8。LastIndexOfAny なので最後の位置 8 を返す
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの Rune を 2 つ指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_ReadOnlySpanRune_ThreeByteAndOneByteRune_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var sequence = new Utf8StringSequence(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('う') });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'あ' = バイト位置 3、'う' = バイト位置 9。LastIndexOfAny なので最後の位置 9 を返す
            Assert.Equal(9, result);
        }

        #endregion

        #region long LastIndexOfAny(this Utf8StringSequence self, params ReadOnlySpan<Utf8StringMemory> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence();
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'x' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'f' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央のセグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueInMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 最初のセグメントが 2 バイト、2 番目のセグメントの 'c' はインデックス 2
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'b' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] 
            { 
                new Utf8StringMemory(new byte[] { (byte)'b' }), 
                new Utf8StringMemory(new byte[] { (byte)'x' }) 
            });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 3 に存在し、最後の出現は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一セグメントの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SingleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' }));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空のセグメントが含まれる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'c' }));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 3 + 3 + 3 = 9
            Assert.Equal(9, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var sequence = builder.AsStringSequence();
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultipleMultibyteValues_ReturnsLastOccurrence()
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
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 3、"う" = 位置 9、"お" = 位置 15
            Assert.Equal(15, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var sequence = new Utf8StringSequence(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }


        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が自身と同じ先頭バイトを後続に持つ場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_RepeatedFirstByteInValue_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("ll")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "hello" の 2 番目と 3 番目が 'l' だが、"ll" が一致するのは位置 2 のみ
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースより長い検索値が指定され、後続の短い検索値が先頭に存在する場合、短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueLongerThanSource_ShorterValueAtStart_ReturnsShorterValueIndex()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("ac"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("zzzzz"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ac"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "zzzzz" (5 バイト) は "ac" (2 バイト) より長いため一致せず、"ac" の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：セグメント境界をまたいで重複する検索値が現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_OverlappingValueAcrossSegments_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "ab", "a");
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 連結すると "ababa" であり、"aba" は 0 番目と 2 番目に重複して出現するため最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が空リストの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var anyOf = Array.Empty<Utf8StringMemory>();

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭付近に検索値が存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueAtStart_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😀😁" はバイト位置 0、"😁😂😃🐰" はバイト位置 4 に出現するため最後の位置 4 を返す
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：中央に検索値が存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueInMiddle_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😁😂" はバイト位置 4、"😂😃" はバイト位置 8 に出現するため最後の位置 8 を返す
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：末尾に検索値が存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueAtEnd_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😃🐰" はバイト位置 12、"🐰" はバイト位置 16 に出現するため最後の位置 16 を返す
            Assert.Equal(16, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：どの検索値も存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("y")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("z"))
            });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値の中で 2 つ目が先に現れる場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SecondSearchValueFoundFirst_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xabc"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" はバイト位置 0、"a" はバイト位置 1 に出現するため最後の位置 1 を返す
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一の検索値が見つかる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SingleSearchValue_Found_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("l")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 'l' はバイト位置 2 と 3 に出現するため最後の位置 3 を返す
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース全体と一致し、位置 0 を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_IndexZero_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("a")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：1 バイトのソースで 1 バイトの検索値が一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("b")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：マルチバイト文字の検索値が見つかる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultiByteUtf8String_Found_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello 世界"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("世界")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "Hello " = 6 バイトなので "世界" の開始位置は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値の一部だけが一致する場合は一致しないものとして扱う
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("abcd")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：3 セグメントで末尾セグメント先頭（セグメント境界）の検索値を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(new byte[] { (byte)'e' }) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで複数の検索値が異なるセグメントに存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_MultipleValues_LastMatchInSegment3_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'c' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'e' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は存在せず、"c" = 2、"e" = 4。LastIndexOfAny なので最後の位置 4 を返す
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：3 セグメントで検索値が空リストの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = Array.Empty<Utf8StringMemory>();

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで 4 バイト UTF-8 文字がセグメント境界に分散している場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_MultiByteUtf8AtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { 0xF0, 0x9F },
                new byte[] { 0x98, 0x80, (byte)'c' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(new byte[] { 0xF0, 0x9F, 0x98, 0x80 }) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 4 バイトの絵文字 (😀) はバイト位置 2 から 2 つのセグメントにまたがって存在する
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 1 つ目と 2 つ目のセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_SearchValueSpansSegment1EndAndSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("bc")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "bc" はセグメント境界をまたいでバイト位置 1 に存在する
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 2 つ目と 3 つ目のセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_SearchValueSpansSegment2EndAndSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("de")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "de" はセグメント境界をまたいでバイト位置 3 に存在する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：各セグメントが 1 バイトずつのシーケンスで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_EachSegmentOneByte_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a' },
                new byte[] { (byte)'b' },
                new byte[] { (byte)'c' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(new byte[] { (byte)'b' }) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで 2 つの検索値のうち 2 つ目が先に現れる場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_ThreeSegments_TwoSearchValues_SecondValueFoundFirst_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は存在しないため "a" の位置 0 が返る
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が空の場合、ソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValue_ReturnsSourceLength()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Array.Empty<byte>()) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // string.LastIndexOf("") が文字数を返すのと同様、バイト長である 3 を返す
            Assert.Equal(3L, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：1 つ目の検索値が空文字列の場合、他の検索値より先に見つかってもソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueAsFirstValue_ReturnsSourceLength()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(3L, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：2 つ目の検索値が空文字列の場合、1 つ目が位置 2 で一致してもソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueAsSecondValue_ReturnsSourceLength()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcabc"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ca"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "ca" は位置 2 と 5 で一致するが、空文字列が存在するためソースのバイト長 6 が返る
            Assert.Equal(6L, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空文字列以外の検索値が一致しない場合でも、空文字列によりソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueWithNonMatchingValues_ReturnsSourceLength()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var search3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("qq"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(3L, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空文字列の検索値が複数ある場合、ソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_MultipleEmptySearchValues_ReturnsSourceLength()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var search3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(3L, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空のシーケンスに空文字列の検索値を指定した場合、0 を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySequenceWithEmptySearchValue_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(Array.Empty<byte>());
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // ソースのバイト長が 0 なので 0 が返る
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：複数セグメントのシーケンスでも空文字列の検索値によりソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValueInMultiSegmentSequence_ReturnsSourceLength()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("zz"));
            var search2 = new Utf8StringMemory(Array.Empty<byte>());
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 連結後のソースは 6 バイトなので 6 が返る
            Assert.Equal(6L, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空文字列を含む検索値の組は、<see cref="string.LastIndexOf(string)"/> と同じ位置をバイト単位で返す
        /// </summary>
        [Theory]
        [InlineData("")]
        [InlineData("a")]
        [InlineData("abc")]
        [InlineData("あいう")]
        [InlineData("😀😁")]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMemoryArray_EmptySearchValue_MatchesStringByteLength(string source)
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
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // string.LastIndexOf("") は文字数のインデックスを返すが、LastIndexOfAny はバイト単位のインデックスを返す
            Assert.Equal((long)Encoding.UTF8.GetByteCount(source), result);
        }

        #endregion

        #region long LastIndexOfAny(this Utf8StringSequence self, Utf8SearchValues searchValues)

        /// <summary>
        /// LastIndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'x' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'f' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央のセグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueInMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 最初のセグメントが 2 バイト、2 番目のセグメントの 'c' はインデックス 2
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'b' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 3 に存在し、最後の出現は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一セグメントの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_SingleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' }));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空のセグメントが含まれる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_EmptySegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'c' }));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 3 + 3 + 3 = 9
            Assert.Equal(9, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_MultipleMultibyteValues_ReturnsLastOccurrence()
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
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 3、"う" = 位置 9、"お" = 位置 15
            Assert.Equal(15, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var sequence = new Utf8StringSequence(input);
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭と中央の両方に検索値が存在する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueAtStart_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😀😁" は 0、"😁😂😃🐰" は 4 に出現するため、最後の位置 4 を返す
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：中央に複数の検索値が存在する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueInMiddle_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😁😂" は 4、"😂😃" は 8 に出現するため、最後の位置 8 を返す
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：末尾に複数の検索値が存在する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😃🐰" は 12、"🐰" は 16 に出現するため、最後の位置 16 を返す
            Assert.Equal(16, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一バイトのシーケンスに検索値が存在しない場合、-1 を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2, search3 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値のうち 2 番目の方が先頭に現れる場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_SecondSearchValueFoundFirst_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は 0、"a" は 1 に出現するため、最後の位置 1 を返す
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一の検索値が複数回出現する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_SingleSearchValue_Found_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 'l' は 2 と 3 に出現するため、最後の位置 3 を返す
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：インデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_MultiByteUtf8String_Found_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "Hello " は 6 バイト
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソースより長く部分一致のみの場合、-1 を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：3 セグメントで末尾セグメント先頭（セグメント境界）の検索値を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(new byte[] { (byte)'e' }) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで複数の検索値が異なるセグメントに存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_MultipleValues_LastMatchInSegment3_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'c' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'e' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2, search3 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は存在せず、"c" = 2、"e" = 4。LastIndexOfAny なので最後の位置 4 を返す
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで 4 バイト UTF-8 文字がセグメント境界に分散している場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_MultiByteUtf8AtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { 0xF0, 0x9F },
                new byte[] { 0x98, 0x80, (byte)'c' });
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(new byte[] { 0xF0, 0x9F, 0x98, 0x80 }) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 4 バイトの絵文字 (😀) はバイト位置 2 から 2 つのセグメントにまたがって存在する
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 1 つ目と 2 つ目のセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_SearchValueSpansSegment1EndAndSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("bc")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "bc" はセグメント境界をまたいでバイト位置 1 に存在する
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 2 つ目と 3 つ目のセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_SearchValueSpansSegment2EndAndSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("de")) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "de" はセグメント境界をまたいでバイト位置 3 に存在する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：各セグメントが 1 バイトずつのシーケンスで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_EachSegmentOneByte_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a' },
                new byte[] { (byte)'b' },
                new byte[] { (byte)'c' });
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(new byte[] { (byte)'b' }) });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで 2 つの検索値のうち 2 つ目が先に現れる場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValues_ThreeSegments_TwoSearchValues_SecondValueFoundFirst_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は存在しないため "a" の位置 0 が返る
            Assert.Equal(0, result);
        }

        #endregion

        #region long LastIndexOfAny(this Utf8StringSequence self, Utf8SearchValues searchValues) - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// LastIndexOfAny - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'x' })));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'f' })));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央のセグメントに検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueInMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 最初のセグメントが 2 バイト、2 番目のセグメントの 'c' はインデックス 2
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'b' },
                new byte[] { (byte)'e', (byte)'f' });
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            ));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 3 に存在し、最後の出現は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一セグメントの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SingleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' }));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：空のセグメントが含まれる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_EmptySegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));
            builder.Append(new Utf8StringMemory(new byte[] { (byte)'c' }));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう")));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("う"))));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 3 + 3 + 3 = 9
            Assert.Equal(9, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var sequence = builder.AsStringSequence();
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultipleMultibyteValues_ReturnsLastOccurrence()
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
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 3、"う" = 位置 9、"お" = 位置 15
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var sequence = new Utf8StringSequence(input);
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("aba"))));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭と中央の両方に検索値が存在する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueAtStart_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😀😁" は 0、"😁😂😃🐰" は 4 に出現するため、最後の位置 4 を返す
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：中央に複数の検索値が存在する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueInMiddle_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😁😂" は 4、"😂😃" は 8 に出現するため、最後の位置 8 を返す
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：末尾に複数の検索値が存在する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "😃🐰" は 12、"🐰" は 16 に出現するため、最後の位置 16 を返す
            Assert.Equal(16, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一バイトのシーケンスに検索値が存在しない場合、-1 を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2, search3));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値のうち 2 番目の方が先頭に現れる場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SecondSearchValueFoundFirst_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は 0、"a" は 1 に出現するため、最後の位置 1 を返す
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一の検索値が複数回出現する場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SingleSearchValue_Found_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 'l' は 2 と 3 に出現するため、最後の位置 3 を返す
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：インデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_MultiByteUtf8String_Found_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "Hello " は 6 バイト
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソースより長く部分一致のみの場合、-1 を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：3 セグメントで末尾セグメント先頭（セグメント境界）の検索値を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'e' })));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで複数の検索値が異なるセグメントに存在する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_MultipleValues_LastMatchInSegment3_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'c' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'e' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2, search3));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は存在せず、"c" = 2、"e" = 4。LastIndexOfAny なので最後の位置 4 を返す
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで 4 バイト UTF-8 文字がセグメント境界に分散している場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_MultiByteUtf8AtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { 0xF0, 0x9F },
                new byte[] { 0x98, 0x80, (byte)'c' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { 0xF0, 0x9F, 0x98, 0x80 })));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // 4 バイトの絵文字 (😀) はバイト位置 2 から 2 つのセグメントにまたがって存在する
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 1 つ目と 2 つ目のセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_SearchValueSpansSegment1EndAndSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("bc"))));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "bc" はセグメント境界をまたいでバイト位置 1 に存在する
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 2 つ目と 3 つ目のセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_SearchValueSpansSegment2EndAndSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("de"))));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "de" はセグメント境界をまたいでバイト位置 3 に存在する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：各セグメントが 1 バイトずつのシーケンスで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_EachSegmentOneByte_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a' },
                new byte[] { (byte)'b' },
                new byte[] { (byte)'c' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'b' })));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 セグメントで 2 つの検索値のうち 2 つ目が先に現れる場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8SearchValuesFromMultiSpan_ThreeSegments_TwoSearchValues_SecondValueFoundFirst_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence(
                new byte[] { (byte)'a', (byte)'b' },
                new byte[] { (byte)'c', (byte)'d' },
                new byte[] { (byte)'e', (byte)'f' });
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            // "x" は存在しないため "a" の位置 0 が返る
            Assert.Equal(0, result);
        }

        #endregion

        #region long LastIndexOfAny(in this Utf8StringSequence source, Utf8StringMultiSpan searchValues)

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が末尾にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var sequence = ToSequence("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("de"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が先頭にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var sequence = ToSequence("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("xy"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("xxabcyy");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("qrs"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一の検索値が複数回出現する場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultipleOccurrences_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = ToSequence("abcabcabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "abc" は 0, 3, 6 に出現し、最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値のうち最も後ろの出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultipleSearchValues_ReturnsLastPositionAcrossValues()
        {
            // Arrange
            var sequence = ToSequence("zzabzzcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("cd"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "ab" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 1 つだけの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var sequence = ToSequence("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ll"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultiByteUtf8String_Found()
        {
            // Arrange
            var sequence = ToSequence("Hello 世界");
            var searchValues = new Utf8StringMultiSpan(ToSpan("世界"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "Hello " は 6 バイト
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：4 バイトの絵文字を含む検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_FourByteEmoji_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = ToSequence("😀😁🐰😂😃");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😁"), ToSpan("😂😃"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "😁" = 位置 4、"😂😃" = 位置 12 のうち最後は 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：ASCII と複数バイト文字が混在する検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MixedAsciiAndMultiByte_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = ToSequence("ab😀cd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😀"), ToSpan("cd"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "😀" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一の検索値を重複指定した場合に最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_DuplicateSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = ToSequence("abab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("ab"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：上限の 16 個の検索値を指定し最後の検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SixteenSearchValues_LastValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("hello Gx");
            var searchValues = new Utf8StringMultiSpan(
                ToSpan("0x"), ToSpan("1x"), ToSpan("2x"), ToSpan("3x"),
                ToSpan("4x"), ToSpan("5x"), ToSpan("6x"), ToSpan("7x"),
                ToSpan("8x"), ToSpan("Ax"), ToSpan("Bx"), ToSpan("Cx"),
                ToSpan("Dx"), ToSpan("Ex"), ToSpan("Fx"), ToSpan("Gx"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一位置に一致する長さの異なる検索値を指定した場合に位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_OverlappingValuesAtSamePosition_ReturnsPosition()
        {
            // Arrange
            var sequence = ToSequence("abcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("abcd"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭バイトが同一で長さが異なる検索値のうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SameStartByteShorterValueMatches_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("aXbaXc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は "abc" には一致しないが "a" には一致する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("x"), ToSpan("y"), ToSpan("z"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：空のシーケンスを検索対象にした場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("b"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも設定されていない（default）場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = default(Utf8StringMultiSpan);

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値の先頭バイトが一致しても後続が一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_StartByteMatchesButRemainderDiffers_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("aXb");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：すべての検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_AllSearchValuesLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("ab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcd"), ToSpan("abef"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：単一バイトのソースで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToSequence("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("b"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一バイトのソースと検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SingleByteSourceAndValue_ReturnsZero()
        {
            // Arrange
            var sequence = ToSequence("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースの最終バイトが一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MatchAtLastByteOfSource_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("c"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースと検索値が完全に一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SourceEqualsSearchValue_ReturnsZero()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾に先頭バイトだけが残って後続バイトが不足する場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_StartByteAtEndWithInsufficientRemainingBytes_ReturnsEarlierMatch()
        {
            // Arrange
            var sequence = ToSequence("abca");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は残り 1 バイトで "abc" に一致しないため、位置 0 を返す
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾が検索値の部分一致の場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_PartialMatchAtEnd_ReturnsEarlierFullMatch()
        {
            // Arrange
            var sequence = ToSequence("xxabcab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値の長さ上限（255 バイト）が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MaxSearchValueLength255Bytes_Found()
        {
            // Arrange
            var searchValue = new string('a', 255);
            var sequence = ToSequence("z" + searchValue);
            var searchValues = new Utf8StringMultiSpan(ToSpan(searchValue));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：一致がセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MatchSpanningSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("abca", "bc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 連結結果 "abcabc" の最後の "abc" は位置 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：一致が 3 つのセグメントをまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MatchSpanningThreeSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("bcde"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭と末尾のセグメントに一致がある場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MatchInFirstAndLastSegments_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：空のセグメントを含むシーケンスでも位置がずれない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EmptySegmentInSequence_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", string.Empty, "c");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：複数セグメントのシーケンスに検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_MultiSegmentValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "cd", "ef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("xyz"), ToSpan("qa"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：空の検索値を指定した場合、検索値の構築時に ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_EmptySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            // Utf8StringMultiSpan は空のスパンを保持できないため、LastIndexOfAny に渡す検索値の生成時点で拒否される
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(string.Empty));
                sequence.LastIndexOfAny(searchValues);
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
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SearchValueLongerThan255Bytes_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var tooLong = new string('a', 256);
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(tooLong));
                sequence.LastIndexOfAny(searchValues);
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
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SecondSearchValueEmpty_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sequence = ToSequence("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan(string.Empty));
                sequence.LastIndexOfAny(searchValues);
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
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var sequence = ToSequence("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("lll"), ToSpan("o"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = ToSequence("ababa");
            var searchValues = new Utf8StringMultiSpan(ToSpan("aba"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = ToSequence("abcあいう");
            var searchValues = new Utf8StringMultiSpan(ToSpan("あ"), ToSpan("x"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }


        /// <summary>
        /// LastIndexOfAny - 境界値：セグメント境界をまたいで重複する検索値が現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_OverlappingValueAcrossSegments_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "ab", "a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("aba"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 連結すると "ababa" であり、"aba" は 0 番目と 2 番目に重複して出現するため最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値のうち 2 番目の方が先に現れる場合、最後に一致する位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_SecondSearchValueFoundFirst_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var sequence = ToSequence("xabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("x"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "x" は 0、"abc" は 1 に出現するため、最後の位置 1 を返す
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭バイトが一致しても後続が一致しない場合、後に現れる完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_RepeatedStartByteFindsLaterFullMatch_ReturnsLastIndex()
        {
            // Arrange
            var sequence = ToSequence("aXabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 位置 0 の 'a' は後続が一致しないため、完全一致する位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値が異なる位置で一致する場合、最も後ろの位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_LatestPositionAcrossValuesWins_ReturnsLastIndex()
        {
            // Arrange
            var sequence = ToSequence("zzabzzcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("cd"), ToSpan("ab"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // "ab" は 2、"cd" は 6 に出現するため、最も後ろの位置 6 を返す
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：先頭で検索値と部分一致し、後に完全一致する場合、完全一致の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequence_Utf8StringMultiSpan_PartialMatchAtStart_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("ab", "abcxx");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            // 連結すると "ababcxx"。位置 0 は "aba" で一致しないため、完全一致する位置 2 が返る
            Assert.Equal(2, result);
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
        /// LastIndexOfAny - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("xy", 0L)]
        [InlineData("あ", 0L)]
        public void LastIndexOfAny_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var anyOf = new char[] { 'あ', 'x' };

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("xy", 0L)]
        [InlineData("あ", 0L)]
        public void LastIndexOfAny_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var anyOf = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("xy", 0L)]
        [InlineData("abcdefgh", 0L)]
        public void LastIndexOfAny_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { ToMemory("abcdefgh"), ToMemory("x") });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数セグメントのシーケンスで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Fact]
        public void LastIndexOfAny_ReadOnlySpanUtf8StringMemory_MultiSegmentFirstValueLongerThanTarget_SecondValueMatches()
        {
            // Arrange
            var sequence = ToMultiSegmentSequence("x", "y");
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { ToMemory("abcdefgh"), ToMemory("x") });

            // Act
            var result = sequence.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(0L, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("xy", 0L)]
        [InlineData("abcdefgh", 0L)]
        public void LastIndexOfAny_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var searchValues = new Utf8SearchValues([ToMemory("abcdefgh"), ToMemory("x")]);

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringMultiSpanで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0L)]
        [InlineData("qx", 1L)]
        [InlineData("xy", 0L)]
        [InlineData("abcdefgh", 0L)]
        public void LastIndexOfAny_Utf8StringMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string source, long expected)
        {
            // Arrange
            var sequence = ToSequence(source);
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcdefgh"), ToSpan("x"));

            // Act
            var result = sequence.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        #endregion

    }
}
