using System;
using System.Buffers;
using System.Text;
using System.Text.Unicode;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.IndexOfAny メソッドの単体テスト
    /// </summary>
    public class IndexOfAnyTests
    {
        #region int IndexOfAny(this Utf8StringMemory self, SearchValues<byte> anyOf)

        /// <summary>
        /// IndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値が存在する場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_MultipleValues_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'b', (byte)'d' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値（順序逆）が存在する場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_MultipleValuesReversed_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'d', (byte)'b', (byte)'c' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0 }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 127 }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 255 }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(Array.Empty<byte>()));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 重複する検索値の場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_DuplicateValues_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - すべてのバイトが一致する場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_AllBytesMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xC3 }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xE4 }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_SearchValuesByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xF0 }));

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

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

        #region int IndexOfAny(this Utf8StringSpan self, SearchValues<byte> anyOf)

        /// <summary>
        /// IndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0 }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 127 }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 255 }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(Array.Empty<byte>()));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 重複する検索値の場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_DuplicateValues_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - すべてのバイトが一致する場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_AllBytesMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xC3 }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xE4 }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_SearchValuesByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xF0 }));

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region int IndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// IndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 単一のバイト値を指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValue_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数のバイト値（順序逆）を指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_MultipleValuesReversed_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'d', (byte)'b', (byte)'c' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0 });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 127 });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 255 });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(Array.Empty<byte>());

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 重複する検索値の場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_DuplicateValues_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - すべてのバイトが一致する場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_AllBytesMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xC3 });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xE4 });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xF0 });

            // Act
            var result = memory.IndexOfAny(searchValues);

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

        #region int IndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// IndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0 });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 127 });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 255 });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(Array.Empty<byte>());

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 重複する検索値の場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_DuplicateValues_ReturnsFirstMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - すべてのバイトが一致する場合、0 を返す
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_AllBytesMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xC3 });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xE4 });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xF0 });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region int IndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<char> anyOf)

        /// <summary>
        /// IndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の文字を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_MultipleChars_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'b', 'd' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の文字（順序逆）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_MultipleCharsReversed_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'd', 'b', 'c' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'こ', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'は', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<char>(new char[] { '界', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'م', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'ح', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 混合文字（ASCII、日本語、アラビア語）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم");
            var memory = new Utf8StringMemory(input);
            // 各文字のインデックス：A=0, あ=1,  =2, م=3
            var searchValues = new ReadOnlySpan<char>(new char[] { 'M', 'あ', 'م' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語の境界値（文字の中間バイト位置）で検索した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanChar_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ABC 日本語 DEF");
            var memory = new Utf8StringMemory(input);
            // "本" はバイトインデックス 7（文字インデックス 5）
            var searchValues = new ReadOnlySpan<char>(new char[] { '本', 'x' });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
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

        #endregion

        #region int IndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<char> anyOf)

        /// <summary>
        /// IndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'こ', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'は', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<char>(new char[] { '界', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'م', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'ح', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 混合文字（ASCII、日本語、アラビア語）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم");
            var span = new Utf8StringSpan(input);
            // 各文字のインデックス：A=0, あ=1,  =2, م=3
            var searchValues = new ReadOnlySpan<char>(new char[] { 'M', 'あ', 'م' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語の境界値（文字の中間バイト位置）で検索した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ABC 日本語 DEF");
            var span = new Utf8StringSpan(input);
            // "本" はバイトインデックス 7（文字インデックス 5）
            var searchValues = new ReadOnlySpan<char>(new char[] { '本', 'x' });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }

        #endregion

        #region int IndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<Rune> anyOf)

        /// <summary>
        /// IndexOfAny - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_MultipleRunes_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('b'), new Rune('d') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の Rune（順序逆）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_MultipleRunesReversed_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcd");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('d'), new Rune('b'), new Rune('c') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('こ'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('は'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('界'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('م'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('ح'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_EmojisAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_EmojisInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var memory = new Utf8StringMemory(input);
            // "😁" は 4 バイト文字、バイトインデックス 4（文字インデックス 1）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F601), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_EmojisAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var memory = new Utf8StringMemory(input);
            // "😂" は 4 バイト文字、バイトインデックス 8（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// IndexOfAny - 混合文字（ASCII、日本語、アラビア語、絵文字）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト) + 絵文字 (4 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم😀");
            var memory = new Utf8StringMemory(input);
            // 各文字のバイトインデックス：A=0, あ=1,  =2, م=5,  =6, 😀=8
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('M'), new Rune('あ'), new Rune(0x1F600) });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語の境界値（文字の中間バイト位置）で検索した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ABC 日本語 DEF");
            var memory = new Utf8StringMemory(input);
            // "本" はバイトインデックス 7（文字インデックス 5）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('本'), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の絵文字を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_ReadOnlySpanRune_MultipleEmojis_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃");
            var memory = new Utf8StringMemory(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune(0x1F600), new Rune('x') });

            // Act
            var result = memory.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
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

        #endregion

        #region int IndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<Rune> anyOf)

        /// <summary>
        /// IndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('こ'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('は'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('界'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('م'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('ح'), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmojisAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmojisInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            // "😁" は 4 バイト文字、バイトインデックス 4（文字インデックス 1）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F601), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 絵文字（4 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmojisAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            // "😂" は 4 バイト文字、バイトインデックス 8（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// IndexOfAny - 混合文字（ASCII、日本語、アラビア語、絵文字）の境界値チェック
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト) + 絵文字 (4 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم😀");
            var span = new Utf8StringSpan(input);
            // 各文字のバイトインデックス：A=0, あ=1,  =2, م=5,  =6, 😀=8
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('M'), new Rune('あ'), new Rune(0x1F600) });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の絵文字を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_ReadOnlySpanRune_MultipleEmojis_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.IndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int IndexOfAny(this Utf8StringMemory self, params ReadOnlySpan<Utf8StringMemory> anyOf)

        /// <summary>
        /// IndexOfAny - 空の検索リストを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var anyOf = Array.Empty<Utf8StringMemory>();
        
            // Act
            var result = memory.IndexOfAny(anyOf);
        
            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringMemory を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_MultiByteUtf8String_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8StringMemoryArray_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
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

        #endregion

        #region int IndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<Utf8StringMemory> anyOf)

        /// <summary>
        /// IndexOfAny - 空の検索リストを指定した場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var anyOf = Array.Empty<Utf8StringMemory>();

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2, search3 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringSpan を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultiByteUtf8String_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int IndexOfAny(this Utf8StringMemory self, Utf8SearchValues searchValues)

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new Utf8SearchValues([search1, search2, search3]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringMemory を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues([search1, search2]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_MultiByteUtf8String_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringMemory_Utf8SearchValues_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues([search]);

            // Act
            var result = memory.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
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

        #endregion

        #region int IndexOfAny(this Utf8StringSpan self, Utf8SearchValues searchValues)

        /// <summary>
        /// IndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂😃🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀😁"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😂😃"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😁😂"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃🐰");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🐰"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("😃🐰"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// IndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'y' });
            var search3 = new Utf8StringMemory(new byte[] { (byte)'z' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2, search3 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 空の Utf8StringSpan を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数の検索値の中で最初に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_SecondSearchValueFoundFirst_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値としてインデックス 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_IndexZero_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOfAny - 複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_MultiByteUtf8String_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 世界");
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result); // "Hello " は 6 バイト
        }

        /// <summary>
        /// IndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpan_Utf8SearchValues_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = span.IndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

    }
}
