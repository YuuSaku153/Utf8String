// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Text;
using YuuSaku.Text;

namespace Utf8String.Tests;

/// <summary>
/// <see cref="Utf8StringSequence"/> の CompareOrdinal / CompareTo 系メソッドに関するテスト。
/// </summary>
public class Utf8StringSequence_CompareToTests
{
    /// <summary>
    /// 指定された文字列配列からマルチセグメントの <see cref="Utf8StringSequence"/> を生成する。
    /// </summary>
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
    /// CompareOrdinal(Utf8StringSequence) - バイト順で比較する
    /// </summary>
    [Theory]
    [InlineData("Apple", "Banana", -1)]
    [InlineData("Banana", "Apple", 1)]
    [InlineData("Apple", "Apple", 0)]
    [InlineData("ABC", "ABCD", -1)]
    [InlineData("ABCD", "ABC", 1)]
    [InlineData("", "", 0)]
    [InlineData("", "A", -1)]
    [InlineData("HELLO", "hello", -1)]
    public void CompareOrdinal_Utf8StringSequence_ReturnsExpected(string left, string right, int expected)
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes(left);
        Utf8StringSequence b = Encoding.UTF8.GetBytes(right);

        // Act
        int result = a.CompareOrdinal(b);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareOrdinal(Utf8StringSequence) - セグメント分割の影響を受けない
    /// </summary>
    [Theory]
    [InlineData("Hello", new[] { "Hello" }, 0)]
    [InlineData("Hello", new[] { "He", "llo" }, 0)]
    [InlineData("Hello", new[] { "He", "lx" }, -1)]
    [InlineData("Hello", new[] { "He", "ll" }, 1)]
    [InlineData("Hello", new[] { "H", "e", "l", "l", "o", "!" }, -1)]
    public void CompareOrdinal_Utf8StringSequence_SegmentLayoutDoesNotMatter(string left, string[] parts, int expected)
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes(left);
        Utf8StringSequence b = CreateSequence(parts);

