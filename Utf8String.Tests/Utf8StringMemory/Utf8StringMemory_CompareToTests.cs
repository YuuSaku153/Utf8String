// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemory 構造体の順序比較（CompareOrdinal / CompareTo）の単体テスト
    /// </summary>
    public class Utf8StringMemory_CompareToTests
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

        #region CompareOrdinal

        /// <summary>
        /// CompareOrdinal(Utf8StringMemory) - バイト単位で順序を比較する
        /// </summary>
        [Theory]
        [InlineData("abc", "abc", 0)]
        [InlineData("abc", "abd", -1)]
        [InlineData("abd", "abc", 1)]
        [InlineData("abc", "ab", 1)]
        [InlineData("ab", "abc", -1)]
        [InlineData("", "", 0)]
        [InlineData("", "a", -1)]
        [InlineData("a", "", 1)]
        public void CompareOrdinal_Memory_ReturnsExpected(string left, string right, int expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            int result = a.CompareOrdinal(b);

            // Assert
            Assert.Equal(expected, Math.Sign(result));
        }

        /// <summary>
        /// CompareOrdinal(Utf8StringSpan) - スパン相手でもバイト単位の順序を返す
        /// </summary>
        [Fact]
        public void CompareOrdinal_Span_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("abc");
            Utf8StringSpan smaller = Encoding.UTF8.GetBytes("abb");
            Utf8StringSpan larger = Encoding.UTF8.GetBytes("abd");
            Utf8StringSpan same = Encoding.UTF8.GetBytes("abc");

            // Act & Assert
            Assert.True(a.CompareOrdinal(smaller) > 0);
            Assert.True(a.CompareOrdinal(larger) < 0);
            Assert.Equal(0, a.CompareOrdinal(same));
        }

        /// <summary>
        /// CompareOrdinal(Utf8StringSequence) - セグメント境界をまたいでも比較できる
        /// </summary>
        [Theory]
        [InlineData("Hello", new[] { "Hello" }, 0)]
        [InlineData("Hello", new[] { "Hel", "lo" }, 0)]
        [InlineData("Hello", new[] { "Hel", "lp" }, -1)]
        [InlineData("Hello", new[] { "H", "e", "l", "l", "o" }, 0)]
        [InlineData("Hello", new[] { "Hell" }, 1)]
        [InlineData("Ab", new[] { "a", "b" }, -1)]
        public void CompareOrdinal_Sequence_ReturnsExpected(string left, string[] parts, int expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringSequence b = CreateSequence(parts);

            // Act
            int result = a.CompareOrdinal(b);

            // Assert
            Assert.Equal(expected, Math.Sign(result));
        }

        /// <summary>
        /// CompareOrdinal - マルチバイト文字はバイト値で順序が決まる
        /// </summary>
        [Fact]
        public void CompareOrdinal_MultiByte_UsesByteOrder()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("あ");
            Utf8StringMemory b = Encoding.UTF8.GetBytes("い");

            // Act
            int result = a.CompareOrdinal(b);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// CompareOrdinal - 4 バイトのルーンを含む値を比較できる
        /// </summary>
        [Fact]
        public void CompareOrdinal_FourByteRune_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("a\U0001F600");
            Utf8StringMemory b = Encoding.UTF8.GetBytes("a\U0001F601");

            // Act
            int result = a.CompareOrdinal(b);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// CompareOrdinal - Ordinal はカルチャー依存の順序と異なる結果になり得る
        /// </summary>
        /// <remarks>
        /// バイト値では "Z" (0x5A) &lt; "a" (0x61) だが、カルチャー依存の比較では "a" &lt; "Z" になる。
        /// </remarks>
        [Fact]
        public void CompareOrdinal_DiffersFromCultureSensitiveOrder()
        {
            // Arrange
            Utf8StringMemory upper = Encoding.UTF8.GetBytes("Z");
            Utf8StringMemory lower = Encoding.UTF8.GetBytes("a");

            // Act
            int ordinal = upper.CompareOrdinal(lower);
            int culture = upper.CompareTo(lower);

            // Assert
            Assert.True(ordinal < 0);
            Assert.True(culture > 0);
        }

        #endregion

        #region CompareTo(Utf8StringMemory / Span / Sequence)

        /// <summary>
        /// CompareTo(Utf8StringMemory) - CurrentCulture で順序を比較する
        /// </summary>
        [Theory]
        [InlineData("abc", "abc", 0)]
        [InlineData("abc", "abd", -1)]
        [InlineData("abd", "abc", 1)]
        [InlineData("", "", 0)]
        [InlineData("a", "ab", -1)]
        public void CompareTo_Memory_UsesCurrentCulture(string left, string right, int expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            int result = a.CompareTo(b);

            // Assert
            Assert.Equal(expected, Math.Sign(result));
        }

        /// <summary>
        /// CompareTo(Utf8StringSpan) - スパン相手と比較する
        /// </summary>
        [Fact]
        public void CompareTo_Span_UsesCurrentCulture()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("abc");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abd");

            // Act & Assert
            Assert.True(a.CompareTo(b) < 0);
            Assert.True(b.CompareTo(a) > 0);
        }

        /// <summary>
        /// CompareTo(Utf8StringSequence) - 複数セグメントの相手と比較する
        /// </summary>
        [Fact]
        public void CompareTo_Sequence_UsesCurrentCulture()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("abc");
            Utf8StringSequence smaller = CreateSequence("a", "bb");
            Utf8StringSequence same = CreateSequence("a", "b", "c");

            // Act & Assert
            Assert.True(a.CompareTo(smaller) > 0);
            Assert.Equal(0, a.CompareTo(same));
        }

        #endregion

        #region CompareTo(..., StringComparison)

        /// <summary>
        /// CompareTo(Utf8StringMemory, StringComparison) - Ordinal はバイト単位の差を返す
        /// </summary>
        [Theory]
        [InlineData("abc", "abc", 0)]
        [InlineData("abc", "abd", -1)]
        [InlineData("abd", "abc", 1)]
        [InlineData("abc", "ab", 1)]
        [InlineData("Z", "a", -1)]
        public void CompareTo_MemoryOrdinal_ReturnsByteDifference(string left, string right, int expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            int result = a.CompareTo(b, StringComparison.Ordinal);

            // Assert
            Assert.Equal(expected, Math.Sign(result));
        }

        /// <summary>
        /// CompareTo(Utf8StringMemory, StringComparison) - OrdinalIgnoreCase は大文字小文字を無視する
        /// </summary>
        [Theory]
        [InlineData("HELLO", "hello", 0)]
        [InlineData("ABC", "abd", -1)]
        [InlineData("abd", "ABC", 1)]
        public void CompareTo_MemoryOrdinalIgnoreCase_IgnoresCase(string left, string right, int expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            int result = a.CompareTo(b, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(expected, Math.Sign(result));
        }

        /// <summary>
        /// CompareTo(Utf8StringSpan, StringComparison) - スパン相手でも比較種別が効く
        /// </summary>
        [Fact]
        public void CompareTo_SpanOrdinalIgnoreCase_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abc");

            // Act & Assert
            Assert.True(a.CompareTo(b, StringComparison.Ordinal) < 0);
            Assert.Equal(0, a.CompareTo(b, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// CompareTo(Utf8StringSequence, StringComparison) - シーケンス相手でも比較種別が効く
        /// </summary>
        [Fact]
        public void CompareTo_SequenceOrdinalIgnoreCase_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringSequence b = CreateSequence("a", "B", "c");

            // Act & Assert
            Assert.True(a.CompareTo(b, StringComparison.Ordinal) < 0);
            Assert.Equal(0, a.CompareTo(b, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// CompareTo(..., StringComparison) - 不正な UTF-8 を含んでも例外を投げない
        /// </summary>
        [Fact]
        public void CompareTo_InvalidUtf8_DoesNotThrow()
        {
            // Arrange
            Utf8StringMemory a = new byte[] { (byte)'A', 0xC3, 0x28 };
            Utf8StringMemory b = Encoding.UTF8.GetBytes("A\uFFFD(");

            // Act
            int culture = a.CompareTo(b, StringComparison.InvariantCulture);

            // Assert
            Assert.Equal(0, culture);
        }

        #endregion

        #region CompareTo(..., CompareInfo, CompareOptions)

        /// <summary>
        /// CompareTo(Utf8StringMemory, CompareInfo, CompareOptions) - オプションに従って順序を返す
        /// </summary>
        /// <remarks>
        /// InvariantCulture の既定のソートでは小文字が大文字より前に並ぶため、
        /// CompareOptions.None では "HELLO" は "hello" より後ろ（正の値）になる。
        /// CompareOptions.Ordinal はバイト順なので "HELLO" が "hello" より前（負の値）になる。
        /// </remarks>
        [Theory]
        [InlineData("HELLO", "hello", CompareOptions.IgnoreCase, 0)]
        [InlineData("HELLO", "hello", CompareOptions.None, 1)]
        [InlineData("HELLO", "HELLO", CompareOptions.None, 0)]
        [InlineData("HELLO", "hello", CompareOptions.Ordinal, -1)]
        [InlineData("abc", "abd", CompareOptions.None, -1)]
        [InlineData("abd", "abc", CompareOptions.None, 1)]
        public void CompareTo_MemoryCompareInfoOptions_ReturnsExpected(string left, string right, CompareOptions options, int expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);
            CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

            // Act
            int result = a.CompareTo(b, info, options);

            // Assert
            Assert.Equal(expected, Math.Sign(result));
        }

        /// <summary>
        /// CompareTo(Utf8StringSpan, CompareInfo, CompareOptions) - スパン相手でも同じ結果になる
        /// </summary>
        [Fact]
        public void CompareTo_SpanCompareInfoOptions_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("HELLO");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("hello");
            CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b, info, CompareOptions.IgnoreCase));
            Assert.True(a.CompareTo(b, info, CompareOptions.None) > 0);
        }

        /// <summary>
        /// CompareTo(Utf8StringSequence, CompareInfo, CompareOptions) - シーケンス相手でも同じ結果になる
        /// </summary>
        [Fact]
        public void CompareTo_SequenceCompareInfoOptions_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("HELLO");
            Utf8StringSequence b = CreateSequence("he", "LLO");
            CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b, info, CompareOptions.IgnoreCase));
            Assert.True(a.CompareTo(b, info, CompareOptions.None) > 0);
        }

        /// <summary>
        /// CompareTo(..., CompareInfo, CompareOptions) - compareInfo が null の場合 NullReferenceException をスローする
        /// </summary>
        [Fact]
        public void CompareTo_NullCompareInfo_ThrowsArgumentNullException()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            Utf8StringMemory b = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.Throws<ArgumentNullException> (() => a.CompareTo(b, null!, CompareOptions.None));
        }

        #endregion

        #region CompareTo(object)

        /// <summary>
        /// CompareTo(object) - null より後ろ（正の値）を返す
        /// </summary>
        [Fact]
        public void CompareTo_Object_Null_ReturnsOne()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.Equal(1, a.CompareTo((object?)null));
        }

        /// <summary>
        /// CompareTo(object) - ボックス化された Utf8StringMemory と比較する
        /// </summary>
        [Fact]
        public void CompareTo_Object_BoxedUtf8StringMemory_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("abc");
            object same = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            object larger = new Utf8StringMemory(Encoding.UTF8.GetBytes("abd"));

            // Act & Assert
            Assert.Equal(0, a.CompareTo(same));
            Assert.True(a.CompareTo(larger) < 0);
        }

        /// <summary>
        /// CompareTo(object) - 他の型の場合は ArgumentException をスローする
        /// </summary>
        [Theory]
        [InlineData("string")]
        [InlineData(42)]
        public void CompareTo_Object_OtherType_ThrowsArgumentException(object? other)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("abc");

            // Act & Assert
            Assert.Throws<ArgumentException>(() => a.CompareTo(other));
        }

        #endregion

        #region インターフェース経由の呼び出し

        /// <summary>
        /// IComparable&lt;Utf8StringMemory&gt; - インターフェース経由で比較できる
        /// </summary>
        [Fact]
        public void IComparableOfMemory_ViaInterface_Works()
        {
            // Arrange
            IComparable<Utf8StringMemory> a = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            Utf8StringMemory b = Encoding.UTF8.GetBytes("abd");

            // Act & Assert
            Assert.True(a.CompareTo(b) < 0);
        }

        /// <summary>
        /// IComparable&lt;Utf8StringSpan&gt; - インターフェース経由で比較できる
        /// </summary>
        [Fact]
        public void IComparableOfSpan_ViaInterface_Works()
        {
            // Arrange
            IComparable<Utf8StringSpan> a = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abc");

            // Act & Assert
            Assert.Equal(0, a.CompareTo(b));
        }

        /// <summary>
        /// IComparable&lt;Utf8StringSequence&gt; - インターフェース経由で比較できる
        /// </summary>
        [Fact]
        public void IComparableOfSequence_ViaInterface_Works()
        {
            // Arrange
            IComparable<Utf8StringSequence> a = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            Utf8StringSequence b = CreateSequence("a", "bb");

            // Act & Assert
            Assert.True(a.CompareTo(b) > 0);
        }

        /// <summary>
        /// IEquatable&lt;T&gt; - 3 種類のインターフェース経由で等値判定できる
        /// </summary>
        [Fact]
        public void IEquatable_ViaInterface_Works()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("Hello");
            IEquatable<Utf8StringMemory> asMemory = new Utf8StringMemory(bytes);
            IEquatable<Utf8StringSpan> asSpan = new Utf8StringMemory(bytes);
            IEquatable<Utf8StringSequence> asSequence = new Utf8StringMemory(bytes);

            // Act & Assert
            Assert.True(asMemory.Equals(new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"))));
            Assert.True(asSpan.Equals(new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"))));
            Assert.True(asSequence.Equals(new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"))));
        }

        /// <summary>
        /// IComparable - 非ジェネリックインターフェース経由でも比較できる
        /// </summary>
        [Fact]
        public void IComparable_NonGeneric_ViaInterface_Works()
        {
            // Arrange
            IComparable a = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            object b = new Utf8StringMemory(Encoding.UTF8.GetBytes("abd"));

            // Act & Assert
            Assert.True(a.CompareTo(b) < 0);
        }

        /// <summary>
        /// List.Sort - Utf8StringMemory をバイト順にソートできる
        /// </summary>
        [Fact]
        public void ListSort_UsingCompareOrdinal_SortsByBytes()
        {
            // Arrange
            var list = new List<Utf8StringMemory>
            {
                Encoding.UTF8.GetBytes("cherry"),
                Encoding.UTF8.GetBytes("apple"),
                Encoding.UTF8.GetBytes("banana"),
            };

            // Act
            list.Sort((x, y) => x.CompareOrdinal(y));

            // Assert
            Assert.Equal(new[] { "apple", "banana", "cherry" }, list.Select(x => x.ToString()).ToArray());
        }

        #endregion
    }
}
