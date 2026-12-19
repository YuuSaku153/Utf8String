// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.IndexOf メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_IndexOfTests
    {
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

        #region int IndexOf(this Utf8StringSequence self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を Ordinal 比較で検索し、見つからない場合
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

        #region long IndexOf(this Utf8StringSequence self, Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を Ordinal 比較で検索し、matchLength を検証する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_MatchLength_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = sequence.IndexOf(value, out int matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
            Assert.Equal(2, matchLength); // 'cd' は 2 バイト
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を CurrentCulture 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_CurrentCulture_MatchLength_NotFound_ReturnsMinusOneAndZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abÇdef"); // Ç は 2 バイト (C7)
            var sequence = new Utf8StringSequence(input);
            var value = Encoding.UTF8.GetBytes("cç"); // ç は 2 バイト (E7)
            var valueSequence = new Utf8StringSequence(value);

            // Act
            var result = sequence.IndexOf(valueSequence, out int matchLength, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            // 'ç' と 'Ç' は CurrentCultureIgnoreCase で一致しない
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を CurrentCulture 比較で検索し、異なるバイト数で一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_CurrentCulture_DifferentByteCount_MatchLength_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト: D0 69) の比較
                var input = Encoding.UTF8.GetBytes("あbcİdef");
                var sequence = new Utf8StringSequence(input);
                var value = Encoding.UTF8.GetBytes("i"); // 'i' (1 バイト: 69)
                var valueSequence = new Utf8StringSequence(value);

                // Act
                var result = sequence.IndexOf(valueSequence, out int matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                // 'İ' は Turkish I で、CurrentCultureIgnoreCase では 'i' と一致する可能性がある
                // matchLength は実際に一致したバイト数を返す
                Assert.Equal(5, result); // 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_Ordinal_NotFound_MatchLength_ReturnsMinusOneAndZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = sequence.IndexOf(value, out int matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を空のパターンで検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_EmptyPattern_MatchLength_ReturnsZeroAndZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var value = Utf8StringSequence.Empty;

            // Act
            var result = sequence.IndexOf(value, out int matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で Utf8StringSequence を OrdinalIgnoreCase 比較で検索し、matchLength を検証する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OrdinalIgnoreCase_MatchLength_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = sequence.IndexOf(value, out int matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
            Assert.Equal(2, matchLength); // 'cd' は 2 バイト
        }

        #endregion

        #region long IndexOf(this Utf8StringSequence self, Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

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

        #region int IndexOf(this Utf8StringSequence source, Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のシーケンスを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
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
                var result = source.IndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringSequence(input);
                var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.IndexOf(in sequence, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringSequence(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSequence source, Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のスパンを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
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
                var result = source.IndexOf(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringSequence(input);
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.IndexOf(in span, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringSequence(input);
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in span, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSequence source, Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のメモリを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("あİbcİdef"));
                var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.IndexOf(in valueMemory, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var memory = new Utf8StringSequence(input);
                var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var memory = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = memory.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSequence source, Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringMemory で空の検索文字列を指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_EmptyValue_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で検索文字列が見つかった場合（正常系）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_ValueFound_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で検索文字列が見つからない場合（正常系）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_ValueNotFound_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で先頭を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_ValueAtStart_ReturnsZeroAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で末尾を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_ValueAtEnd_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で IgnoreCase オプションを使用して大文字小文字を無視して検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_IgnoreCaseOption_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HELLO WORLD");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で OrdinalIgnoreCase オプションを使用して検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_OrdinalIgnoreCaseOption_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HELLO WORLD");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.OrdinalIgnoreCase;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory でソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringMemory で日本語文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringMemory_OutMatchLength_CompareInfo_JapaneseString_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSequence(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            int matchLength;
            var compareInfo = CultureInfo.GetCultureInfo("ja-JP").CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueMemory, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(15, result); // "こんにちは" は 15 バイト
            Assert.Equal(6, matchLength); // "世界" は 6 バイト
        }

        #endregion

        #region int IndexOf(this Utf8StringSequence source, Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringSequence で空の検索文字列を指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_EmptyValue_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で検索文字列が見つかった場合（正常系）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_ValueFound_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で検索文字列が見つからない場合（正常系）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_ValueNotFound_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で先頭を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_ValueAtStart_ReturnsZeroAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で末尾を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_ValueAtEnd_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で IgnoreCase オプションを使用して大文字小文字を無視して検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_IgnoreCaseOption_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HELLO WORLD");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で OrdinalIgnoreCase オプションを使用して検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_OrdinalIgnoreCaseOption_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HELLO WORLD");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.OrdinalIgnoreCase;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence でソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSequence で日本語文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSequence_OutMatchLength_CompareInfo_JapaneseString_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSequence(input);
            var valueSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));
            int matchLength;
            var compareInfo = CultureInfo.GetCultureInfo("ja-JP").CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSequence, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(15, result); // "こんにちは" は 15 バイト
            Assert.Equal(6, matchLength); // "世界" は 6 バイト
        }

        #endregion

        #region int IndexOf(this Utf8StringSequence source, Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringSpan で空の検索文字列を指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_EmptyValue_ReturnsZeroAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で検索文字列が見つかった場合（正常系）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_ValueFound_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で検索文字列が見つからない場合（正常系）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_ValueNotFound_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で先頭を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_ValueAtStart_ReturnsZeroAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で末尾を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_ValueAtEnd_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(6, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で IgnoreCase オプションを使用して大文字小文字を無視して検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_IgnoreCaseOption_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HELLO WORLD");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で OrdinalIgnoreCase オプションを使用して検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_OrdinalIgnoreCaseOption_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HELLO WORLD");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.OrdinalIgnoreCase;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan でソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で日本語文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSequence_Utf8StringSpan_OutMatchLength_CompareInfo_JapaneseString_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var source = new Utf8StringSequence(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));
            int matchLength;
            var compareInfo = CultureInfo.GetCultureInfo("ja-JP").CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.IndexOf(in valueSpan, out matchLength, compareInfo, options);

            // Assert
            Assert.Equal(15, result); // "こんにちは" は 15 バイト
            Assert.Equal(6, matchLength); // "世界" は 6 バイト
        }

        #endregion
    }
}