        // Act
        int result = a.CompareOrdinal(b);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareOrdinal(Utf8StringMemory) - シーケンスとメモリをバイト順で比較する
    /// </summary>
    [Theory]
    [InlineData("Apple", "Banana", -1)]
    [InlineData("Apple", "Apple", 0)]
    [InlineData("Banana", "Apple", 1)]
    public void CompareOrdinal_Utf8StringMemory_ReturnsExpected(string left, string right, int expected)
    {
        // Arrange
        Utf8StringSequence a = CreateSequence(left);
        Utf8StringMemory b = Encoding.UTF8.GetBytes(right);

        // Act
        int result = a.CompareOrdinal(b);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareOrdinal(Utf8StringSpan) - シーケンスとスパンをバイト順で比較する
    /// </summary>
    [Theory]
    [InlineData("Apple", "Banana", -1)]
    [InlineData("Apple", "Apple", 0)]
    [InlineData("Banana", "Apple", 1)]
    public void CompareOrdinal_Utf8StringSpan_ReturnsExpected(string left, string right, int expected)
    {
        // Arrange
        Utf8StringSequence a = CreateSequence(left);
        Utf8StringSpan b = Encoding.UTF8.GetBytes(right);

        // Act
        int result = a.CompareOrdinal(b);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareOrdinal - 大文字小文字はバイト順どおりで、カルチャの影響を受けない
    /// </summary>
    [Fact]
    public void CompareOrdinal_IsCultureInvariant()
    {
        // Arrange
        Utf8StringSequence upper = CreateSequence("HELLO");
        Utf8StringSequence lower = CreateSequence("hello");
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            // Act & Assert
            Assert.True(upper.CompareOrdinal(lower) < 0);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    #endregion

    #region CompareTo(Utf8StringSequence / Utf8StringMemory / Utf8StringSpan)

    /// <summary>
    /// CompareTo(Utf8StringSequence) - CurrentCulture で比較する
    /// </summary>
    [Theory]
    [InlineData("Apple", "Banana", -1)]
    [InlineData("Apple", "Apple", 0)]
    [InlineData("Banana", "Apple", 1)]
    [InlineData("", "A", -1)]
    [InlineData("ABC", "ABCD", -1)]
    public void CompareTo_Utf8StringSequence_ReturnsExpected(string left, string right, int expected)
    {
        // Arrange
        Utf8StringSequence a = CreateSequence(left);
        Utf8StringSequence b = Encoding.UTF8.GetBytes(right);

        // Act
        int result = a.CompareTo(b);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareTo(Utf8StringMemory) - シーケンスとメモリを比較する
    /// </summary>
    [Fact]
    public void CompareTo_Utf8StringMemory_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("Apple");
        Utf8StringMemory same = Encoding.UTF8.GetBytes("Apple");
        Utf8StringMemory after = Encoding.UTF8.GetBytes("Banana");

        // Act & Assert
        Assert.Equal(0, Math.Sign(a.CompareTo(same)));
        Assert.True(a.CompareTo(after) < 0);
    }

    /// <summary>
    /// CompareTo(Utf8StringSpan) - シーケンスとスパンを比較する
    /// </summary>
    [Fact]
    public void CompareTo_Utf8StringSpan_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("Apple");
        Utf8StringSpan same = Encoding.UTF8.GetBytes("Apple");
        Utf8StringSpan before = Encoding.UTF8.GetBytes("Aardvark");

        // Act & Assert
        Assert.Equal(0, Math.Sign(a.CompareTo(same)));
        Assert.True(a.CompareTo(before) > 0);
    }

    #endregion

    #region CompareTo(..., StringComparison)

    /// <summary>
    /// CompareTo(..., StringComparison) - Ordinal はバイト順、カルチャ系はカルチャ順で比較する
    /// </summary>
    [Theory]
    [InlineData("HELLO", "hello", StringComparison.Ordinal, -1)]
    [InlineData("HELLO", "hello", StringComparison.OrdinalIgnoreCase, 0)]
    [InlineData("HELLO", "hello", StringComparison.InvariantCulture, 1)]
    [InlineData("HELLO", "hello", StringComparison.InvariantCultureIgnoreCase, 0)]
    [InlineData("Apple", "Banana", StringComparison.Ordinal, -1)]
    [InlineData("Apple", "Apple", StringComparison.CurrentCulture, 0)]
    public void CompareTo_StringComparison_ReturnsExpected(string left, string right, StringComparison comparison, int expected)
    {
        // Arrange
        Utf8StringSequence a = CreateSequence(left);
        Utf8StringSequence b = Encoding.UTF8.GetBytes(right);

        // Act
        int result = a.CompareTo(b, comparison);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareTo(..., StringComparison) - メモリおよびスパンとも比較できる
    /// </summary>
    [Fact]
    public void CompareTo_StringComparison_MemoryAndSpan_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("HELLO");
        Utf8StringSpan span = Encoding.UTF8.GetBytes("HELLO");

        // Act & Assert
        Assert.Equal(0, a.CompareTo(memory, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, a.CompareTo(span, StringComparison.OrdinalIgnoreCase));
        Assert.True(a.CompareTo(memory, StringComparison.Ordinal) != 0);
    }

    /// <summary>
    /// CompareTo(..., StringComparison) - 不正な UTF-8 を含んでも例外を投げない
    /// </summary>
    [Fact]
    public void CompareTo_StringComparison_InvalidUtf8_DoesNotThrow()
    {
        // Arrange
        Utf8StringSequence a = new byte[] { (byte)'A', 0xC3, 0x28 };
        Utf8StringSequence b = Encoding.UTF8.GetBytes("A\uFFFD(");

        // Act
        int culture = a.CompareTo(b, StringComparison.InvariantCulture);
        int ordinal = a.CompareTo(b, StringComparison.Ordinal);

        // Assert
        Assert.Equal(0, culture);
        Assert.True(ordinal != 0);
    }

    #endregion

    #region CompareTo(..., CompareInfo, CompareOptions)

    /// <summary>
    /// CompareTo(..., CompareInfo, CompareOptions) - オプションに従って比較する
    /// </summary>
    [Theory]
    [InlineData("HELLO", "hello", CompareOptions.None, 1)]
    [InlineData("HELLO", "hello", CompareOptions.IgnoreCase, 0)]
    [InlineData("HELLO", "hello", CompareOptions.Ordinal, -1)]
    [InlineData("HELLO", "hello", CompareOptions.OrdinalIgnoreCase, 0)]
    [InlineData("Apple", "Banana", CompareOptions.None, -1)]
    public void CompareTo_CompareInfoOptions_ReturnsExpected(string left, string right, CompareOptions options, int expected)
    {
        // Arrange
        Utf8StringSequence a = CreateSequence(left);
        Utf8StringSequence b = Encoding.UTF8.GetBytes(right);
        CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

        // Act
        int result = a.CompareTo(b, info, options);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareTo(..., CompareInfo, CompareOptions) - メモリおよびスパンとも比較できる
    /// </summary>
    [Fact]
    public void CompareTo_CompareInfoOptions_MemoryAndSpan_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("HELLO");
        Utf8StringSpan span = Encoding.UTF8.GetBytes("HELLO");
        CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

        // Act & Assert
        Assert.Equal(0, a.CompareTo(memory, info, CompareOptions.OrdinalIgnoreCase));
        Assert.Equal(0, a.CompareTo(span, info, CompareOptions.OrdinalIgnoreCase));
    }

    /// <summary>
    /// CompareTo(..., CompareInfo, CompareOptions) - compareInfo が null の場合 ArgumentNullException をスローする
    /// </summary>
    [Fact]
    public void CompareTo_NullCompareInfo_ThrowsArgumentNullException()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("Hello");
        Utf8StringSequence b = Encoding.UTF8.GetBytes("Hello");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => a.CompareTo(b, null!, CompareOptions.None));
    }

    #endregion

    #region CompareTo(object)

    /// <summary>
    /// CompareTo(object) - null よりも大きい値を返す
    /// </summary>
    [Fact]
    public void CompareTo_Null_ReturnsPositive()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("Hello");

        // Act & Assert
        Assert.Equal(1, Math.Sign(a.CompareTo((object?)null)));
    }

