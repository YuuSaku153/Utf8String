// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using YuuSaku.Text;

namespace Utf8String.Tests;

/// <summary>
/// <see cref="Utf8StringSequence"/> の等値判定・ハッシュ・文字列表現・等値演算子に関するテスト。
/// </summary>
public class Utf8StringSequence_ComparisonTests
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

    #region Equals(Utf8StringSequence / Utf8StringMemory / Utf8StringSpan)

    /// <summary>
    /// Equals(Utf8StringSequence) - 内容が同じシーケンスなら true
    /// </summary>
    [Theory]
    [InlineData("Hello", "Hello", true)]
    [InlineData("Hello", "World", false)]
    [InlineData("Hello", "Hello!", false)]
    [InlineData("", "", true)]
    public void Equals_Utf8StringSequence_ReturnsExpected(string left, string right, bool expected)
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes(left);
        Utf8StringSequence b = Encoding.UTF8.GetBytes(right);

        // Act
        bool result = a.Equals(b);

        // Assert
        Assert.Equal(expected, result);
    }

    /// <summary>
    /// Equals(Utf8StringSequence) - セグメント分割が違っても内容が同じなら true
    /// </summary>
    [Theory]
    [InlineData("Hello", new[] { "Hello" }, true)]
    [InlineData("Hello", new[] { "He", "llo" }, true)]
    [InlineData("Hello", new[] { "H", "e", "l", "l", "o" }, true)]
    [InlineData("Hello", new[] { "He", "lx" }, false)]
    public void Equals_Utf8StringSequence_SegmentLayoutDoesNotMatter(string left, string[] parts, bool expected)
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes(left);
        Utf8StringSequence b = CreateSequence(parts);

        // Act & Assert
        Assert.Equal(expected, a.Equals(b));
    }

    /// <summary>
    /// Equals(Utf8StringSequence) - マルチバイト文字がセグメント境界をまたいでも true
    /// </summary>
    [Fact]
    public void Equals_Utf8StringSequence_MultiByteSplitAcrossSegments_ReturnsTrue()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("あA");
        var head = new Utf8StringSequenceSegment(new Utf8StringMemory(bytes, 0, 1));
        Utf8StringSequenceSegment tail = head.Append(new Utf8StringMemory(bytes, 1, bytes.Length - 1));
        Utf8StringSequence b = new Utf8StringSequence(head, 0, tail, bytes.Length - 1);
        Utf8StringSequence a = bytes;

        // Act & Assert
        Assert.True(a.Equals(b));
    }

    /// <summary>
    /// Equals(Utf8StringMemory) - シーケンスとメモリを比較できる
    /// </summary>
    [Fact]
    public void Equals_Utf8StringMemory_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringMemory same = Encoding.UTF8.GetBytes("Hello");
        Utf8StringMemory different = Encoding.UTF8.GetBytes("World");

        // Act & Assert
        Assert.True(a.Equals(same));
        Assert.False(a.Equals(different));
    }

    /// <summary>
    /// Equals(Utf8StringSpan) - シーケンスとスパンを比較できる
    /// </summary>
    [Fact]
    public void Equals_Utf8StringSpan_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringSpan same = Encoding.UTF8.GetBytes("Hello");
        Utf8StringSpan different = Encoding.UTF8.GetBytes("World");

        // Act & Assert
        Assert.True(a.Equals(same));
        Assert.False(a.Equals(different));
    }

    /// <summary>
    /// Equals - 空のシーケンスは空のメモリ・スパンと等しい
    /// </summary>
    [Fact]
    public void Equals_EmptyAcrossAllTypes_AreEqual()
    {
        // Arrange
        Utf8StringSequence empty = default;

        // Act & Assert
        Assert.True(empty.Equals(Utf8StringMemory.Empty));
        Assert.True(empty.Equals(Utf8StringSpan.Empty));
        Assert.True(empty.Equals(Utf8StringSequence.Empty));
    }

    #endregion

    #region Equals(..., StringComparison)

    /// <summary>
    /// Equals(..., StringComparison) - Ordinal はバイト一致、OrdinalIgnoreCase は大文字小文字を無視する
    /// </summary>
    [Fact]
    public void Equals_StringComparison_OrdinalAndOrdinalIgnoreCase()
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes("HELLO");
        Utf8StringSequence b = CreateSequence("he", "llo");
        Utf8StringSequence c = CreateSequence("HE", "LLO");

        // Act & Assert
        Assert.False(a.Equals(b, StringComparison.Ordinal));
        Assert.True(a.Equals(b, StringComparison.OrdinalIgnoreCase));
        Assert.True(a.Equals(c, StringComparison.Ordinal));
    }

    /// <summary>
    /// Equals(..., StringComparison) - InvariantCulture では大文字小文字の違いは無視されない
    /// </summary>
    [Fact]
    public void Equals_StringComparison_InvariantCulture_IsCaseSensitive()
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes("HELLO");
        Utf8StringSequence b = Encoding.UTF8.GetBytes("hello");

        // Act & Assert
        Assert.False(a.Equals(b, StringComparison.InvariantCulture));
        Assert.True(a.Equals(b, StringComparison.InvariantCultureIgnoreCase));
    }

    /// <summary>
    /// Equals(..., StringComparison) - CurrentCulture 系でも比較できる
    /// </summary>
    [Fact]
    public void Equals_StringComparison_CurrentCulture_DoesNotThrow()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("abc", "def");
        Utf8StringSequence b = Encoding.UTF8.GetBytes("abcdef");

        // Act & Assert
        Assert.True(a.Equals(b, StringComparison.CurrentCulture));
        Assert.True(a.Equals(b, StringComparison.CurrentCultureIgnoreCase));
    }

    /// <summary>
    /// Equals(..., StringComparison) - 不正な UTF-8 を含んでも例外を投げず U+FFFD として比較する
    /// </summary>
    [Fact]
    public void Equals_StringComparison_InvalidUtf8_DoesNotThrow()
    {
        // Arrange
        Utf8StringSequence a = new byte[] { (byte)'A', 0xC3, 0x28 };
        Utf8StringSequence b = Encoding.UTF8.GetBytes("A\uFFFD(");

        // Act
        bool culture = a.Equals(b, StringComparison.InvariantCulture);

        // Assert
        Assert.True(culture);
    }

    #endregion

    #region Equals(..., CompareInfo, CompareOptions)

    /// <summary>
    /// Equals(..., CompareInfo, CompareOptions) - オプションに従って判定する
    /// </summary>
    [Fact]
    public void Equals_CompareInfoOptions_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes("HELLO");
        Utf8StringSequence b = CreateSequence("he", "llo");
        CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

        // Act & Assert
        Assert.True(a.Equals(b, info, CompareOptions.IgnoreCase));
        Assert.False(a.Equals(b, info, CompareOptions.None));
    }

    /// <summary>
    /// Equals(..., CompareInfo, CompareOptions) - CompareOptions.Ordinal はバイト比較と同じ結果になる
    /// </summary>
    [Fact]
    public void Equals_CompareInfoOptions_OrdinalMatchesByteComparison()
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes("HELLO");
        Utf8StringSequence b = Encoding.UTF8.GetBytes("hello");
        CompareInfo info = CultureInfo.InvariantCulture.CompareInfo;

        // Act & Assert
        Assert.False(a.Equals(b, info, CompareOptions.Ordinal));
        Assert.True(a.Equals(a, info, CompareOptions.Ordinal));
    }

    /// <summary>
    /// Equals(..., CompareInfo, CompareOptions) - compareInfo が null の場合 ArgumentNullException をスローする
    /// </summary>
    [Fact]
    public void Equals_NullCompareInfo_ThrowsArgumentNullException()
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes("Hello");
        Utf8StringSequence b = Encoding.UTF8.GetBytes("Hello");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => a.Equals(b, null!, CompareOptions.None));
    }

    #endregion

    #region Equals(object)

    /// <summary>
    /// Equals(object) - ボックス化された Utf8StringSequence と比較できる
    /// </summary>
    [Fact]
    public void Equals_Object_BoxedUtf8StringSequence_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        object same = CreateSequence("Hello");
        object different = CreateSequence("World");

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
        Utf8StringSequence a = Encoding.UTF8.GetBytes("Hello");

        // Act & Assert
        Assert.False(a.Equals(other));
    }

    /// <summary>
    /// Equals(object) - Utf8StringMemory のボックス値は内容が同じでも false
    /// </summary>
    [Fact]
    public void Equals_Object_BoxedUtf8StringMemory_ReturnsFalse()
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes("Hello");
        object memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

        // Act & Assert
        Assert.False(a.Equals(memory));
    }

    #endregion

    #region 等値演算子 == / !=

    /// <summary>
    /// == / != 演算子 - Utf8StringSequence 同士を比較できる
    /// </summary>
    [Fact]
    public void Operators_SequenceAndSequence_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringSequence same = CreateSequence("Hello");
        Utf8StringSequence different = CreateSequence("He", "lx");

        // Act & Assert
        Assert.True(a == same);
        Assert.False(a != same);
        Assert.False(a == different);
        Assert.True(a != different);
    }

    /// <summary>
    /// == / != 演算子 - Utf8StringMemory と比較できる
    /// </summary>
    [Fact]
    public void Operators_SequenceAndMemory_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringMemory same = Encoding.UTF8.GetBytes("Hello");
        Utf8StringMemory different = Encoding.UTF8.GetBytes("World");

        // Act & Assert
        Assert.True(a == same);
        Assert.False(a != same);
        Assert.False(a == different);
        Assert.True(a != different);
    }

    /// <summary>
    /// == / != 演算子 - Utf8StringSpan と比較できる
    /// </summary>
    [Fact]
    public void Operators_SequenceAndSpan_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringSpan same = Encoding.UTF8.GetBytes("Hello");
        Utf8StringSpan different = Encoding.UTF8.GetBytes("World");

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
        Utf8StringSequence a = default;
        Utf8StringSequence b = Utf8StringSequence.Empty;

        // Act & Assert
        Assert.True(a == b);
        Assert.False(a != b);
    }

    #endregion

    #region GetHashCode()

    /// <summary>
    /// GetHashCode() - 内容が同じインスタンスは同じハッシュコードを返す
    /// </summary>
    [Fact]
    public void GetHashCode_EqualContent_ReturnsSameHash()
    {
        // Arrange
        Utf8StringSequence a = CreateSequence("He", "llo");
        Utf8StringSequence b = CreateSequence("H", "e", "l", "l", "o");

        // Act & Assert
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    /// <summary>
    /// GetHashCode() - Utf8StringMemory / Utf8StringSpan と同じハッシュアルゴリズムを共有する
    /// </summary>
    [Fact]
    public void GetHashCode_MatchesMemoryAndSpanHash()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("Hello World");
        Utf8StringSequence sequence = CreateSequence("Hello ", "World");
        Utf8StringMemory memory = bytes;
        Utf8StringSpan span = bytes;

        // Act & Assert
        Assert.Equal(memory.GetHashCode(), sequence.GetHashCode());
        Assert.Equal(span.GetHashCode(), sequence.GetHashCode());
    }

    /// <summary>
    /// GetHashCode() - 内容が違えば異なるハッシュコードを返す
    /// </summary>
    [Fact]
    public void GetHashCode_DifferentContent_ReturnsDifferentHash()
    {
        // Arrange
        Utf8StringSequence a = Encoding.UTF8.GetBytes("Hello");
        Utf8StringSequence b = Encoding.UTF8.GetBytes("World");

        // Act & Assert
        Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
    }

    /// <summary>
    /// GetHashCode() - 空のインスタンスで一貫した値を返す
    /// </summary>
    [Fact]
    public void GetHashCode_Empty_ReturnsConsistentHash()
    {
        // Arrange
        Utf8StringSequence a = default;
        Utf8StringSequence b = Utf8StringSequence.Empty;

        // Act & Assert
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    /// <summary>
    /// GetHashCode() - HashSet のキーとして使用できる
    /// </summary>
    [Fact]
    public void GetHashCode_UsedAsHashSetKey_Works()
    {
        // Arrange
        var set = new HashSet<Utf8StringSequence>();

        // Act
        set.Add(CreateSequence("He", "llo"));
        set.Add(CreateSequence("Wo", "rld"));
        set.Add(Encoding.UTF8.GetBytes("Hello"));

        // Assert
        Assert.Equal(2, set.Count);
        Assert.Contains(Encoding.UTF8.GetBytes("Hello"), set);
    }

    #endregion

    #region ToString()

    /// <summary>
    /// ToString() - UTF-8 バイトをデコードした文字列を返す
    /// </summary>
    [Theory]
    [InlineData("Hello")]
    [InlineData("")]
    [InlineData("日本語")]
    [InlineData("\U0001F600")]
    public void ToString_ReturnsDecodedString(string value)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence(value);

        // Act & Assert
        Assert.Equal(value, sequence.ToString());
    }

    /// <summary>
    /// ToString() - マルチセグメントでは全セグメントを連結した文字列を返す
    /// </summary>
    [Fact]
    public void ToString_MultiSegment_ConcatenatesAllSegments()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hello", " ", "World", "!");

        // Act & Assert
        Assert.Equal("Hello World!", sequence.ToString());
    }

    /// <summary>
    /// ToString() - マルチバイト文字がセグメント境界をまたいでも正しくデコードする
    /// </summary>
    [Fact]
    public void ToString_MultiByteSplitAcrossSegments_DecodesCorrectly()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("あA");
        var head = new Utf8StringSequenceSegment(new Utf8StringMemory(bytes, 0, 1));
        Utf8StringSequenceSegment tail = head.Append(new Utf8StringMemory(bytes, 1, bytes.Length - 1));
        Utf8StringSequence sequence = new Utf8StringSequence(head, 0, tail, bytes.Length - 1);

        // Act & Assert
        Assert.Equal("あA", sequence.ToString());
    }

    /// <summary>
    /// ToString(format, provider) - 引数は無視され ToString() と同じ結果になる
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("G")]
    [InlineData("N2")]
    public void ToString_FormatAndProvider_AreIgnored(string? format)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hello");

        // Act
        string result = sequence.ToString(format, CultureInfo.InvariantCulture);

        // Assert
        Assert.Equal("Hello", result);
    }

    /// <summary>
    /// ToString() - 不正な UTF-8 を含むと U+FFFD に変換される
    /// </summary>
    [Fact]
    public void ToString_InvalidUtf8_ReturnsReplacementCharacter()
    {
        // Arrange
        Utf8StringSequence sequence = new byte[] { (byte)'A', 0xC3, 0x28 };

        // Act
        string result = sequence.ToString();

        // Assert
        Assert.Equal("A\uFFFD(", result);
    }

    #endregion
}
