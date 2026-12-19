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

        #endregion

    }
}
