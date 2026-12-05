using System;
using System.Buffers;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.IndexOf メソッドの単体テスト
    /// </summary>
    public class IndexOfTests
    {
        #region int IndexOf(this Utf8StringMemory self, byte value)

        /// <summary>
        /// IndexOf - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'z';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 重複した検索値が存在する場合、最初のインデックスを返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_DuplicateValues_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOf - 単一要素で一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_SingleElementMatch_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一要素で不一致の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_SingleElementNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            byte value = 0;

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 境界値 255 が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Value255_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region long IndexOf(this Utf8StringSequence self, byte value)

        /// <summary>
        /// IndexOf - Utf8StringSequence で空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'a';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'c';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'c';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'z';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で重複した検索値が存在する場合、最初のインデックスを返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_DuplicateValues_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'b';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var sequence = new Utf8StringSequence(input);
            byte value = 0;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var sequence = new Utf8StringSequence(input);
            byte value = 255;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が先頭セグメントの先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueAtFirstSegmentStart_ReturnsZero()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'a';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が先頭セグメントの末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueAtFirstSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'b';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が中央セグメントの先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueAtMiddleSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'c';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が中央セグメントの末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueAtMiddleSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'d';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が末尾セグメントの先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueAtLastSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'e';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が末尾セグメントの末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueAtLastSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'f';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'z';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、重複した検索値が存在する場合、最初のインデックスを返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_DuplicateValues_ReturnsFirstIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'b' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'b', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'b';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、境界値 0 が先頭セグメントに存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueZeroInFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { 0, (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = 0;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、境界値 0 が中央セグメントに存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueZeroInMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { 0, (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = 0;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、境界値 0 が末尾セグメントに存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueZeroInLastSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { 0, (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = 0;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、境界値 255 が先頭セグメントに存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_Value255InFirstSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', 255 }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = 255;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、境界値 255 が中央セグメントに存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_Value255InMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', 255 }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = 255;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、境界値 255 が末尾セグメントに存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_Value255InLastSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', 255 }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = 255;

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、セグメント境界直前に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            byte value = (byte)'d';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、セグメント境界直後に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueJustAfterSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'e';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、各セグメントが異なる長さの場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_DifferentSegmentLengths_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'b', (byte)'c', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'d';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// 3 つのセグメントを持つ Utf8StringSequence で、検索値が中央セグメントの中央に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_3Segments_ValueInMiddleOfMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }));
            var segment2 = segment1.Append(new Utf8StringMemory(new byte[] { (byte)'c', (byte)'x', (byte)'d' }));
            var segment3 = segment2.Append(new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' }));
            var sequence = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            byte value = (byte)'x';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, byte value)

        /// <summary>
        /// IndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'z';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で重複した検索値が存在する場合、最初のインデックスを返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_DuplicateValues_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'b';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var span = new Utf8StringSpan(input);
            byte value = 0;

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var span = new Utf8StringSpan(input);
            byte value = 255;

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, char value)

        /// <summary>
        /// IndexOf - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 先頭に ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_AtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 中央に ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            char value = 'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 末尾に ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            char value = 'c';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - ASCII 文字が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            char value = 'z';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 重複した文字が存在する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_Duplicate_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'a', (byte)'c', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（ラテン付加記号）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_TwoByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("café");
            var memory = new Utf8StringMemory(input);
            char value = 'é'; // 2 バイト文字

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            char value = 'に'; // 3 バイト文字

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(6, result); // "こ" は 0-2 バイト、"ん" は 3-5 バイト、"に" は 6-8 バイト
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            char value = 'x';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var memory = new Utf8StringMemory(input);
            char value = '世';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）が末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_ThreeByteUtf8_AtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            char value = '界';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_TwoByteArabic_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            char value = 'ر'; // 2 バイト文字

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result); // "م" は 0-1 バイト、"ر" は 2-3 バイト目
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_TwoByteArabic_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("عالم");
            var memory = new Utf8StringMemory(input);
            char value = 'ع';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_SingleChar_Matches()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリで一致しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Char_SingleChar_NotMatches_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            char value = 'b';

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region long IndexOf(this Utf8StringSequence self, char value)

        /// <summary>
        /// IndexOf - 日本語文字（3 バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseChar_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            char value = '世'; // 3 バイト文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(15, result); // "こんにちは" は 15 バイト（5 文字×3 バイト）、"世" は 16 バイト目から
        }

        /// <summary>
        /// IndexOf - アラビア語文字（2 バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ArabicChar_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var sequence = new Utf8StringSequence(input);
            char value = 'ع'; // 2 バイト文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(17, result); // "مرحبا" は 10 バイト、" " は 1 バイト、"بالعالم" は 11 バイト、"ع" は 18 バイト目から
        }

        /// <summary>
        /// IndexOf - 日本語文字が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseCharNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            char value = 'x'; // 存在しない文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseCharAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var sequence = new Utf8StringSequence(input);
            char value = '世'; // 先頭の 3 バイト文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseCharAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            char value = '界'; // 末尾の 3 バイト文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - アラビア語文字が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ArabicCharAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("عالم مرحبا");
            var sequence = new Utf8StringSequence(input);
            char value = 'ع'; // 先頭の 2 バイト文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - アラビア語文字が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ArabicCharAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var sequence = new Utf8StringSequence(input);
            char value = 'ل'; // 末尾近くの 2 バイト文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で先頭に検索文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_CharAtStart_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("bc"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'a';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で中央セグメントに検索文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_CharInMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cde"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("fgh"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'e'; // セグメント 2 の 3 文字目（全体で 5 バイト目）

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で末尾セグメントに検索文字が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_CharInLastSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'i'; // セグメント 3 の 3 文字目（全体で 8 バイト目）

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で検索文字が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_CharNotFound_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'z';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で空のセグメントを挟んだ場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_WithEmptySegment_CharFound_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Array.Empty<byte>());
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cd"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'c';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で日本語文字（3 バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_JapaneseChar_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("こん"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("にち"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("は"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'は'; // 3 バイト文字

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(12, result); // "こんに" は 12 バイト（4 文字×3 バイト）
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で境界値（先頭バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Boundary_FirstByteOfSequence_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'a';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で境界値（セグメント境界）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Boundary_AtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cd"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ef"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            char value = 'c'; // セグメント 2 の先頭（全体で 2 バイト目）

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で空シーケンスを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = Utf8StringSequence.Empty;
            char value = 'a';

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, char value)

        /// <summary>
        /// IndexOf - 日本語文字（3 バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseChar_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = '世'; // 3 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(15, result); // "こんにちは" は 15 バイト（5 文字×3 バイト）、"世" は 16 バイト目から
        }

        /// <summary>
        /// IndexOf - アラビア語文字（2 バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicChar_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            char value = 'ع'; // 2 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(17, result); // "مرحبا" は 10 バイト、" " は 1 バイト、"بالعالم" は 11 バイト、"ع" は 18 バイト目から
        }

        /// <summary>
        /// IndexOf - 日本語文字が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseCharNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = 'x'; // 存在しない文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseCharAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var span = new Utf8StringSpan(input);
            char value = '世'; // 先頭の 3 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseCharAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = '界'; // 末尾の 3 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(18, result); // "こんにちは" は 15 バイト、"世" は 15-17 バイト、"界" は 18-20 バイト
        }

        /// <summary>
        /// IndexOf - アラビア語文字が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicCharAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("عالم مرحبا");
            var span = new Utf8StringSpan(input);
            char value = 'ع'; // 先頭の 2 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - アラビア語文字が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicCharAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            char value = 'ل'; // 末尾近くの 2 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(15, result); // "ل" は 16 バイト目から
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Rune value)

        /// <summary>
        /// IndexOf - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_EmptyMemory_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 先頭に ASCII 文字の Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_AtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 中央に ASCII 文字の Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('c');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 末尾に ASCII 文字の Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_AtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('c');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - ASCII 文字の Rune が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('z');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 重複した Rune が存在する場合、最初の出現位置を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_Duplicate_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'a', (byte)'c', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（ラテン付加記号）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_TwoByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("café");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('é');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('に');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('x');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('世');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 バイト UTF-8 文字（日本語）の Rune が末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_ThreeByteUtf8_AtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('界');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_TwoByteArabic_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('ر');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(2, result); // "م" は 0-1 バイト、"ر" は 2-3 バイト目
        }

        /// <summary>
        /// IndexOf - 2 バイト UTF-8 文字（アラビア語）の Rune が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_TwoByteArabic_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("عالم");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('ع');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が先頭に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_AtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀HelloWorld");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が末尾に存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_AtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HelloWorld😀");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(10, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_FourByteEmoji_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HelloWorld");
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x1F600);

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリで Rune が一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_SingleChar_Matches()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 単一文字のメモリで Rune が一致しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Rune_SingleChar_NotMatches_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var value = new Rune('b');

            // Act
            var result = memory.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region long IndexOf(this Utf8StringSequence self, Rune value)

        /// <summary>
        /// IndexOf - 日本語文字（3 バイト）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('世');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// IndexOf - アラビア語文字（2 バイト）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_ArabicRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('ع');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_EmoticoneRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune(0x1F600);

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseRuneNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('x');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseRuneAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('世');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_JapaneseRuneAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('界');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_EmoticoneRuneAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀HelloWorld");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune(0x1F600);

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_EmoticoneRuneAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HelloWorld😀");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune(0x1F600);

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(10, result);
        }


        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で先頭に Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_RuneAtStart_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("bc"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Rune('a');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で中央セグメントに Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_RuneInMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cde"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("fgh"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Rune('e');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で末尾セグメントに Rune が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_RuneInLastSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Rune('i');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Rune が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_RuneNotFound_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Rune('z');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で 4 バイトの絵文字を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_EmoteChar_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("🎉")); // 4 バイトの絵文字
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Rune(0x1F389); // 🎉

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(3, result); // "abc" は 3 バイト
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で境界値（セグメント境界）で Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Boundary_AtSegmentBoundary_Rune_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cd"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ef"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Rune('c');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で空シーケンスで Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_EmptySequence_Rune_ReturnsMinusOne()
        {
            // Arrange
            var sequence = Utf8StringSequence.Empty;
            var value = new Rune('a');

            // Act
            var result = sequence.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Rune value)

        /// <summary>
        /// IndexOf - 日本語文字（3 バイト）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('世');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// IndexOf - アラビア語文字（2 バイト）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var value = new Rune('ع');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmoticoneRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var span = new Utf8StringSpan(input);
            var value = new Rune(0x1F600);

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(5, result); // "Hello" は 5 バイト、"😀" は 6 バイト目から（4 バイト）
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRuneNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('x');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRuneAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var span = new Utf8StringSpan(input);
            var value = new Rune('世');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRuneAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('界');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmoticoneRuneAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀HelloWorld");
            var span = new Utf8StringSpan(input);
            var value = new Rune(0x1F600);

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmoticoneRuneAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HelloWorld😀");
            var span = new Utf8StringSpan(input);
            var value = new Rune(0x1F600);

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(10, result); // "HelloWorld" は 10 バイト
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSequence を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSequence を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSequence を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSequence_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = memory.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSpan を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSpan を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'x', (byte)'y' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringSpan を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringSpan_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringMemory self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringMemory を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringMemory(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringMemory を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'x', (byte)'y' };
            var value = new Utf8StringMemory(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で Utf8StringMemory を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringMemory_Utf8StringMemory_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var memory = new Utf8StringMemory(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringMemory(searchBytes);

            // Act
            var result = memory.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region long IndexOf(this Utf8StringSequence self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringMemory を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringMemory を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringMemory を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = sequence.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }


        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で先頭にパターンが存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_Ordinal_AtStart_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で中央セグメントにパターンが存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_Ordinal_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cde"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("fgh"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("cd"));

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較でセグメント境界をまたぐパターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_Ordinal_SpanningSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("cde")); // セグメント 1 の末尾とセグメント 2 の先頭

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較でパターンが存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で空のパターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_Ordinal_EmptyPattern_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で CurrentCulture 比較で大文字小文字を無視して検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_CurrentCulture_IgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("GHI"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.IndexOf(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で OrdinalIgnoreCase 比較で大文字小文字を無視して検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("GHI"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));

            // Act
            var result = sequence.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で境界値（セグメント境界をまたぐ）パターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringMemory_Ordinal_SpanningTwoSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cd"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ef"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("bc")); // セグメント 1 の末尾とセグメント 2 の先頭

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region long IndexOf(this Utf8StringSequence self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = sequence.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で先頭にパターンが存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_Ordinal_AtStart_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で中央セグメントにパターンが存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_Ordinal_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cde"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("fgh"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cd")));
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較でセグメント境界をまたぐパターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_Ordinal_SpanningSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cde")));
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較でパターンが存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz")));
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で空のパターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_Ordinal_EmptyPattern_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var value = Utf8StringSequence.Empty;

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で CurrentCulture 比較で大文字小文字を無視して検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_CurrentCulture_IgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("GHI"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("abc")));
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で OrdinalIgnoreCase 比較で大文字小文字を無視して検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("GHI"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("def")));
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で境界値（セグメント境界をまたぐ）パターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_Ordinal_SpanningTwoSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cd"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ef"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("bc")));
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で検索パターンが 3 セグメントすべてにまたがる場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSequence_Ordinal_SpanningAllThreeSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBuilder = new Utf8StringBuilder();
            valueBuilder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cdefg"))); // セグメント 1 の末尾、セグメント 2 全体、セグメント 3 の先頭
            var value = valueBuilder.AsStringSequence();

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region long IndexOf(this Utf8StringSequence self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSpan を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSpan を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var searchBytes = new byte[] { (byte)'x', (byte)'y' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSpan を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var sequence = new Utf8StringSequence(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で先頭にパターンが存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_Ordinal_AtStart_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Encoding.UTF8.GetBytes("abc");
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で中央セグメントにパターンが存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_Ordinal_InMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cde"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("fgh"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Encoding.UTF8.GetBytes("cd");
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較でセグメント境界をまたぐパターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_Ordinal_SpanningSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Encoding.UTF8.GetBytes("cde");
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較でパターンが存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Encoding.UTF8.GetBytes("xyz");
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で Ordinal 比較で空のパターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_Ordinal_EmptyPattern_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Array.Empty<byte>();
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で CurrentCulture 比較で大文字小文字を無視して検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_CurrentCulture_IgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("GHI"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Encoding.UTF8.GetBytes("abc");
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で OrdinalIgnoreCase 比較で大文字小文字を無視して検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("GHI"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Encoding.UTF8.GetBytes("def");
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で境界値（セグメント境界をまたぐ）パターンを検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_Ordinal_SpanningTwoSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ab"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cd"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ef"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = Encoding.UTF8.GetBytes("bc");
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOf - 3 セグメントの Utf8StringSequence で単一バイト文字を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_MultiSegment_Utf8StringSpan_Ordinal_SingleByte_ReturnsCorrectIndex()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var segment1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var segment2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            var segment3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));
            builder.Append(in segment1);
            builder.Append(in segment2);
            builder.Append(in segment3);
            var sequence = builder.AsStringSequence();
            var valueBytes = new byte[] { (byte)'e' };
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = sequence.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(4, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchBytes = new byte[] { (byte)'x', (byte)'y' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var span = new Utf8StringSpan(input);
            var searchBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(searchBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion



    }
}
