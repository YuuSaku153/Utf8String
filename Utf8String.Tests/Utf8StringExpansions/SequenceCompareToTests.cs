// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Globalization;
using System.Text;
using Xunit;

namespace Utf8String.Tests
{
    using YuuSaku.Text;

    /// <summary>
    /// Utf8StringExpansions.SequenceCompareTo メソッドの単体テスト
    /// </summary>
    public class Utf8StringExpansions_SequenceCompareToTests
    {
        #region SequenceCompareTo(Utf8StringSequence, Utf8StringSequence)

        /// <summary>
        /// SequenceCompareTo - 2 つの空シーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_EmptySequences_ReturnsZero()
        {
            // Arrange
            var left = Utf8StringSequence.Empty;
            var right = Utf8StringSequence.Empty;

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 同一の内容を持つ 2 つのシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSequence(bytes);
            var right = new Utf8StringSequence(bytes);

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で小さい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で大きい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_LeftLarger_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が短いプレフィックスの場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_LeftIsPrefix_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 右側が短いプレフィックスの場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_RightIsPrefix_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 異なるバイト長を持つシーケンスを比較した場合（境界値）
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_DifferentLengths_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("A"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("AB"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 日本語文字列を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("うえお"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 絵文字を含む文字列を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_EmoteStrings_ReturnsCorrectResult()
        {
            // Arrange
            var leftBytes = Encoding.UTF8.GetBytes("😀");
            var rightBytes = Encoding.UTF8.GetBytes("🎉");
            var left = new Utf8StringSequence(leftBytes);
            var right = new Utf8StringSequence(rightBytes);

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            // Compare the raw bytes - first differing byte determines the result
            int minLen = Math.Min(leftBytes.Length, rightBytes.Length);
            bool expectedIsLess = false;
            for (int i = 0; i < minLen; i++)
            {
                if (leftBytes[i] != rightBytes[i])
                {
                    expectedIsLess = leftBytes[i] < rightBytes[i];
                    break;
                }
            }
            if (expectedIsLess)
            {
                Assert.True(result < 0);
            }
            else
            {
                Assert.True(result > 0);
            }
        }

        /// <summary>
        /// SequenceCompareTo - 単一バイトのシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_SingleByte_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { 65 }); // 'A'
            var right = new Utf8StringSequence(new byte[] { 66 }); // 'B'

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 複数のセグメントを持つシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_MultiSegment_ReturnsCorrectResult()
        {
            // Arrange
            var segment1Memory = new Utf8StringMemory(new byte[] { 72, 101, 108 }); // "Hel"
            var segment2Memory = new Utf8StringMemory(new byte[] { 108, 111 });     // "lo"
            var firstSegment = new Utf8StringSequenceSegment(segment1Memory);
            var lastSegment = firstSegment.Append(segment2Memory);
            var left = new Utf8StringSequence(new ReadOnlySequence<byte>(firstSegment, 0, lastSegment, lastSegment.Memory.Length));

            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSequence, Utf8StringSpan)

        /// <summary>
        /// SequenceCompareTo - シーケンスと空のスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_EmptySpan_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(new byte[0]);

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 空のシーケンスとスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_EmptySequence_ReturnsNegative()
        {
            // Arrange
            var left = Utf8StringSequence.Empty;
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスと同一の内容を持つスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSequence(bytes);
            var right = new Utf8StringSpan(bytes);

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスが辞書順で小さい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスが辞書順で大きい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_LeftLarger_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスが短いプレフィックスの場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_LeftIsPrefix_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - スパンが短いプレフィックスの場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_RightIsPrefix_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 日本語文字列を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("うえお"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 複数のセグメントを持つシーケンスとスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_MultiSegment_ReturnsCorrectResult()
        {
            // Arrange
            var segment1Memory = new Utf8StringMemory(new byte[] { 72, 101, 108 }); // "Hel"
            var segment2Memory = new Utf8StringMemory(new byte[] { 108, 111 });     // "lo"
            var firstSegment = new Utf8StringSequenceSegment(segment1Memory);
            var lastSegment = firstSegment.Append(segment2Memory);
            var left = new Utf8StringSequence(new ReadOnlySequence<byte>(firstSegment, 0, lastSegment, lastSegment.Memory.Length));

            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSpan, Utf8StringSequence)

        /// <summary>
        /// SequenceCompareTo - スパンと空のシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_EmptySequence_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = Utf8StringSequence.Empty;

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 空のスパンとシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_EmptySpan_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[0]);
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - スパンと同一の内容を持つシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSpan(bytes);
            var right = new Utf8StringSequence(bytes);

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - スパンが辞書順で小さい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - スパンが辞書順で大きい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_LeftLarger_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - スパンが短いプレフィックスの場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_LeftIsPrefix_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスが短いプレフィックスの場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_RightIsPrefix_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 日本語文字列を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("うえお"));

            // Act
            var result = left.SequenceCompareTo(right);

            // Assert
            Assert.True(result < 0);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSequence, Utf8StringSequence, StringComparison)

        /// <summary>
        /// SequenceCompareTo - Ordinal 比較で 2 つの空シーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_EmptySequences_ReturnsZero()
        {
            // Arrange
            var left = Utf8StringSequence.Empty;
            var right = Utf8StringSequence.Empty;

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - Ordinal 比較で同一の内容を持つ 2 つのシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSequence(bytes);
            var right = new Utf8StringSequence(bytes);

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - Ordinal 比較で左側が辞書順で小さい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - Ordinal 比較で左側が辞書順で大きい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_LeftLarger_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - Ordinal 比較で大文字と小文字を区別した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_CaseSensitive_ReturnsNonZero()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.NotEqual(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - OrdinalIgnoreCase 比較で大文字と小文字を無視した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_IgnoreCase_ReturnsZero()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture 比較で日本語文字列を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_CurrentCulture_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("うえお"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.CurrentCulture);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCultureIgnoreCase 比較で大文字と小文字を無視した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_CurrentCultureIgnoreCase_IgnoreCase_ReturnsZero()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 複数のセグメントを持つシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_StringComparison_MultiSegment_ReturnsCorrectResult()
        {
            // Arrange
            var segment1Memory = new Utf8StringMemory(new byte[] { 72, 101, 108 }); // "Hel"
            var segment2Memory = new Utf8StringMemory(new byte[] { 108, 111 });     // "lo"
            var firstSegment = new Utf8StringSequenceSegment(segment1Memory);
            var lastSegment = firstSegment.Append(segment2Memory);
            var left = new Utf8StringSequence(new ReadOnlySequence<byte>(firstSegment, 0, lastSegment, lastSegment.Memory.Length));

            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSequence, Utf8StringSpan, StringComparison)

        /// <summary>
        /// SequenceCompareTo - シーケンスと空のスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_StringComparison_EmptySpan_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(new byte[0]);

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 空のシーケンスとスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_StringComparison_EmptySequence_ReturnsNegative()
        {
            // Arrange
            var left = Utf8StringSequence.Empty;
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスと同一の内容を持つスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_StringComparison_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSequence(bytes);
            var right = new Utf8StringSpan(bytes);

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - OrdinalIgnoreCase 比較で大文字と小文字を無視した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_StringComparison_IgnoreCase_ReturnsZero()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 複数のセグメントを持つシーケンスとスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_StringComparison_MultiSegment_ReturnsCorrectResult()
        {
            // Arrange
            var segment1Memory = new Utf8StringMemory(new byte[] { 72, 101, 108 }); // "Hel"
            var segment2Memory = new Utf8StringMemory(new byte[] { 108, 111 });     // "lo"
            var firstSegment = new Utf8StringSequenceSegment(segment1Memory);
            var lastSegment = firstSegment.Append(segment2Memory);
            var left = new Utf8StringSequence(new ReadOnlySequence<byte>(firstSegment, 0, lastSegment, lastSegment.Memory.Length));

            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSpan, Utf8StringSequence, StringComparison)

        /// <summary>
        /// SequenceCompareTo - スパンと空のシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_StringComparison_EmptySequence_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = Utf8StringSequence.Empty;

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 空のスパンとシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_StringComparison_EmptySpan_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[0]);
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - スパンと同一の内容を持つシーケンスを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_StringComparison_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSpan(bytes);
            var right = new Utf8StringSequence(bytes);

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - OrdinalIgnoreCase 比較で大文字と小文字を無視した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_StringComparison_IgnoreCase_ReturnsZero()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSpan, Utf8StringSpan, StringComparison)

        /// <summary>
        /// SequenceCompareTo - 2 つの空スパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_StringComparison_EmptySpans_ReturnsZero()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[0]);
            var right = new Utf8StringSpan(new byte[0]);

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 同一の内容を持つ 2 つのスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_StringComparison_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSpan(bytes);
            var right = new Utf8StringSpan(bytes);

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で小さい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_StringComparison_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で大きい場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_StringComparison_LeftLarger_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - OrdinalIgnoreCase 比較で大文字と小文字を無視した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_StringComparison_IgnoreCase_ReturnsZero()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture 比較で日本語文字列を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_StringComparison_CurrentCulture_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("うえお"));

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.CurrentCulture);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 境界値：単一バイトのスパンを比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_StringComparison_SingleByte_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { 65 }); // 'A'
            var right = new Utf8StringSpan(new byte[] { 66 }); // 'B'

            // Act
            var result = left.SequenceCompareTo(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result < 0);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSequence, Utf8StringSequence, CompareInfo, CompareOptions)