    /// <summary>
    /// CompareTo(object) - ボックス化された Utf8StringSequence と比較できる
    /// </summary>
    [Theory]
    [InlineData("Apple", "Banana", -1)]
    [InlineData("Apple", "Apple", 0)]
    [InlineData("Banana", "Apple", 1)]
    public void CompareTo_Object_BoxedUtf8StringSequence_ReturnsExpected(string left, string right, int expected)
    {
        // Arrange
        Utf8StringSequence a = CreateSequence(left);
        object b = CreateSequence(right);

        // Act
        int result = a.CompareTo(b);

        // Assert
        Assert.Equal(expected, Math.Sign(result));
    }

    /// <summary>
    /// CompareTo(object) - 他の型の場合は ArgumentException をスローする
    /// </summary>
    /// <remarks>
    /// string は暗黙的に Utf8StringSequence へ変換できるが、CompareTo(object) の実行時型チェックは
    /// 変換を適用しないため ArgumentException となる。
    /// なお現状のメッセージは <c>nameof(Utf8StringMemory)</c> を参照しており、
    /// <c>nameof(Utf8StringSequence)</c> であるべき箇所として本番側の修正が望ましい。
    /// </remarks>
    [Theory]
    [InlineData("Hello")]
    [InlineData(42)]
    public void CompareTo_Object_OtherType_ThrowsArgumentException(object other)
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("Hello");

        // Act & Assert
        ArgumentException ex = Assert.Throws<ArgumentException>(() => a.CompareTo(other));
        Assert.Equal("other", ex.ParamName);
        Assert.Contains("Object must be of type", ex.Message, StringComparison.Ordinal);
    }

    #endregion

    #region インターフェース経由の呼び出し

    /// <summary>
    /// IComparable&lt;Utf8StringSequence&gt; 経由で CompareTo を呼び出せる
    /// </summary>
    [Fact]
    public void IComparableOfUtf8StringSequence_CompareTo_Works()
    {
        // Arrange
        IComparable<Utf8StringSequence> a = CreateSequence("Apple");
        Utf8StringSequence b = Encoding.UTF8.GetBytes("Banana");

        // Act & Assert
        Assert.True(a.CompareTo(b) < 0);
    }

    /// <summary>
    /// IComparable&lt;Utf8StringMemory&gt; 経由で CompareTo を呼び出せる
    /// </summary>
    [Fact]
    public void IComparableOfUtf8StringMemory_CompareTo_Works()
    {
        // Arrange
        IComparable<Utf8StringMemory> a = CreateSequence("Apple");
        Utf8StringMemory b = Encoding.UTF8.GetBytes("Banana");

        // Act & Assert
        Assert.True(a.CompareTo(b) < 0);
    }

    /// <summary>
    /// IComparable&lt;Utf8StringSpan&gt; 経由で CompareTo を呼び出せる
    /// </summary>
    [Fact]
    public void IComparableOfUtf8StringSpan_CompareTo_Works()
    {
        // Arrange
        IComparable<Utf8StringSpan> a = CreateSequence("Apple");
        Utf8StringSpan b = Encoding.UTF8.GetBytes("Banana");

        // Act & Assert
        Assert.True(a.CompareTo(b) < 0);
    }

    /// <summary>
    /// IComparable 経由で CompareTo を呼び出せる
    /// </summary>
    [Fact]
    public void IComparable_CompareTo_Works()
    {
        // Arrange
        IComparable a = CreateSequence("Apple");
        object b = CreateSequence("Banana");

        // Act & Assert
        Assert.True(a.CompareTo(b) < 0);
    }

    /// <summary>
    /// IEquatable&lt;Utf8StringSequence&gt; 経由で Equals を呼び出せる
    /// </summary>
    [Fact]
    public void IEquatableOfUtf8StringSequence_Equals_Works()
    {
        // Arrange
        IEquatable<Utf8StringSequence> a = CreateSequence("He", "llo");

        // Act & Assert
        Assert.True(a.Equals(Encoding.UTF8.GetBytes("Hello")));
    }

    #endregion
}
