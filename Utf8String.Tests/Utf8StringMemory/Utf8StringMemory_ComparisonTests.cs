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
    /// Utf8StringMemory 構造体の等値・ハッシュ・文字列表現の単体テスト
    /// </summary>
    public class Utf8StringMemory_ComparisonTests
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

        #region Equals(Utf8StringMemory / Utf8StringSpan / Utf8StringSequence)

        /// <summary>
        /// Equals(Utf8StringMemory) - バイト列が同一の場合 true、それ以外の場合 false
        /// </summary>
        [Theory]
        [InlineData("Hello", "Hello", true)]
        [InlineData("Hello", "hello", false)]
        [InlineData("Hello", "Hell", false)]
        [InlineData("Hello", "Hello!", false)]
        [InlineData("", "", true)]
        [InlineData("", "a", false)]
        [InlineData("日本語", "日本語", true)]
        [InlineData("日本語", "日本", false)]
        [InlineData("\U0001F600", "\U0001F600", true)]
        [InlineData("\U0001F600", "\U0001F601", false)]
        public void Equals_Utf8StringMemory_ByteEquality(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            bool result = a.Equals(b);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory) - 参照元配列が異なる同じ内容のインスタンスでも true
        /// </summary>
        [Fact]
        public void Equals_Utf8StringMemory_DifferentBackingArrays_ReturnsTrue()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("same content");
            Utf8StringMemory b = Encoding.UTF8.GetBytes("same content");

            // Act & Assert
            Assert.True(a.Equals(b));
            Assert.False(ReferenceEquals(a.ToArray(), b.ToArray()));
        }

        /// <summary>
        /// Equals(Utf8StringSpan) - バイト列が同一の場合 true、それ以外の場合 false
        /// </summary>
        [Theory]
        [InlineData("Hello", "Hello", true)]
        [InlineData("Hello", "hello", false)]
        [InlineData("Hello", "Hello!", false)]
        [InlineData("", "", true)]
        [InlineData("あいう", "あいう", true)]
        public void Equals_Utf8StringSpan_ByteEquality(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringSpan b = Encoding.UTF8.GetBytes(right);

            // Act
            bool result = a.Equals(b);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringSequence) - 単一セグメントおよび複数セグメントで正しく判定する
        /// </summary>
        [Theory]
        [InlineData("Hello", new[] { "Hello" }, true)]
        [InlineData("Hello", new[] { "Hel", "lo" }, true)]
        [InlineData("Hello", new[] { "H", "e", "l", "l", "o" }, true)]
        [InlineData("Hello", new[] { "Hel", "lx" }, false)]
        [InlineData("Hello", new[] { "Hell" }, false)]
        [InlineData("Hello", new[] { "Hello!" }, false)]
        [InlineData("", new[] { "" }, true)]
        [InlineData("日本語", new[] { "日本", "語" }, true)]
        public void Equals_Utf8StringSequence_MultiSegment_ReturnsExpected(string left, string[] parts, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringSequence b = CreateSequence(parts);

            // Act
            bool result = a.Equals(b);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringSequence) - 空のシーケンスと空のメモリは等しい
        /// </summary>
        [Fact]
        public void Equals_Utf8StringSequence_BothEmpty_ReturnsTrue()
        {
            // Arrange
            Utf8StringMemory a = Utf8StringMemory.Empty;
            Utf8StringSequence b = default;

            // Act & Assert
            Assert.True(a.Equals(b));
        }

        #endregion

        #region Equals(..., StringComparison)

        /// <summary>
        /// Equals(Utf8StringMemory, StringComparison) - Ordinal はバイト単位で一致を判定する
        /// </summary>
        [Theory]
        [InlineData("Hello", "Hello", true)]
        [InlineData("Hello", "hello", false)]
        [InlineData("HELLO", "hello", false)]
        [InlineData("", "", true)]
        [InlineData("abc", "abc", true)]
        public void Equals_MemoryOrdinal_DoesByteWiseComparison(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            bool result = a.Equals(b, StringComparison.Ordinal);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory, StringComparison) - OrdinalIgnoreCase は大文字小文字を無視する
        /// </summary>
        [Theory]
        [InlineData("Hello", "hello", true)]
        [InlineData("HELLO", "hello", true)]
        [InlineData("Hello", "World", false)]
        [InlineData("Hello", "Hell", false)]
        [InlineData("", "", true)]
        public void Equals_MemoryOrdinalIgnoreCase_IgnoresAsciiCase(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            bool result = a.Equals(b, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory, StringComparison) - InvariantCulture はカルチャー依存の一致を判定する
        /// </summary>
        [Theory]
        [InlineData("Hello", "hello", false)]
        [InlineData("Hello", "Hello", true)]
        [InlineData("Hello", "HELLO", false)]
        public void Equals_MemoryInvariantCulture_UsesCultureRules(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            bool result = a.Equals(b, StringComparison.InvariantCulture);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringMemory, StringComparison) - InvariantCultureIgnoreCase は大文字小文字を無視する
        /// </summary>
        [Theory]
        [InlineData("Hello", "hello", true)]
        [InlineData("HELLO", "hello", true)]
        [InlineData("Hello", "World", false)]
        public void Equals_MemoryInvariantCultureIgnoreCase_IgnoresCase(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            bool result = a.Equals(b, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringSpan, StringComparison) - Ordinal / OrdinalIgnoreCase の両方に対応する
        /// </summary>
        [Fact]
        public void Equals_SpanWithComparison_SupportsOrdinalAndIgnoreCase()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("abc");

            // Act & Assert
            Assert.False(a.Equals(b, StringComparison.Ordinal));
            Assert.True(a.Equals(b, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Equals(Utf8StringSequence, StringComparison) - 複数セグメントでも比較できる
        /// </summary>
        [Fact]
        public void Equals_SequenceWithComparison_IgnoresSegmentBoundaries()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("ABC");
            Utf8StringSequence b = CreateSequence("a", "B", "c");

            // Act & Assert
            Assert.False(a.Equals(b, StringComparison.Ordinal));
            Assert.True(a.Equals(b, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Equals(..., StringComparison) - 不正な UTF-8 を含んでも例外を投げず U+FFFD として比較する
        /// </summary>
        [Fact]
        public void Equals_InvalidUtf8_DoesNotThrow()
        {
            // Arrange
            Utf8StringMemory a = new byte[] { (byte)'A', 0xC3, 0x28, (byte)'B' };
            Utf8StringMemory b = Encoding.UTF8.GetBytes("A\uFFFD(B");

            // Act
            bool ordinal = a.Equals(b, StringComparison.Ordinal);
            bool culture = a.Equals(b, StringComparison.InvariantCulture);

            // Assert
            Assert.False(ordinal);
            Assert.True(culture);
        }

        #endregion

        #region Equals(..., CompareInfo, CompareOptions)

        /// <summary>
        /// Equals(Utf8StringMemory, CompareInfo, CompareOptions) - IgnoreCase で一致を判定する
        /// </summary>
        [Theory]
        [InlineData("Hello", "hello", CompareOptions.IgnoreCase, true)]
        [InlineData("Hello", "hello", CompareOptions.None, false)]
        [InlineData("Hello", "Hello", CompareOptions.None, true)]
        [InlineData("Hello", "hello", CompareOptions.Ordinal, false)]
        [InlineData("Hello", "Hello", CompareOptions.Ordinal, true)]
        public void Equals_MemoryCompareInfoOptions_ReturnsExpected(string left, string right, CompareOptions options, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act
            bool result = a.Equals(b, CultureInfo.InvariantCulture.CompareInfo, options);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// Equals(Utf8StringSpan, CompareInfo, CompareOptions) - スパン相手でも同じ結果になる
        /// </summary>
        [Fact]
        public void Equals_SpanCompareInfoOptions_MatchesMemoryBehavior()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSpan b = Encoding.UTF8.GetBytes("hello");
            CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

            // Act & Assert
            Assert.True(a.Equals(b, info, CompareOptions.IgnoreCase));
            Assert.False(a.Equals(b, info, CompareOptions.None));
        }

        /// <summary>
        /// Equals(Utf8StringSequence, CompareInfo, CompareOptions) - シーケンス相手でも同じ結果になる
        /// </summary>
        [Fact]
        public void Equals_SequenceCompareInfoOptions_MatchesMemoryBehavior()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSequence b = CreateSequence("he", "llo");
            CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

            // Act & Assert
            Assert.True(a.Equals(b, info, CompareOptions.IgnoreCase));
            Assert.False(a.Equals(b, info, CompareOptions.None));
        }

        /// <summary>
        /// Equals(..., CompareInfo, CompareOptions) - compareInfo が null の場合 ArgumentNullException をスローする
        /// </summary>
        [Fact]
        public void Equals_NullCompareInfo_ThrowsArgumentNullException()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            Utf8StringMemory b = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => a.Equals(b, null!, CompareOptions.None));
        }

        #endregion

        #region Equals(object)

        /// <summary>
        /// Equals(object) - ボックス化された Utf8StringMemory に対して正しく判定する
        /// </summary>
        [Fact]
        public void Equals_Object_BoxedUtf8StringMemory_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            object same = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            object different = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act & Assert
            Assert.True(a.Equals(same));
            Assert.False(a.Equals(different));
        }

        /// <summary>
        /// Equals(object) - null および他の型の場合は false
        /// </summary>
        [Theory]
        [InlineData(null)]
        [InlineData("Hello")]
        [InlineData(42)]
        public void Equals_Object_NullOrOtherType_ReturnsFalse(object? other)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.False(a.Equals(other));
        }

        /// <summary>
        /// Equals(object) - Utf8StringSequence のボックス値でも false
        /// </summary>
        /// <remarks>
        /// override Equals(object) は Utf8StringMemory 以外を許可しないため、
        /// 内容が同じでも型が違えば false になる。
        /// Utf8StringSpan は ref struct のためボックス化できない点に注意。
        /// </remarks>
        [Fact]
        public void Equals_Object_BoxedOtherUtf8Type_ReturnsFalse()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("Hello");
            Utf8StringMemory a = bytes;
            object sequence = new Utf8StringSequence(bytes);

            // Act & Assert
            Assert.False(a.Equals(sequence));
        }

        #endregion

        #region 等値演算子 == / !=

        /// <summary>
        /// == / != 演算子 (Utf8StringMemory 同士) - 内容により判定する
        /// </summary>
        [Theory]
        [InlineData("Hello", "Hello", true)]
        [InlineData("Hello", "hello", false)]
        [InlineData("", "", true)]
        [InlineData("Hello", "World", false)]
        public void Operators_MemoryEquality_ReturnsExpected(string left, string right, bool expected)
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes(left);
            Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

            // Act & Assert
            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        /// <summary>
        /// == / != 演算子 (Utf8StringMemory と Utf8StringSpan)
        /// </summary>
        [Fact]
        public void Operators_MemoryAgainstSpan_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSpan same = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSpan different = Encoding.UTF8.GetBytes("World");

            // Act & Assert
            Assert.True(a == same);
            Assert.False(a != same);
            Assert.False(a == different);
            Assert.True(a != different);
        }

        /// <summary>
        /// == / != 演算子 (Utf8StringMemory と Utf8StringSequence)
        /// </summary>
        [Fact]
        public void Operators_MemoryAgainstSequence_ReturnsExpected()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSequence same = CreateSequence("He", "llo");
            Utf8StringSequence different = CreateSequence("He", "lx");

            // Act & Assert
            Assert.True(a == same);
            Assert.False(a != same);
            Assert.False(a == different);
            Assert.True(a != different);
        }

        /// <summary>
        /// == 演算子 - 空のインスタンス同士は等しい
        /// </summary>
        [Fact]
        public void Operators_EmptyInstances_AreEqual()
        {
            // Arrange
            Utf8StringMemory a = Utf8StringMemory.Empty;
            Utf8StringMemory b = new Utf8StringMemory(Array.Empty<byte>());

            // Act & Assert
            Assert.True(a == b);
            Assert.False(a != b);
        }

        #endregion

        #region GetHashCode

        /// <summary>
        /// GetHashCode - 同じ内容のインスタンスは同じハッシュコードを返す
        /// </summary>
        [Fact]
        public void GetHashCode_EqualContent_ReturnsSameHash()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello, World");
            Utf8StringMemory b = Encoding.UTF8.GetBytes("Hello, World");

            // Act & Assert
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        /// <summary>
        /// GetHashCode - 配列の一部をスライスしても同じ内容のハッシュと一致する
        /// </summary>
        [Fact]
        public void GetHashCode_SlicedArray_MatchesFullArrayHash()
        {
            // Arrange
            byte[] buffer = Encoding.UTF8.GetBytes("XXHelloYY");
            Utf8StringMemory sliced = new Utf8StringMemory(buffer, 2, 5);
            Utf8StringMemory standalone = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.Equal(standalone.GetHashCode(), sliced.GetHashCode());
        }

        /// <summary>
        /// GetHashCode - Utf8StringSpan と同じ内容なら同じハッシュコードを返す
        /// </summary>
        [Fact]
        public void GetHashCode_MatchesUtf8StringSpanHash()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("Hello, World");
            Utf8StringMemory memory = bytes;
            Utf8StringSpan span = bytes;

            // Act & Assert
            Assert.Equal(span.GetHashCode(), memory.GetHashCode());
        }

        /// <summary>
        /// GetHashCode - 空のインスタンスは一貫したハッシュコードを返す
        /// </summary>
        [Fact]
        public void GetHashCode_Empty_ReturnsConsistentHash()
        {
            // Arrange
            Utf8StringMemory empty = Utf8StringMemory.Empty;

            // Act
            int first = empty.GetHashCode();
            int second = empty.GetHashCode();

            // Assert
            Assert.Equal(first, second);
            Assert.Equal(Utf8StringSpan.Empty.GetHashCode(), first);
        }

        /// <summary>
        /// GetHashCode - 異なる内容は異なるハッシュコードを返す
        /// </summary>
        [Fact]
        public void GetHashCode_DifferentContent_ReturnsDifferentHash()
        {
            // Arrange
            Utf8StringMemory a = Encoding.UTF8.GetBytes("Hello");
            Utf8StringMemory b = Encoding.UTF8.GetBytes("World");

            // Act & Assert
            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        /// <summary>
        /// GetHashCode - 辞書のキーとして使用できる
        /// </summary>
        [Fact]
        public void GetHashCode_UsedAsDictionaryKey_Works()
        {
            // Arrange
            var dictionary = new Dictionary<Utf8StringMemory, int>();
            Utf8StringMemory key = Encoding.UTF8.GetBytes("key");
            Utf8StringMemory equalKey = Encoding.UTF8.GetBytes("key");

            // Act
            dictionary[key] = 42;

            // Assert
            Assert.True(dictionary.ContainsKey(equalKey));
            Assert.Equal(42, dictionary[equalKey]);
        }

        #endregion

        #region ToString / ISpanFormattable / IUtf8SpanFormattable

        /// <summary>
        /// ToString - UTF-8 バイトを文字列へ変換する
        /// </summary>
        [Theory]
        [InlineData("Hello")]
        [InlineData("")]
        [InlineData("日本語")]
        [InlineData("\U0001F600")]
        [InlineData("mixed 混在 123 !@#")]
        public void ToString_ReturnsDecodedString(string value)
        {
            // Arrange
            Utf8StringMemory memory = Encoding.UTF8.GetBytes(value);

            // Act
            string result = memory.ToString();

            // Assert
            Assert.Equal(value, result);
        }

        /// <summary>
        /// ToString - 不正な UTF-8 は U+FFFD に変換される
        /// </summary>
        [Fact]
        public void ToString_InvalidUtf8_ReturnsReplacementCharacter()
        {
            // Arrange
            Utf8StringMemory memory = new byte[] { (byte)'A', 0xC3, 0x28, (byte)'B' };

            // Act
            string result = memory.ToString();

            // Assert
            Assert.Equal("A\uFFFD(B", result);
        }

        /// <summary>
        /// ToString(format, formatProvider) - 両方の引数は無視され ToString() と同じ結果になる
        /// </summary>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("X")]
        [InlineData("N2")]
        public void ToString_FormatAndProvider_AreIgnored(string? format)
        {
            // Arrange
            Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

            // Act
            string result = memory.ToString(format, CultureInfo.InvariantCulture);

            // Assert
            Assert.Equal("Hello", result);
        }

        /// <summary>
        /// ISpanFormattable.TryFormat(Span&lt;char&gt;) - インターフェース経由でも同じ結果になる
        /// </summary>
        [Fact]
        public void ISpanFormattable_TryFormat_WritesUtf16Chars()
        {
            // Arrange
            // TryFormat(Span<char>) は宛先長さを UTF-8 バイト長と比較するため、
            // 文字数ではなくバイト数以上のバッファが必要になる。
            Utf8StringMemory memory = Encoding.UTF8.GetBytes("日本語");
            ISpanFormattable formattable = memory;
            char[] buffer = new char[16];

            // Act
            bool result = formattable.TryFormat(buffer, out int charsWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(3, charsWritten);
            Assert.Equal("日本語", new string(buffer, 0, charsWritten));
        }

        /// <summary>
        /// IUtf8SpanFormattable.TryFormat(Span&lt;byte&gt;) - インターフェース経由で UTF-8 を書き込む
        /// </summary>
        [Fact]
        public void IUtf8SpanFormattable_TryFormat_WritesUtf8Bytes()
        {
            // Arrange
            Utf8StringMemory memory = Encoding.UTF8.GetBytes("日本語");
            IUtf8SpanFormattable formattable = memory;
            byte[] buffer = new byte[32];

            // Act
            bool result = formattable.TryFormat(buffer, out int bytesWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(9, bytesWritten);
            Assert.Equal("日本語", Encoding.UTF8.GetString(buffer, 0, bytesWritten));
        }

        #endregion
    }
}