        /// <summary>
        /// SequenceCompareTo - 2 つの空シーケンスを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_EmptySequences_ReturnsZero()
        {
            // Arrange
            var left = Utf8StringSequence.Empty;
            var right = Utf8StringSequence.Empty;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 同一の内容を持つ 2 つのシーケンスを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSequence(bytes);
            var right = new Utf8StringSequence(bytes);
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で小さい場合（CompareInfo）
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で大きい場合（CompareInfo）
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_LeftLarger_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture でトルコ語カルチャの場合、'i' と 'İ' が一致する
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_TurkishCulture_IAndIDotlessMatch()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("İ")); // 大文字の I（ドット付き）
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceCompareTo(right, compareInfo, options);

                // Assert
                Assert.Equal(0, result); // トルコ語の IgnoreCase では 'i' と 'İ' は一致
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture でトルコ語カルチャの場合、'I' と 'i' は一致しない
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_TurkishCulture_IAndiDoNotMatch()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("I")); // 大文字の I（ドットなし）
                var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceCompareTo(right, compareInfo, options);

                // Assert
                Assert.NotEqual(0, result); // トルコ語の IgnoreCase では 'I' と 'i' は一致しない
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceCompareTo - 境界値：単一バイトのシーケンスを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_SingleByte_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { 65 }); // 'A'
            var right = new Utf8StringSequence(new byte[] { 66 }); // 'B'
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 境界値：異なるバイト数の文字を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_DifferentByteCount_ReturnsCorrectResult()
        {
            // Arrange
            // 'I' (1 バイト) と 'İ' (2 バイト：C4 B0) の比較
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("I"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("İ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result != 0); // 異なる文字なので一致しない
        }

        /// <summary>
        /// SequenceCompareTo - 日本語文字列を CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSequence_CompareInfo_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("うえお"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSequence, Utf8StringSpan, CompareInfo, CompareOptions)

        /// <summary>
        /// SequenceCompareTo - シーケンスと空のスパンを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_CompareInfo_EmptySpan_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(new byte[0]);
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 空のシーケンスとスパンを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_CompareInfo_EmptySequence_ReturnsNegative()
        {
            // Arrange
            var left = Utf8StringSequence.Empty;
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスと同一の内容を持つスパンを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_CompareInfo_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSequence(bytes);
            var right = new Utf8StringSpan(bytes);
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - シーケンスが辞書順で小さい場合（CompareInfo）
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_CompareInfo_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 境界値：異なるバイト数の文字を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_CompareInfo_DifferentByteCount_ReturnsCorrectResult()
        {
            // Arrange
            // 'I' (1 バイト) と 'İ' (2 バイト：C4 B0) の比較
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("I"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("İ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result != 0); // 異なる文字なので一致しない
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture でトルコ語カルチャの場合、'i' と 'İ' が一致する
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_CompareInfo_TurkishCulture_IAndIDotlessMatch()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("İ")); // 大文字の I（ドット付き）
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceCompareTo(right, compareInfo, options);

                // Assert
                Assert.Equal(0, result); // トルコ語の IgnoreCase では 'i' と 'İ' は一致
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceCompareTo - 日本語文字列を CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSequence_Utf8StringSpan_CompareInfo_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("うえお"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSpan, Utf8StringSequence, CompareInfo, CompareOptions)

        /// <summary>
        /// SequenceCompareTo - スパンと空のシーケンスを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_EmptySequence_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = Utf8StringSequence.Empty;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 空のスパンとシーケンスを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_EmptySpan_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[0]);
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - スパンと同一の内容を持つシーケンスを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSpan(bytes);
            var right = new Utf8StringSequence(bytes);
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - スパンが辞書順で小さい場合（CompareInfo）
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 境界値：異なるバイト数の文字を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_DifferentByteCount_ReturnsCorrectResult()
        {
            // Arrange
            // 'I' (1 バイト) と 'İ' (2 バイト：C4 B0) の比較
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("I"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("İ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result != 0); // 異なる文字なので一致しない
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture でトルコ語カルチャの場合、'i' と 'İ' が一致する
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_TurkishCulture_IAndIDotlessMatch()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("İ")); // 大文字の I（ドット付き）
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceCompareTo(right, compareInfo, options);

                // Assert
                Assert.Equal(0, result); // トルコ語の IgnoreCase では 'i' と 'İ' は一致
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture でトルコ語カルチャの場合、'I' と 'i' は一致しない
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_TurkishCulture_IAndiDoNotMatch()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("I")); // 大文字の I（ドットなし）
                var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceCompareTo(right, compareInfo, options);

                // Assert
                Assert.NotEqual(0, result); // トルコ語の IgnoreCase では 'I' と 'i' は一致しない
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceCompareTo - 日本語文字列を CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSequence_CompareInfo_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("うえお"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        #endregion

        #region SequenceCompareTo(Utf8StringSpan, Utf8StringSpan, CompareInfo, CompareOptions)

        /// <summary>
        /// SequenceCompareTo - 2 つの空スパンを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_EmptySpans_ReturnsZero()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[0]);
            var right = new Utf8StringSpan(new byte[0]);
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 同一の内容を持つ 2 つのスパンを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_SameContent_ReturnsZero()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var left = new Utf8StringSpan(bytes);
            var right = new Utf8StringSpan(bytes);
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で小さい場合（CompareInfo）
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_LeftSmaller_ReturnsNegative()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 左側が辞書順で大きい場合（CompareInfo）
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_LeftLarger_ReturnsPositive()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABC"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// SequenceCompareTo - 境界値：単一バイトのスパンを CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_SingleByte_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { 65 }); // 'A'
            var right = new Utf8StringSpan(new byte[] { 66 }); // 'B'
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// SequenceCompareTo - 境界値：異なるバイト数の文字を比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_DifferentByteCount_ReturnsCorrectResult()
        {
            // Arrange
            // 'I' (1 バイト) と 'İ' (2 バイト：C4 B0) の比較
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("I"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("İ"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result != 0); // 異なる文字なので一致しない
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture でトルコ語カルチャの場合、'i' と 'İ' が一致する
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_TurkishCulture_IAndIDotlessMatch()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("İ")); // 大文字の I（ドット付き）
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceCompareTo(right, compareInfo, options);

                // Assert
                Assert.Equal(0, result); // トルコ語の IgnoreCase では 'i' と 'İ' は一致
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceCompareTo - CurrentCulture でトルコ語カルチャの場合、'I' と 'i' は一致しない
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_TurkishCulture_IAndiDoNotMatch()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("I")); // 大文字の I（ドットなし）
                var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceCompareTo(right, compareInfo, options);

                // Assert
                Assert.NotEqual(0, result); // トルコ語の IgnoreCase では 'I' と 'i' は一致しない
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceCompareTo - 日本語文字列を CompareInfo で比較した場合
        /// </summary>
        [Fact]
        public void SequenceCompareTo_Utf8StringSpan_Utf8StringSpan_CompareInfo_JapaneseStrings_ReturnsCorrectResult()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいう"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("うえお"));
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = left.SequenceCompareTo(right, compareInfo, options);

            // Assert
            Assert.True(result < 0);
        }

        #endregion
    }
}
