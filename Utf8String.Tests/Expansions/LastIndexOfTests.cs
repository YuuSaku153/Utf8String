using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.LastIndexOf メソッドの単体テスト
    /// </summary>
    public class LastIndexOfTests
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

        #region long LastIndexOf(this Utf8StringSequence self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'a';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'c';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'c';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'z';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で重複した検索値が存在する場合、最後のインデックスを返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_DuplicateValues_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'b';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var sequence = new Utf8StringSequence(input);
            byte value = 0;

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var sequence = new Utf8StringSequence(input);
            byte value = 255;

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'a';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で第 1 セグメント末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueAtSegment1End_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'b';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で第 2 セグメント先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueAtSegment2Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'c';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で第 2 セグメント中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueInSegment2Middle_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d', (byte)'e' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'f', (byte)'g' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'d';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で第 2 セグメント末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueAtSegment2End_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'d';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で第 3 セグメント先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueAtSegment3Start_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'e';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で第 3 セグメント末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueAtSegment3End_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'f';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'z';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で重複した検索値が存在する場合、最後のインデックスを返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_DuplicateValues_ReturnsLastIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'b', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'b', (byte)'e' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'b';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueZero_FoundAtStart()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { 0, (byte)'a' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'b', (byte)'c' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'d', (byte)'e' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = 0;

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_Value255_FoundAtEnd()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', 255 });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = 255;

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence でセグメント境界直前に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'e', (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'d';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で空のセグメントを挟んだ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_EmptyMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var segment2 = new Utf8StringMemory(Array.Empty<byte>());
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'c';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で異なる長さのセグメントを扱う場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_DifferentSegmentLengths_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'b', (byte)'c', (byte)'d', (byte)'e' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'f' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            var sequence = new Utf8StringSequence(firstSegment, 0, thirdSegment, thirdSegment.Memory.Length);
            byte value = (byte)'e';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOf - 3 つのセグメントを持つ Utf8StringSequence で部分セグメントを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_3Segments_PartialSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var segment1 = new Utf8StringMemory(new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'y' });
            var segment2 = new Utf8StringMemory(new byte[] { (byte)'z', (byte)'c', (byte)'d', (byte)'w' });
            var segment3 = new Utf8StringMemory(new byte[] { (byte)'v', (byte)'e', (byte)'f', (byte)'u' });

            var firstSegment = new Utf8StringSequenceSegment(segment1);
            var secondSegment = firstSegment.Append(segment2);
            var thirdSegment = secondSegment.Append(segment3);

            // 各セグメントの中央部分のみを使用
            var sequence = new Utf8StringSequence(secondSegment, 1, thirdSegment, thirdSegment.Memory.Length - 1);
            byte value = (byte)'f';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, byte value)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'z';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で重複した検索値が存在する場合、最後のインデックスを返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_DuplicateValues_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'b';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var span = new Utf8StringSpan(input);
            byte value = 0;

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var span = new Utf8StringSpan(input);
            byte value = 255;

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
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

        #region long LastIndexOf(this Utf8StringSequence self, char value)

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Char_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Char_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            char value = 'o';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Char_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            char value = 'z';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で日本語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Char_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            char value = '世';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Char_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var sequence = new Utf8StringSequence(input);
            char value = 'ع';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が最初のセグメントの先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueAtFirstSegmentStart_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            char value = 'a';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が最初のセグメントの末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueAtFirstSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            char value = 'c';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が中央のセグメントの先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueAtSecondSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            char value = 'd';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が中央のセグメントの末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueAtSecondSegmentEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            char value = 'f';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(5, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が最後のセグメントの先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueAtThirdSegmentStart_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            char value = 'g';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が最後のセグメントの末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueAtThirdSegmentEnd_ReturnsLastIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            char value = 'i';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            char value = 'z';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 3 つのセグメントで検索文字が複数のセグメントに存在する場合（最後の出現を検出）
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithThreeSegments_ValueInMultipleSegments_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("aba", "def", "ghi");
            char value = 'a';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(char) - Utf8StringBuilder で作成した 3 つのセグメントで検索文字が境界に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithBuilder_ValueAtSegmentBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");
            char value = 'c';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 空のセグメントを含む 3 つのセグメントシーケンスで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithEmptySegment_ValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "", "ghi");
            char value = 'g';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(char) - 特殊文字（マルチバイト文字）を含む 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Char_SequenceWithMultiByteChars_MultiByteCharFound_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("ab", "cd", "ef");
            char value = 'e';

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, char value)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            char value = 'a';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            char value = 'o';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            char value = 'z';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = '世';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Char_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            char value = 'ع';

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result);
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

        #region long LastIndexOf(this Utf8StringSequence self, Rune value)

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Rune_EmptySequence_ReturnsMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Rune_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('o');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Rune_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('z');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で日本語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Rune_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('世');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Rune_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('ع');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で 4 バイト絵文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Rune_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World");
            var sequence = new Utf8StringSequence(input);
            var emoji = new Rune(0x1F600); // 😀 4 バイト絵文字

            // Act
            var result = sequence.LastIndexOf(emoji);

            // Assert
            Assert.Equal(6, result);
        }


        /// <summary>
        /// LastIndexOf(Rune) - 3 つのセグメントで検索 Rune が最初のセグメントの先頭に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithThreeSegments_ValueAtFirstSegmentStart_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            Rune value = new Rune('a');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - 3 つのセグメントで検索 Rune が中央のセグメントに存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithThreeSegments_ValueInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            Rune value = new Rune('e');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - 3 つのセグメントで検索 Rune が最後のセグメントの末尾に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithThreeSegments_ValueAtThirdSegmentEnd_ReturnsLastIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            Rune value = new Rune('i');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - 3 つのセグメントで検索 Rune が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithThreeSegments_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            Rune value = new Rune('z');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - 3 つのセグメントで検索 Rune が複数のセグメントに存在する場合（最後の出現を検出）
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithThreeSegments_ValueInMultipleSegments_ReturnsLastOccurrence()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("aba", "def", "ghi");
            Rune value = new Rune('a');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - Utf8StringBuilder で作成した 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithBuilder_ValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");
            Rune value = new Rune('d');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - 空のセグメントを含む 3 つのセグメントシーケンスで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithEmptySegment_ValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "", "ghi");
            Rune value = new Rune('h');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - 境界値（ASCII 最小）を含む 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithThreeSegments_MinAsciiChar_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            Rune value = new Rune('a');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Rune) - 境界値（ASCII 最大）を含む 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Rune_SequenceWithThreeSegments_MaxAsciiChar_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("~ab", "cd", "ef");
            Rune value = new Rune('~');

            // Act
            var result = sequence.LastIndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Rune value)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var value = new Rune('a');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で ASCII 文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_AsciiValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var value = new Rune('o');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var value = new Rune('z');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('世');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var value = new Rune('ع');

            // Act
            var result = span.LastIndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Rune_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World");
            var span = new Utf8StringSpan(input);
            var emoji = new Rune(0x1F600); // 😀 4 バイト絵文字

            // Act
            var result = span.LastIndexOf(emoji);

            // Assert
            Assert.Equal(6, result);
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

        #region int LastIndexOf(this Utf8StringMemory self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で空のメモリを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_StringComparison_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(memory.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringMemory で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringMemory_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var memory = new Utf8StringMemory(input);
            var searchMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = memory.LastIndexOf(searchMemory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

        #region long LastIndexOf(this Utf8StringSequence self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のメモリを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_StringComparison_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = sequence.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(sequence.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var sequence = new Utf8StringSequence(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = sequence.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }


        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを検索文字列として使用し、結果が最後の出現にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_ResultAtFirstSegmentStart_ReturnsZero()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefabc"));
            var sequence = CreateThreeSegmentSequence("abc", "def", "abc");

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを検索文字列として使用し、結果が中央のセグメントにまたがる場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_ResultSpansSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var sequence = CreateThreeSegmentSequence("cde", "", "");

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを検索文字列として使用し、見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var sequence = CreateThreeSegmentSequence("xyz", "abc", "def");

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 空の Utf8StringSequence を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_EmptySequence_ReturnsLength()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var sequence = CreateThreeSegmentSequence("", "", "");

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringBuilder で作成した 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_SequenceFromBuilder_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefabc"));
            var sequence = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 境界値（単一文字）の Utf8StringSequence で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_SingleCharSequence_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcabc"));
            var sequence = CreateThreeSegmentSequence("a", "", "");

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Ordinal 比較で大文字小文字を区別して検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringMemory_Utf8StringSequence_Ordinal_CaseSensitive_ReturnsCorrectIndex()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABCabc"));
            var sequence = CreateThreeSegmentSequence("abc", "", "");

            // Act
            var result = memory.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }


        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - 3 つのセグメントを持つシーケンスで検索し、結果が最初のセグメントの先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_ResultAtFirstSegmentStart_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - 3 つのセグメントを持つシーケンスで検索し、結果が中央のセグメントにある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_ResultInSecondSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - 3 つのセグメントを持つシーケンスで検索し、結果が最後のセグメントにある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_ResultInThirdSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("ghi"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - 3 つのセグメントを持つシーケンスで検索し、見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - 3 つのセグメントを持つシーケンスで空の Utf8StringMemory を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_EmptyValue_ReturnsLength()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(9, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - Utf8StringBuilder で作成した 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_SequenceFromBuilder_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - 境界値（単一文字）の Utf8StringMemory を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_SingleCharValue_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringMemory(new byte[] { (byte)'d' });

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringMemory, StringComparison) - 複数のセグメントにまたがる Utf8StringMemory を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_Ordinal_ValueSpansSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("cde"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のメモリを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_StringComparison_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(span.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringMemory_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = span.LastIndexOf(memory, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

        #region long LastIndexOf(this Utf8StringSequence self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のシーケンスを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_StringComparison_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            var searchSequence = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = sequence.LastIndexOf(searchSequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(sequence.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var sequence = new Utf8StringSequence(input);
            var searchSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = sequence.LastIndexOf(searchSequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            var searchSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.LastIndexOf(searchSequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var sequence = new Utf8StringSequence(input);
            var searchSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = sequence.LastIndexOf(searchSequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」はバイトインデックス 21 から開始
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var sequence = new Utf8StringSequence(input);
            var searchSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = sequence.LastIndexOf(searchSequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result); // 2 番目の「مرحبا」はバイトインデックス 11 から開始
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var sequence = new Utf8StringSequence(input);
            var searchSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = sequence.LastIndexOf(searchSequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result); // 2 番目の😀はバイトインデックス 16 から開始
        }


        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを持つシーケンスで 3 つのセグメントを検索し、結果が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_ResultAtStart_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("abc", "", "");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを持つシーケンスで 3 つのセグメントを検索し、結果が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_ResultInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("def", "", "");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを持つシーケンスで 3 つのセグメントを検索し、結果が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_ResultAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("ghi", "", "");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを持つシーケンスで 3 つのセグメントを検索し、見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("xyz", "abc", "def");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントを持つシーケンスで空の Utf8StringSequence を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_EmptyValue_ReturnsLength()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("", "", "");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(9, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringBuilder で作成した 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_SequenceFromBuilder_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");
            var value = CreateThreeSegmentSequenceWithBuilder("def", "", "");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 境界値（単一文字）の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_SingleCharValue_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("d", "", "");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 複数のセグメントにまたがる Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_ValueSpansSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("cde", "", "");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 3 つのセグメントすべてを使用する検索文字列で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_ThreeSegmentValue_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("abc", "def", "ghi");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 空のセグメントを挟んだ 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_EmptyMiddleSegment_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = CreateThreeSegmentSequence("abc", "", "ghi");

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        #endregion

        #region long LastIndexOf(this Utf8StringSequence self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で空のスパンを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_StringComparison_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = sequence.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(sequence.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var sequence = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = sequence.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var sequence = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var sequence = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = sequence.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var sequence = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = sequence.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSequence で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var sequence = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = sequence.LastIndexOf(span, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }


        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - 3 つのセグメントを持つシーケンスで Utf8StringSpan を検索し、結果が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_ResultAtStart_ReturnsZero()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - 3 つのセグメントを持つシーケンスで Utf8StringSpan を検索し、結果が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_ResultInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("def"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - 3 つのセグメントを持つシーケンスで Utf8StringSpan を検索し、結果が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_ResultAtEnd_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("ghi"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - 3 つのセグメントを持つシーケンスで Utf8StringSpan を検索し、見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - 3 つのセグメントを持つシーケンスで空の Utf8StringSpan を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_EmptyValue_ReturnsLength()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(9, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - Utf8StringBuilder で作成した 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_SequenceFromBuilder_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("def"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - 境界値（単一文字）の Utf8StringSpan を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_SingleCharValue_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringSpan(new byte[] { (byte)'d' });

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSpan, StringComparison) - 複数のセグメントにまたがる Utf8StringSpan を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_Ordinal_ValueSpansSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var sequence = CreateThreeSegmentSequence("abc", "def", "ghi");
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("cde"));

            // Act
            var result = sequence.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のシーケンスを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_StringComparison_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(span.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = span.LastIndexOf(sequence, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }


        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で 3 つのセグメントを検索し、結果が先頭にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ResultAtStart_ReturnsZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdefabc"));
            var value = CreateThreeSegmentSequence("abc", "def", "abc");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で 3 つのセグメントを検索し、結果が中央にある場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ResultInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("cde", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で 3 つのセグメントを検索し、見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("xyz", "abc", "def");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan で空の Utf8StringSequence を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_EmptyValue_ReturnsLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringBuilder で作成した 3 つのセグメントで検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_SequenceFromBuilder_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdefabc"));
            var value = CreateThreeSegmentSequenceWithBuilder("abc", "def", "ghi");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 境界値（単一文字）の Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_SingleCharValue_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcabc"));
            var value = CreateThreeSegmentSequence("a", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - 複数のセグメントにまたがる Utf8StringSequence を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ValueSpansSegments_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = CreateThreeSegmentSequence("cde", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOf(Utf8StringSequence, StringComparison) - Utf8StringSpan の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ResultAtSpanBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = CreateThreeSegmentSequence("abc", "", "");

            // Act
            var result = span.LastIndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSpan self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で空のスパンを検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_StringComparison_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(span.Length, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で文字列を検索する場合（Ordinal）
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_StringComparison_Ordinal_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で存在しない文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_StringComparison_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で日本語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_Japanese_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan でアラビア語文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_Arabic_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("مرحبا"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(11, result);
        }

        /// <summary>
        /// LastIndexOf - Utf8StringSpan で 4 バイト絵文字を含む文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSpan_Utf8StringSpan_4ByteEmoji_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var span = new Utf8StringSpan(input);
            var searchSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("😀"));

            // Act
            var result = span.LastIndexOf(searchSpan, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result);
        }

        #endregion

    }
}
