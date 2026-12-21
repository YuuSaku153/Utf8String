// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using YuuSaku.Text;

namespace Utf8String.Tests;

/// <summary>
/// <see cref="Utf8StringMemory"/> の ToList / Pin / インデクサ / 暗黙的変換演算子に関するテスト。
/// </summary>
public class Utf8StringMemory_MemberTests
{
    #region ToList()

    /// <summary>
    /// ToList() - すべてのバイトを List&lt;byte&gt; として返す
    /// </summary>
    [Fact]
    public void ToList_ReturnsAllBytes()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("ABC");

        // Act
        List<byte> result = memory.ToList();

        // Assert
        Assert.Equal(new List<byte> { (byte)'A', (byte)'B', (byte)'C' }, result);
    }

    /// <summary>
    /// ToList() - 空のインスタンスでは空のリストを返す
    /// </summary>
    [Fact]
    public void ToList_Empty_ReturnsEmptyList()
    {
        // Arrange
        Utf8StringMemory memory = Utf8StringMemory.Empty;

        // Act
        List<byte> result = memory.ToList();

        // Assert
        Assert.Empty(result);
    }

    /// <summary>
    /// ToList() - マルチバイト文字でも UTF-8 バイト列そのままを返す
    /// </summary>
    [Fact]
    public void ToList_MultiByteCharacter_ReturnsUtf8Bytes()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("あ");
        Utf8StringMemory memory = bytes;

        // Act
        List<byte> result = memory.ToList();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(bytes, result.ToArray());
    }

    /// <summary>
    /// ToList() - スライスしたインスタンスではスライス後の範囲だけを返す
    /// </summary>
    [Fact]
    public void ToList_SlicedInstance_ReturnsSlicedBytesOnly()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act
        List<byte> result = memory.Slice(1, 3).ToList();

        // Assert
        Assert.Equal(new List<byte> { (byte)'e', (byte)'l', (byte)'l' }, result);
    }

    /// <summary>
    /// ToList() - 返されるリストは基盤データから独立している
    /// </summary>
    [Fact]
    public void ToList_ReturnedList_IsIndependentFromSource()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("AB");
        Utf8StringMemory memory = bytes;

        // Act
        List<byte> result = memory.ToList();
        result[0] = (byte)'Z';

        // Assert
        Assert.Equal((byte)'A', memory.AsSpan()[0]);
        Assert.Equal((byte)'A', bytes[0]);
    }

    #endregion

    #region Pin()

    /// <summary>
    /// Pin() - ハンドル経由で基盤バイト列を読み取れる
    /// </summary>
    [Fact]
    public void Pin_ReturnsHandlePointingToSourceBytes()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("Hello");
        Utf8StringMemory memory = bytes;

        // Act
        using MemoryHandle handle = memory.Pin();

        // Assert
        byte[] copy = new byte[bytes.Length];
        unsafe
        {
            for (int i = 0; i < copy.Length; i++)
            {
                copy[i] = ((byte*)handle.Pointer)[i];
            }
        }
        Assert.Equal(bytes, copy);
    }

    /// <summary>
    /// Pin() - スライスしたインスタンスではスライス先頭を指す
    /// </summary>
    [Fact]
    public void Pin_SlicedInstance_PointsToSliceStart()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");
        Utf8StringMemory slice = memory.Slice(2);

        // Act
        using MemoryHandle handle = slice.Pin();

        // Assert
        unsafe
        {
            Assert.Equal((byte)'l', *(byte*)handle.Pointer);
        }
    }

    /// <summary>
    /// Pin() - 空のインスタンスでも例外をスローしない
    /// </summary>
    [Fact]
    public void Pin_Empty_DoesNotThrow()
    {
        // Arrange
        Utf8StringMemory memory = Utf8StringMemory.Empty;

        // Act
        using MemoryHandle handle = memory.Pin();

        // Assert
        Assert.Equal(0, memory.Length);
        Assert.Empty(memory.ToArray());
        GC.KeepAlive(handle);
    }

    /// <summary>
    /// Pin() - Dispose 後もインスタンスの内容は失われない
    /// </summary>
    [Fact]
    public void Pin_AfterDispose_SourceIsStillReadable()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act
        using (memory.Pin())
        {
        }

        // Assert
        Assert.Equal("Hello", memory.ToString());
    }

    #endregion

    #region this[int index]（非推奨）

    /// <summary>
    /// this[int] - 有効なインデックスのバイトを返す
    /// </summary>
    [Fact]
    public void Item_ValidIndex_ReturnsByte()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("ABC");

        // Act & Assert
#pragma warning disable CS0618 // 型またはメンバーが使用されていない: Use AsSpan() instead
        Assert.Equal((byte)'A', memory[0]);
        Assert.Equal((byte)'B', memory[1]);
        Assert.Equal((byte)'C', memory[2]);
#pragma warning restore CS0618
    }

    /// <summary>
    /// this[int] - 負のインデックスでは IndexOutOfRangeException をスローする
    /// </summary>
    /// <remarks>
    /// インデクサは ReadOnlySpan&lt;byte&gt; のインデクサへ直接委譲するため、
    /// ArgumentOutOfRangeException ではなく IndexOutOfRangeException になる。
    /// </remarks>
    [Fact]
    public void Item_NegativeIndex_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("ABC");

        // Act & Assert
#pragma warning disable CS0618
        Assert.Throws<IndexOutOfRangeException>(() => memory[-1]);
#pragma warning restore CS0618
    }

    /// <summary>
    /// this[int] - インデックスが長さと等しい場合 IndexOutOfRangeException をスローする
    /// </summary>
    [Fact]
    public void Item_IndexEqualToLength_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("ABC");

        // Act & Assert
