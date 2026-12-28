// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.LastIndexOf メソッド（Utf8StringMemory 版）の単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_LastIndexOfTests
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

        #region int LastIndexOf(this Utf8StringSequence source, Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringMemory を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal((int)source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して最後に一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で最後に一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」の位置 (3 文字×3 バイト×2 + 3 文字×3 バイト = 21)
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (CurrentCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CurrentCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("あİbcİdef"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(7, result); // 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var source = new Utf8StringSequence(input);
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result); // 「HeLLo」の位置 (6+6 = 12 バイト)
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCulture) で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_InvariantCulture_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello");
                var source = new Utf8StringSequence(input);
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.InvariantCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 4 バイト絵文字を含む文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_4ByteEmoji_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result); // 2 番目の😀の位置
            Assert.Equal(4, matchLength); // 😀は 4 バイト
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_SingleByte_Match_ReturnsZeroAndOneMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_SingleByte_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_MultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSequence source, Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringSequence を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal((int)source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して最後に一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で最後に一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」の位置 (3 文字×3 バイト×2 + 3 文字×3 バイト = 21)
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (CurrentCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CurrentCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("あİbcİdef"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(7, result); // 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var source = new Utf8StringSequence(input);
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result); // 「HeLLo」の位置 (6+6 = 12 バイト)
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCulture) で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_InvariantCulture_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello");
                var source = new Utf8StringSequence(input);
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.InvariantCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 4 バイト絵文字を含む文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_4ByteEmoji_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("😀"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result); // 2 番目の😀の位置
            Assert.Equal(4, matchLength); // 😀は 4 バイト
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_SingleByte_Match_ReturnsZeroAndOneMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_SingleByte_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("b"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_MultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSequence source, Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringSpan を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal((int)source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して最後に一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で最後に一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(21, result); // 2 番目の「こんにちは」の位置 (3 文字×3 バイト×2 + 3 文字×3 バイト = 21)
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// LastIndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (CurrentCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CurrentCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("あİbcİdef"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(7, result); // 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello HeLLo");
                var source = new Utf8StringSequence(input);
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(12, result); // 「HeLLo」の位置 (6+6 = 12 バイト)
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - カルチャー依存比較 (InvariantCulture) で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_InvariantCulture_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("HELLO hello");
                var source = new Utf8StringSequence(input);
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
                int matchLength;

                // Act
                var result = source.LastIndexOf(in value, out matchLength, StringComparison.InvariantCulture);

                // Assert
                Assert.Equal(-1, result);
                Assert.Equal(0, matchLength);
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// LastIndexOf - 4 バイト絵文字を含む文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_4ByteEmoji_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello 😀World 😀Test");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("😀"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(16, result); // 2 番目の😀の位置
            Assert.Equal(4, matchLength); // 😀は 4 バイト
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_SingleByte_Match_ReturnsZeroAndOneMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_SingleByte_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("b"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_MultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            int matchLength;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSequence source, Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringMemory を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal((int)source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して最後に一致した場合 (IgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_IgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_Japanese_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(21, result); // 最後の「こんにちは」の位置（バイトインデックス）
            Assert.Equal(15, matchLength); // 「こんにちは」のバイト長
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_SingleByte_Match_ReturnsZeroAndOneMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_SingleByte_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("b"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_MultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字で複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_JapaneseMultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうあいう");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(9, result); // 最後の「あいう」の位置（バイトインデックス）
            Assert.Equal(9, matchLength); // 「あいう」のバイト長
        }

        /// <summary>
        /// LastIndexOf - IgnoreWidth オプションで全角半角を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_IgnoreWidth_WidthInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc ABC");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABC"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreWidth;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(4, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSequence source, Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringSequence を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal((int)source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して最後に一致した場合 (IgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_IgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_Japanese_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(21, result); // 最後の「こんにちは」の位置（バイトインデックス）
            Assert.Equal(15, matchLength); // 「こんにちは」のバイト長
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_SingleByte_Match_ReturnsZeroAndOneMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_SingleByte_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("b"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_MultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字で複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_JapaneseMultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうあいう");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("あいう"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(9, result); // 最後の「あいう」の位置（バイトインデックス）
            Assert.Equal(9, matchLength); // 「あいう」のバイト長
        }

        /// <summary>
        /// LastIndexOf - IgnoreWidth オプションで全角半角を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_IgnoreWidth_WidthInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc ABC");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreWidth;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(4, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int LastIndexOf(this Utf8StringSequence source, Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// LastIndexOf - 空の Utf8StringSpan を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_EmptyValue_ReturnsSourceLengthAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal((int)source.Length, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 単純な ASCII 文字列で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 大文字小文字を無視して最後に一致した場合 (IgnoreCase)
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_IgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(12, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字で最後に一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_Japanese_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(21, result); // 最後の「こんにちは」の位置（バイトインデックス）
            Assert.Equal(15, matchLength); // 「こんにちは」のバイト長
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースと検索文字列が同じ場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_SourceEqualsSearch_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：空のソースで空の検索文字列の場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_EmptySourceAndEmptySearch_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_SingleByte_Match_ReturnsZeroAndOneMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 境界値：ソースが 1 バイトで検索文字列も 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_SingleByte_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("b"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_MultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("aaa");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(2, result); // 最後の 'a' の位置
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// LastIndexOf - 日本語文字で複数回出現する場合に最後の出現位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_JapaneseMultipleOccurrences_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうあいう");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいう"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(9, result); // 最後の「あいう」の位置（バイトインデックス）
            Assert.Equal(9, matchLength); // 「あいう」のバイト長
        }

        /// <summary>
        /// LastIndexOf - IgnoreWidth オプションで全角半角を無視して一致した場合
        /// </summary>
        [Fact]
        public void LastIndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_IgnoreWidth_WidthInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc ABC");
            var source = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreWidth;

            // Act
            var result = source.LastIndexOf(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(4, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

    }
}
