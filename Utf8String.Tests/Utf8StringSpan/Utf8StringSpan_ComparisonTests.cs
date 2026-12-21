// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpan 構造体の等値・比較・ハッシュ・文字列表現の単体テスト
    /// </summary>
    public class Utf8StringSpan_ComparisonTests
    {
        private static Utf8StringSequence CreateSequence(params string[] parts)
        {
            var first = Encoding.UTF8.GetBytes(parts[0]);
            if (parts.Length == 1)
            {
                return new Utf8StringSequence(first);
            }

            var head = new Utf8StringSequenceSegment(new Utf8StringMemory(first));
            Utf8StringSequenceSegment tail = head;
            for (int i = 1; i < parts.Length; i++)
            {
                tail = tail.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes(parts[i])));
            }

            return new Utf8StringSequence(head, 0, tail, Encoding.UTF8.GetBytes(parts[^1]).Length);
        }

        #region Equals(Utf8StringSpan / Utf8StringMemory / Utf8StringSequence)

        /// <summary>
        /// Equals(Utf8StringSpan) - 同じ内容の場合 true、異なる内容の場合 false
        /// </summary>
        [Theory]
        [InlineData("Hello", "Hello", true)]
        [InlineData("Hello", "hello", false)]
        [InlineData("Hello", "Hell", false)]
        [InlineData("", "", true)]
        [InlineData("", "A", false)]
        public void Equals_Utf8StringSpan_ReturnsExpected(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes(left);
            Utf8StringSpan b = Encoding.UTF8.GetBytes(right);

            // Act
            var result = a.Equals(b);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory) - 型が異なっていてもバイト内容が一致すれば true
        /// </summary>
        [Fact]
        public void Equals_Utf8StringMemory_SameContent_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("こんにちは");
            Utf8StringMemory memory = new(Encoding.UTF8.GetBytes("こんにちは"));

            // Act
            var result = span.Equals(memory);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory) - 内容が異なる場合 false
        /// </summary>
        [Fact]
        public void Equals_Utf8StringMemory_DifferentContent_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
            Utf8StringMemory memory = new(Encoding.UTF8.GetBytes("abd"));

            // Act
            var result = span.Equals(memory);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Equals(Utf8StringSequence) - 複数セグメントのシーケンスとも比較できる
        /// </summary>
        [Fact]
        public void Equals_Utf8StringSequence_MultiSegmentSameContent_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("HelloWorld");
            var sequence = CreateSequence("Hello", "World");

            // Act
            var result = span.Equals(sequence);

            // Assert
            Assert.False(sequence.IsSingleSegment);
            Assert.True(result);
        }

        /// <summary>
        /// Equals(Utf8StringSequence) - 複数セグメントでも内容が異なる場合 false
        /// </summary>
        [Fact]
        public void Equals_Utf8StringSequence_MultiSegmentDifferentContent_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("HelloWorld!");
            var sequence = CreateSequence("Hello", "World");

            // Act
            var result = span.Equals(sequence);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region Equals(other, StringComparison)

        /// <summary>
        /// Equals(Utf8StringSpan, StringComparison) - OrdinalIgnoreCase で大文字小文字を無視できる
        /// </summary>
        [Theory]
        [InlineData(StringComparison.Ordinal, false)]
        [InlineData(StringComparison.OrdinalIgnoreCase, true)]
        public void Equals_Utf8StringSpanAndStringComparison_ReturnsExpected(StringComparison comparisonType, bool expected)
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abc");

            // Act
            var result = a.Equals(b, comparisonType);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory, StringComparison) - OrdinalIgnoreCase で大文字小文字を無視できる
        /// </summary>
        [Fact]
        public void Equals_Utf8StringMemoryAndOrdinalIgnoreCase_DifferentCase_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringMemory b = new(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = a.Equals(b, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(Utf8StringSequence, StringComparison) - 複数セグメントのシーケンスと比較できる
        /// </summary>
        [Fact]
        public void Equals_Utf8StringSequenceAndOrdinalIgnoreCase_DifferentCase_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABCdef");
            var b = CreateSequence("abc", "DEF");

            // Act
            var result = a.Equals(b, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(other, StringComparison) - 長さが異なる場合はどの比較種別でも false
        /// </summary>
        [Theory]
        [InlineData(StringComparison.Ordinal)]
        [InlineData(StringComparison.OrdinalIgnoreCase)]
        [InlineData(StringComparison.CurrentCultureIgnoreCase)]
        [InlineData(StringComparison.InvariantCultureIgnoreCase)]
        public void Equals_DifferentLength_ReturnsFalse(StringComparison comparisonType)
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("ABCD");

            // Act
            var result = a.Equals(b, comparisonType);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region Equals(other, CompareInfo, CompareOptions)

        /// <summary>
        /// Equals(Utf8StringSpan, CompareInfo, CompareOptions) - IgnoreSymbols で記号を無視できる
        /// </summary>
        [Fact]
        public void Equals_Utf8StringSpanWithIgnoreSymbols_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("a-b.c");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abc");

            // Act
            var result = a.Equals(b, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.IgnoreSymbols);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory, CompareInfo, CompareOptions) - OrdinalIgnoreCase が適用される
        /// </summary>
        [Fact]
        public void Equals_Utf8StringMemoryWithCompareInfoOrdinalIgnoreCase_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringMemory b = new(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = a.Equals(b, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(Utf8StringSequence, CompareInfo, CompareOptions) - 複数セグメントのシーケンスと比較できる
        /// </summary>
        [Fact]
        public void Equals_Utf8StringSequenceWithCompareInfoOrdinal_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("HelloWorld");
            var b = CreateSequence("Hello", "World");

            // Act
            var result = a.Equals(b, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region Equals(object?)

        /// <summary>
        /// Equals(object) - 常に NotSupportedException がスローされる
        /// </summary>
        [Fact]
        public void Equals_Object_AnyObject_ThrowsNotSupportedException()
        {
            // Act & Assert
            Assert.Throws<NotSupportedException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                span.Equals((object)"abc");
            });
        }

        /// <summary>
        /// Equals(object) - null を指定しても NotSupportedException がスローされる
        /// </summary>
        [Fact]
        public void Equals_Object_Null_ThrowsNotSupportedException()
        {
            // Act & Assert
            Assert.Throws<NotSupportedException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                span.Equals((object?)null);
            });
        }

        #endregion

        #region 演算子 == / !=

        /// <summary>
        /// == / != 演算子 (Span, Span) - 内容により判定される
        /// </summary>
        [Theory]
        [InlineData("abc", "abc", true, false)]
        [InlineData("abc", "abd", false, true)]
        [InlineData("", "", true, false)]
        public void OperatorEquality_SpanAndSpan_ReturnsExpected(string left, string right, bool expectedEquals, bool expectedNotEquals)
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes(left);
            Utf8StringSpan b = Encoding.UTF8.GetBytes(right);

            // Act & Assert
            Assert.Equal(expectedEquals, a == b);
            Assert.Equal(expectedNotEquals, a != b);
        }

        /// <summary>
        /// == / != 演算子 (Span, Memory) - 内容により判定される
        /// </summary>
        [Fact]
        public void OperatorEquality_SpanAndMemory_ReturnsExpected()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
            Utf8StringMemory same = new(Encoding.UTF8.GetBytes("abc"));
            Utf8StringMemory different = new(Encoding.UTF8.GetBytes("abd"));

            // Act & Assert
            Assert.True(span == same);
            Assert.False(span != same);
            Assert.False(span == different);
            Assert.True(span != different);
        }

        /// <summary>
        /// == / != 演算子 (Span, Sequence) - 複数セグメントのシーケンスとも比較できる
        /// </summary>
        [Fact]
        public void OperatorEquality_SpanAndSequence_ReturnsExpected()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("abcdef");
            var same = CreateSequence("abc", "def");
            var different = CreateSequence("abc", "deX");

            // Act & Assert
            Assert.True(span == same);
            Assert.False(span != same);
            Assert.False(span == different);
            Assert.True(span != different);
        }

        #endregion

        #region GetHashCode()

        /// <summary>
        /// GetHashCode - 内容が同一なら異なるソースでも同じハッシュを返す
        /// </summary>
        [Fact]
        public void GetHashCode_SameContentFromDifferentSources_ReturnsSameHash()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("こんにちは");
            Utf8StringSpan fromArray = bytes;
            Utf8StringSpan fromSpan = new ReadOnlySpan<byte>(bytes, 0, bytes.Length);

            // Act
            var first = fromArray.GetHashCode();
            var second = fromSpan.GetHashCode();

            // Assert
            Assert.Equal(first, second);
        }

        /// <summary>
        /// GetHashCode - 空のインスタンスは既定値および Empty と同じハッシュを返す
        /// </summary>
        [Fact]
        public void GetHashCode_Empty_ReturnsStableHash()
        {
            // Arrange
            Utf8StringSpan empty = Utf8StringSpan.Empty;
            Utf8StringSpan emptyFromArray = Array.Empty<byte>();

            // Act
            var first = empty.GetHashCode();
            var second = emptyFromArray.GetHashCode();

            // Assert
            Assert.Equal(first, second);
        }

        /// <summary>
        /// GetHashCode - 内容が異なれば異なるハッシュを返す
        /// </summary>
        [Fact]
        public void GetHashCode_DifferentContent_ReturnsDifferentHash()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("abc");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abd");

            // Act & Assert
            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        #endregion

        #region ToString()

        /// <summary>
        /// ToString - UTF-8 バイトをデコードした文字列を返す
        /// </summary>
        [Theory]
        [InlineData("")]
        [InlineData("Hello")]
        [InlineData("こんにちは")]
        [InlineData("😀🎉")]
        public void ToString_ValidUtf8_ReturnsDecodedString(string value)
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes(value);

            // Act
            var result = span.ToString();

            // Assert
            Assert.Equal(value, result);
        }

        /// <summary>
        /// ToString - 不正な UTF-8 バイトは U+FFFD に置き換わる
        /// </summary>
        [Fact]
        public void ToString_InvalidUtf8_ReturnsReplacementCharacter()
        {
            // Arrange
            Utf8StringSpan span = new byte[] { (byte)'A', 0xFF, (byte)'B' };

            // Act
            var result = span.ToString();

            // Assert
            Assert.Equal("A\uFFFDB", result);
        }

        /// <summary>
        /// ToString(format, provider) - 引数は無視され常に同じ文字列を返す
        /// </summary>
        [Fact]
        public void ToString_WithFormatAndProvider_IgnoresThemAndReturnsText()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");

            // Act
            var result = span.ToString("N3", CultureInfo.InvariantCulture);

            // Assert
            Assert.Equal("abc", result);
        }

        /// <summary>
        /// ToStringMemory - 空のインスタンスから空のメモリが返る
        /// </summary>
        [Fact]
        public void ToStringMemory_EmptySpan_ReturnsEmptyMemory()
        {
            // Arrange
            Utf8StringSpan span = Utf8StringSpan.Empty;

            // Act
            var result = span.ToStringMemory();

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region CompareOrdinal

        /// <summary>
        /// CompareOrdinal(Utf8StringSpan) - バイト順の前後関係を返す
        /// </summary>
        [Theory]
        [InlineData("abc", "abc", 0)]
        [InlineData("abc", "abd", -1)]
        [InlineData("abd", "abc", 1)]
        [InlineData("", "", 0)]
        [InlineData("", "A", -1)]
        [InlineData("A", "", 1)]
        [InlineData("abc", "abcd", -1)]
        [InlineData("abcd", "abc", 1)]
        public void CompareOrdinal_Utf8StringSpan_ReturnsExpected(string left, string right, int expected)
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes(left);
            Utf8StringSpan b = Encoding.UTF8.GetBytes(right);

            // Act
            var result = a.CompareOrdinal(b);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// CompareOrdinal(Utf8StringMemory) - 型が異なっていてもバイト順で比較できる
        /// </summary>
        [Fact]
        public void CompareOrdinal_Utf8StringMemory_ReturnsExpectedOrder()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringMemory b = new(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = a.CompareOrdinal(b);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// CompareOrdinal(Utf8StringSequence) - 複数セグメントのシーケンスと比較できる
        /// </summary>
        [Fact]
        public void CompareOrdinal_Utf8StringSequence_MultiSegment_ReturnsZero()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("HelloWorld");
            var b = CreateSequence("Hello", "World");

            // Act
            var result = a.CompareOrdinal(b);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// CompareOrdinal - 複数バイト文字はバイト値順で比較される
        /// </summary>
        [Fact]
        public void CompareOrdinal_MultiByteContent_ComparesByBytes()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("あ");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("い");

            // Act
            var result = a.CompareOrdinal(b);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// CompareOrdinal - 4 バイトの絵文字を正しく比較できる
        /// </summary>
        [Fact]
        public void CompareOrdinal_FourByteRune_ComparesByBytes()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("😀");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("😀");

            // Act & Assert
            Assert.Equal(4, a.Length);
            Assert.Equal(0, a.CompareOrdinal(b));
        }

        #endregion

        #region CompareTo

        /// <summary>
        /// CompareTo(Utf8StringSpan) - 現在のカルチャで同一内容は 0 を返す
        /// </summary>
        [Fact]
        public void CompareTo_CurrentCulture_SameContent_ReturnsZero()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("abc");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abc");

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b));
        }

        /// <summary>
        /// CompareTo(Utf8StringMemory) - 現在のカルチャで前後関係を返す
        /// </summary>
        [Fact]
        public void CompareTo_Utf8StringMemory_CurrentCulture_ReturnsExpectedOrder()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("abc");
            Utf8StringMemory b = new(Encoding.UTF8.GetBytes("abd"));

            // Act
            var result = a.CompareTo(b);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// CompareTo(Utf8StringSequence) - 複数セグメントのシーケンスと比較できる
        /// </summary>
        [Fact]
        public void CompareTo_Utf8StringSequence_CurrentCulture_ReturnsZero()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("HelloWorld");
            var b = CreateSequence("Hello", "World");

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b));
        }

        /// <summary>
        /// CompareTo(other, StringComparison) - OrdinalIgnoreCase では大文字小文字の差が 0 になる
        /// </summary>
        [Theory]
        [InlineData(StringComparison.Ordinal, false)]
        [InlineData(StringComparison.OrdinalIgnoreCase, true)]
        public void CompareTo_StringComparison_ReturnsExpected(StringComparison comparisonType, bool isZero)
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abc");

            // Act
            var result = a.CompareTo(b, comparisonType);

            // Assert
            Assert.Equal(isZero, result == 0);
        }

        /// <summary>
        /// CompareTo(Utf8StringMemory, StringComparison) - Ordinal でバイト順を返す
        /// </summary>
        [Fact]
        public void CompareTo_Utf8StringMemoryOrdinal_ReturnsNegative()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringMemory b = new(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = a.CompareTo(b, StringComparison.Ordinal);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// CompareTo(Utf8StringSequence, StringComparison) - 複数セグメントのシーケンスと比較できる
        /// </summary>
        [Fact]
        public void CompareTo_Utf8StringSequenceOrdinalIgnoreCase_ReturnsZero()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABCdef");
            var b = CreateSequence("abc", "DEF");

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// CompareTo(other, CompareInfo, CompareOptions) - IgnoreSymbols で記号の差が無視される
        /// </summary>
        [Fact]
        public void CompareTo_CompareInfoIgnoreSymbols_ReturnsZero()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("a-b");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("ab");

            // Act
            var result = a.CompareTo(b, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.IgnoreSymbols);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// CompareTo(Utf8StringMemory, CompareInfo, CompareOptions) - OrdinalIgnoreCase が適用される
        /// </summary>
        [Fact]
        public void CompareTo_Utf8StringMemoryCompareInfoOrdinalIgnoreCase_ReturnsZero()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringMemory b = new(Encoding.UTF8.GetBytes("abc"));

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.OrdinalIgnoreCase));
        }

        /// <summary>
        /// CompareTo(Utf8StringSequence, CompareInfo, CompareOptions) - 複数セグメントのシーケンスと比較できる
        /// </summary>
        [Fact]
        public void CompareTo_Utf8StringSequenceCompareInfoOrdinal_ReturnsZero()
        {
            // Arrange
            Utf8StringSpan a = Encoding.UTF8.GetBytes("HelloWorld");
            var b = CreateSequence("Hello", "World");

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.Ordinal));
        }

        /// <summary>
        /// CompareTo(object) - 常に NotSupportedException がスローされる
        /// </summary>
        [Fact]
        public void CompareTo_Object_AnyObject_ThrowsNotSupportedException()
        {
            // Act & Assert
            Assert.Throws<NotSupportedException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                span.CompareTo((object)"abc");
            });
        }

        #endregion
    }
}