#pragma warning disable CS0618
        Assert.Throws<IndexOutOfRangeException>(() => memory[3]);
#pragma warning restore CS0618
    }

    /// <summary>
    /// this[int] - 空のインスタンスでは常に IndexOutOfRangeException をスローする
    /// </summary>
    [Fact]
    public void Item_EmptyInstance_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        Utf8StringMemory memory = Utf8StringMemory.Empty;

        // Act & Assert
#pragma warning disable CS0618
        Assert.Throws<IndexOutOfRangeException>(() => memory[0]);
#pragma warning restore CS0618
    }

    #endregion

    #region 暗黙的変換演算子

    /// <summary>
    /// 暗黙的変換 - ReadOnlyMemory&lt;byte&gt; から Utf8StringMemory へ変換できる
    /// </summary>
    [Fact]
    public void Implicit_FromReadOnlyMemory_PreservesContent()
    {
        // Arrange
        ReadOnlyMemory<byte> source = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringMemory memory = source;

        // Assert
        Assert.Equal(5, memory.Length);
        Assert.Equal("Hello", memory.ToString());
    }

    /// <summary>
    /// 暗黙的変換 - Memory&lt;byte&gt; から Utf8StringMemory へ変換できる
    /// </summary>
    [Fact]
    public void Implicit_FromMemory_PreservesContent()
    {
        // Arrange
        Memory<byte> source = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringMemory memory = source;

        // Assert
        Assert.Equal(5, memory.Length);
        Assert.True(memory.AsMemory().Span.SequenceEqual(source.Span));
    }

    /// <summary>
    /// 暗黙的変換 - byte[] から Utf8StringMemory へ変換できる
    /// </summary>
    [Fact]
    public void Implicit_FromByteArray_PreservesContent()
    {
        // Arrange
        byte[] source = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringMemory memory = source;

        // Assert
        Assert.Equal(source, memory.ToArray());
    }

    /// <summary>
    /// 暗黙的変換 - null の byte[] から空の Utf8StringMemory へ変換できる
    /// </summary>
    [Fact]
    public void Implicit_FromNullByteArray_ReturnsEmpty()
    {
        // Arrange
        byte[]? source = null;

        // Act
        Utf8StringMemory memory = source!;

        // Assert
        Assert.True(memory.IsEmpty);
        Assert.Equal(0, memory.Length);
    }

    /// <summary>
    /// 暗黙的変換 - Utf8StringMemory から ReadOnlyMemory&lt;byte&gt; へ変換できる
    /// </summary>
    [Fact]
    public void Implicit_ToReadOnlyMemory_PreservesContent()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act
        ReadOnlyMemory<byte> result = memory;

        // Assert
        Assert.Equal(5, result.Length);
        Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
    }

    /// <summary>
    /// 暗黙的変換 - 往復変換しても内容と先頭位置が保たれる
    /// </summary>
    [Fact]
    public void Implicit_RoundTrip_PreservesSlice()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("Hello");
        Utf8StringMemory original = new Utf8StringMemory(bytes, 1, 3);

        // Act
        ReadOnlyMemory<byte> asMemory = original;
        Utf8StringMemory roundTripped = asMemory;

        // Assert
        Assert.Equal(3, roundTripped.Length);
        Assert.Equal("ell", roundTripped.ToString());
        Assert.True(roundTripped.Equals(original));
    }

    /// <summary>
    /// 暗黙的変換 - 変換後のメモリが基盤配列と同じ参照を共有する
    /// </summary>
    [Fact]
    public void Implicit_ToReadOnlyMemory_SharesUnderlyingArray()
    {
        // Arrange
        byte[] bytes = Encoding.UTF8.GetBytes("Hello");
        Utf8StringMemory memory = bytes;

        // Act
        ReadOnlyMemory<byte> result = memory;
        bytes[0] = (byte)'J';

        // Assert
        Assert.Equal("Jello", Encoding.UTF8.GetString(result.Span));
    }

    #endregion

    #region Slice(Range) 追加パターン

    /// <summary>
    /// Slice(Range) - 範囲指定で先頭と末尾を同時に除外できる
    /// </summary>
    [Fact]
    public void Slice_Range_ExcludesHeadAndTail()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringMemory slice = memory.Slice(1..^1);

        // Assert
        Assert.Equal("ell", slice.ToString());
    }

    /// <summary>
    /// Slice(Range) - インデクサ this[Range] と Slice(Range) は同じ結果になる
    /// </summary>
    [Fact]
    public void Indexer_Range_MatchesSliceRange()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act & Assert
        Assert.Equal(memory.Slice(2, 2), memory[2..4]);
    }

    /// <summary>
    /// Slice(Range) - 範囲が境界外の場合 ArgumentOutOfRangeException をスローする
    /// </summary>
    [Fact]
    public void Slice_Range_OutOfBounds_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => memory.Slice(3..10));
    }

    /// <summary>
    /// Slice(Range) - 終了位置が開始位置より前の場合 ArgumentOutOfRangeException をスローする
    /// </summary>
    /// <remarks>
    /// Range.GetOffsetAndLength は ArgumentException ではなく ArgumentOutOfRangeException を投げるため、
    /// Slice(Range) の XML ドキュメントに記載された ArgumentException は実挙動と一致しない。
    /// </remarks>
    [Fact]
    public void Slice_Range_EndBeforeStart_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => memory.Slice(3..1));
    }

    /// <summary>
    /// Slice(Range) - 空範囲を指定すると空のインスタンスを返す
    /// </summary>
    [Fact]
    public void Slice_Range_EmptyRange_ReturnsEmpty()
    {
        // Arrange
        Utf8StringMemory memory = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringMemory slice = memory.Slice(2..2);

        // Assert
        Assert.True(slice.IsEmpty);
    }

    #endregion
}
