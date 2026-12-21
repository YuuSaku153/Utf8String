// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using YuuSaku.Text;

namespace Utf8String.Tests;

/// <summary>
/// <see cref="Utf8StringSequence"/> の Slice 系オーバーロード、位置演算、
/// <see cref="Utf8StringSequence.AsSequence"/> および暗黙的変換演算子に関するテスト。
/// </summary>
public class Utf8StringSequence_SliceAndPositionTests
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

    /// <summary>
    /// シーケンスの内容を丸ごと byte[] に取り出す。
    /// </summary>
    private static byte[] ToBytes(Utf8StringSequence sequence) => sequence.ToArray();

    #region Slice(long start)

    /// <summary>
    /// Slice(long) - 指定オフセットから末尾までの部分シーケンスを返す
    /// </summary>
    [Theory]
    [InlineData("Hello World", 0, "Hello World")]
    [InlineData("Hello World", 6, "World")]
    [InlineData("Hello World", 11, "")]
    public void Slice_LongStart_ReturnsSuffix(string value, long start, string expected)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence(value);

        // Act
        Utf8StringSequence result = sequence.Slice(start);

        // Assert
        Assert.Equal(expected, Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(long) - マルチセグメントでも正しくスライスできる
    /// </summary>
    [Theory]
    [InlineData(0, "Hello World!")]
    [InlineData(6, "World!")]
    [InlineData(3, "lo World!")]
    public void Slice_LongStart_MultiSegment_ReturnsSuffix(long start, string expected)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");

        // Act
        Utf8StringSequence result = sequence.Slice(start);

        // Assert
        Assert.Equal(expected, Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(long) - 範囲外の開始オフセットは ArgumentOutOfRangeException をスローする
    /// </summary>
    [Fact]
    public void Slice_LongStart_OutOfRange_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hello");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => sequence.Slice(10L));
    }

    #endregion

    #region Slice(long start, long length)

    /// <summary>
    /// Slice(long, long) - 指定オフセットと長さの部分シーケンスを返す
    /// </summary>
    [Theory]
    [InlineData("Hello World", 0, 5, "Hello")]
    [InlineData("Hello World", 6, 5, "World")]
    [InlineData("Hello World", 2, 0, "")]
    [InlineData("Hello World", 0, 11, "Hello World")]
    public void Slice_LongStartAndLength_ReturnsSubstring(string value, long start, long length, string expected)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence(value);

        // Act
        Utf8StringSequence result = sequence.Slice(start, length);

        // Assert
        Assert.Equal(expected, Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(long, long) - セグメントをまたぐ範囲をスライスできる
    /// </summary>
    [Fact]
    public void Slice_LongStartAndLength_MultiSegment_SpansSegments()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");

        // Act
        Utf8StringSequence result = sequence.Slice(2L, 6L);

        // Assert
        Assert.Equal("llo Wo", Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(long, long) - 範囲外の長さは ArgumentOutOfRangeException をスローする
    /// </summary>
    [Fact]
    public void Slice_LongStartAndLength_OutOfRange_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hello");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => sequence.Slice(3L, 10L));
    }

    #endregion

    #region Slice(int start, int length)

    /// <summary>
    /// Slice(int, int) - int 指定でも同じ結果になる
    /// </summary>
    [Theory]
    [InlineData("Hello World", 0, 5, "Hello")]
    [InlineData("Hello World", 6, 5, "World")]
    [InlineData("Hello World", 5, 1, " ")]
    public void Slice_IntStartAndLength_ReturnsSubstring(string value, int start, int length, string expected)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence(value);

        // Act
        Utf8StringSequence result = sequence.Slice(start, length);

        // Assert
        Assert.Equal(expected, Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(int, int) - 範囲外は ArgumentOutOfRangeException をスローする
    /// </summary>
    [Fact]
    public void Slice_IntStartAndLength_OutOfRange_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hello");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => sequence.Slice(2, 10));
    }

    #endregion

    #region Slice(SequencePosition start)

    /// <summary>
    /// Slice(SequencePosition) - 指定位置から末尾までの部分シーケンスを返す
    /// </summary>
    [Fact]
    public void Slice_PositionStart_ReturnsSuffix()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition start = sequence.GetPosition(6);

        // Act
        Utf8StringSequence result = sequence.Slice(start);

        // Assert
        Assert.Equal("World!", Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(SequencePosition) - Start 位置を渡すと全体が返る
    /// </summary>
    [Fact]
    public void Slice_PositionStart_AtStart_ReturnsWholeSequence()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo");

        // Act
        Utf8StringSequence result = sequence.Slice(sequence.Start);

        // Assert
        Assert.Equal("Hello", Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(SequencePosition) - End 位置を渡すと空になる
    /// </summary>
    [Fact]
    public void Slice_PositionStart_AtEnd_ReturnsEmpty()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo");

        // Act
        Utf8StringSequence result = sequence.Slice(sequence.End);

        // Assert
        Assert.Equal(0L, result.Length);
    }

    #endregion

    #region Slice(SequencePosition start, int/long length)

    /// <summary>
    /// Slice(SequencePosition, int) - 位置と長さ (int) で部分シーケンスを返す
    /// </summary>
    [Theory]
    [InlineData(0, 5, "Hello")]
    [InlineData(6, 5, "World")]
    [InlineData(3, 6, "lo Wor")]
    public void Slice_PositionStartAndIntLength_ReturnsSubstring(int startOffset, int length, string expected)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition start = sequence.GetPosition(startOffset);

        // Act
        Utf8StringSequence result = sequence.Slice(start, length);

        // Assert
        Assert.Equal(expected, Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(SequencePosition, long) - 位置と長さ (long) で部分シーケンスを返す
    /// </summary>
    [Fact]
    public void Slice_PositionStartAndLongLength_ReturnsSubstring()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition start = sequence.GetPosition(6);

        // Act
        Utf8StringSequence result = sequence.Slice(start, 5L);

        // Assert
        Assert.Equal("World", Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(SequencePosition, int) - 範囲外の長さは ArgumentOutOfRangeException をスローする
    /// </summary>
    [Fact]
    public void Slice_PositionStartAndIntLength_OutOfRange_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo");
        SequencePosition start = sequence.GetPosition(3);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => sequence.Slice(start, 10));
    }

    #endregion

    #region Slice(long/int start, SequencePosition end)

    /// <summary>
    /// Slice(long, SequencePosition) - オフセットと終了位置で部分シーケンスを返す
    /// </summary>
    [Fact]
    public void Slice_LongStartAndPositionEnd_ReturnsSubstring()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition end = sequence.GetPosition(8);

        // Act
        Utf8StringSequence result = sequence.Slice(3L, end);

        // Assert: 終了位置は排他的なのでインデックス 3..7 が残る
        Assert.Equal("lo Wo", Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(int, SequencePosition) - int オフセットと終了位置で部分シーケンスを返す
    /// </summary>
    [Fact]
    public void Slice_IntStartAndPositionEnd_ReturnsSubstring()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition end = sequence.End;

        // Act
        Utf8StringSequence result = sequence.Slice(6, end);

        // Assert
        Assert.Equal("World!", Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(long, SequencePosition) - 終了位置が開始オフセットより前なら ArgumentOutOfRangeException
    /// </summary>
    [Fact]
    public void Slice_LongStartAndPositionEnd_EndBeforeStart_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition end = sequence.GetPosition(2);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => sequence.Slice(5L, end));
    }

    #endregion

    #region Slice(SequencePosition start, SequencePosition end)

    /// <summary>
    /// Slice(SequencePosition, SequencePosition) - 開始位置と終了位置で部分シーケンスを返す
    /// </summary>
    [Theory]
    [InlineData(0, 5, "Hello")]
    [InlineData(3, 9, "lo Wor")]
    [InlineData(6, 6, "")]
    public void Slice_PositionStartAndPositionEnd_ReturnsSubstring(int startOffset, int endOffset, string expected)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition start = sequence.GetPosition(startOffset);
        SequencePosition end = sequence.GetPosition(endOffset);

        // Act
        Utf8StringSequence result = sequence.Slice(start, end);

        // Assert
        Assert.Equal(expected, Encoding.UTF8.GetString(ToBytes(result)));
    }

    /// <summary>
    /// Slice(SequencePosition, SequencePosition) - Start と End を渡すと全体が返る
    /// </summary>
    [Fact]
    public void Slice_PositionStartAndPositionEnd_FullRange_ReturnsWholeSequence()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");

        // Act
        Utf8StringSequence result = sequence.Slice(sequence.Start, sequence.End);

        // Assert
        Assert.Equal("Hello World!", Encoding.UTF8.GetString(ToBytes(result)));
    }

    #endregion

    #region GetOffset(SequencePosition)

    /// <summary>
    /// GetOffset - Start 位置のオフセットは 0、End 位置のオフセットは Length
    /// </summary>
    [Fact]
    public void GetOffset_StartAndEnd_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");

        // Act & Assert
        Assert.Equal(0L, sequence.GetOffset(sequence.Start));
        Assert.Equal(sequence.Length, sequence.GetOffset(sequence.End));
    }

    /// <summary>
    /// GetOffset - セグメント境界の位置から正しいオフセットを返す
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(8)]
    [InlineData(12)]
    public void GetOffset_SegmentBoundaries_ReturnsExpected(int offset)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition position = sequence.GetPosition(offset);

        // Act & Assert
        Assert.Equal(offset, sequence.GetOffset(position));
    }

    /// <summary>
    /// GetOffset - シングルセグメントでも正しく動作する
    /// </summary>
    [Fact]
    public void GetOffset_SingleSegment_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hello");

        // Act & Assert
        Assert.Equal(2L, sequence.GetOffset(sequence.GetPosition(2)));
    }

    #endregion

    #region GetPosition(long) / GetPosition(long, SequencePosition)

    /// <summary>
    /// GetPosition(long) - 先頭からのオフセットで位置を取得する
    /// </summary>
    [Fact]
    public void GetPosition_Offset_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");

        // Act & Assert
        Assert.Equal(sequence.Start, sequence.GetPosition(0));
        Assert.Equal(sequence.End, sequence.GetPosition(sequence.Length));
    }

    /// <summary>
    /// GetPosition(long) と GetOffset の往復が一致する
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(7)]
    [InlineData(12)]
    public void GetPosition_ThenGetOffset_RoundTrips(int offset)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");

        // Act
        long result = sequence.GetOffset(sequence.GetPosition(offset));

        // Assert
        Assert.Equal(offset, result);
    }

    /// <summary>
    /// GetPosition(long, SequencePosition) - 原点からのオフセットで位置を取得する
    /// </summary>
    [Fact]
    public void GetPosition_OffsetAndOrigin_ReturnsExpected()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition origin = sequence.GetPosition(3);

        // Act
        SequencePosition position = sequence.GetPosition(4, origin);

        // Assert
        Assert.Equal(7L, sequence.GetOffset(position));
    }

    /// <summary>
    /// GetPosition(long, SequencePosition) - 負のオフセットは ArgumentOutOfRangeException
    /// </summary>
    /// <remarks>
    /// 基盤となる <see cref="ReadOnlySequence{T}.GetPosition(long, SequencePosition)"/> は
    /// 負のオフセットを一切受け付けないため、セグメント構成や単一セグメント与否にかかわらず例外となる。
    /// </remarks>
    [Theory]
    [InlineData(8, -1)]
    [InlineData(8, -5)]
    [InlineData(2, -1)]
    public void GetPosition_NegativeOffset_ThrowsArgumentOutOfRange(int originOffset, int offset)
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo W", "orld!");
        SequencePosition origin = sequence.GetPosition(originOffset);

        // Act
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => sequence.GetPosition(offset, origin));

        // Assert
        Assert.Equal("offset", ex.ParamName);
    }

    #endregion

    #region AsSequence()

    /// <summary>
    /// AsSequence - 基盤となる ReadOnlySequence&lt;byte&gt; を返す
    /// </summary>
    [Fact]
    public void AsSequence_ReturnsUnderlyingReadOnlySequence()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo");

        // Act
        ReadOnlySequence<byte> result = sequence.AsSequence();

        // Assert
        Assert.Equal(5L, result.Length);
        Span<byte> buffer = stackalloc byte[5];
        result.CopyTo(buffer);
        Assert.Equal("Hello", Encoding.UTF8.GetString(buffer));
    }

    /// <summary>
    /// AsSequence - 空のシーケンスは空の ReadOnlySequence&lt;byte&gt; を返す
    /// </summary>
    [Fact]
    public void AsSequence_Empty_ReturnsEmptyReadOnlySequence()
    {
        // Arrange
        Utf8StringSequence sequence = default;

        // Act
        ReadOnlySequence<byte> result = sequence.AsSequence();

        // Assert
        Assert.Equal(0L, result.Length);
        Assert.True(result.IsEmpty);
    }

    #endregion

    #region TryGet(ref SequencePosition, out Utf8StringMemory, advance)

    /// <summary>
    /// TryGet - advance に false を渡すと位置が進まない
    /// </summary>
    [Fact]
    public void TryGet_AdvanceFalse_DoesNotAdvancePosition()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hello");
        SequencePosition position = sequence.Start;

        // Act
        bool first = sequence.TryGet(ref position, out Utf8StringMemory firstMemory, advance: false);
        bool second = sequence.TryGet(ref position, out Utf8StringMemory secondMemory, advance: false);

        // Assert
        Assert.True(first);
        Assert.True(second);
        Assert.Equal(firstMemory.Length, secondMemory.Length);
        Assert.Equal(sequence.Start, position);
    }

    /// <summary>
    /// TryGet - advance に true を渡すと位置が次のブロックへ進む
    /// </summary>
    [Fact]
    public void TryGet_AdvanceTrue_AdvancesPosition()
    {
        // Arrange
        Utf8StringSequence sequence = CreateSequence("Hel", "lo");
        SequencePosition position = sequence.Start;

        // Act
        bool first = sequence.TryGet(ref position, out Utf8StringMemory firstMemory, advance: true);
        long offsetAfterFirst = sequence.GetOffset(position);
        bool second = sequence.TryGet(ref position, out Utf8StringMemory secondMemory, advance: true);

        // Assert
        Assert.True(first);
        Assert.Equal(3, firstMemory.Length);
        Assert.Equal(3L, offsetAfterFirst);
        Assert.True(second);
        Assert.Equal(2, secondMemory.Length);
        Assert.Equal("lo", Encoding.UTF8.GetString(secondMemory.ToArray()));
    }

    #endregion

    #region 暗黙的変換演算子

    /// <summary>
    /// 暗黙的変換 - ReadOnlySequence&lt;byte&gt; から Utf8StringSequence を生成できる
    /// </summary>
    [Fact]
    public void ImplicitOperator_ReadOnlySequenceToUtf8StringSequence_Works()
    {
        // Arrange
        var source = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));

        // Act
        Utf8StringSequence result = source;

        // Assert
        Assert.Equal(5L, result.Length);
        Assert.Equal("Hello", result.ToString());
    }

    /// <summary>
    /// 暗黙的変換 - ReadOnlyMemory&lt;byte&gt; から Utf8StringSequence を生成できる
    /// </summary>
    [Fact]
    public void ImplicitOperator_ReadOnlyMemoryToUtf8StringSequence_Works()
    {
        // Arrange
        ReadOnlyMemory<byte> source = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringSequence result = source;

        // Assert
        Assert.Equal("Hello", result.ToString());
    }

    /// <summary>
    /// 暗黙的変換 - Memory&lt;byte&gt; から Utf8StringSequence を生成できる
    /// </summary>
    [Fact]
    public void ImplicitOperator_MemoryToUtf8StringSequence_Works()
    {
        // Arrange
        Memory<byte> source = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringSequence result = source;

        // Assert
        Assert.Equal("Hello", result.ToString());
    }

    /// <summary>
    /// 暗黙的変換 - byte[] から Utf8StringSequence を生成できる
    /// </summary>
    [Fact]
    public void ImplicitOperator_ByteArrayToUtf8StringSequence_Works()
    {
        // Arrange
        byte[] source = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringSequence result = source;

        // Assert
        Assert.Equal("Hello", result.ToString());
    }

    /// <summary>
    /// 暗黙的変換 - Utf8StringMemory から Utf8StringSequence を生成できる
    /// </summary>
    [Fact]
    public void ImplicitOperator_Utf8StringMemoryToUtf8StringSequence_Works()
    {
        // Arrange
        Utf8StringMemory source = Encoding.UTF8.GetBytes("Hello");

        // Act
        Utf8StringSequence result = source;

        // Assert
        Assert.Equal("Hello", result.ToString());
        Assert.True(result.IsSingleSegment);
    }

    /// <summary>
    /// 暗黙的変換 - Utf8StringSequence から ReadOnlySequence&lt;byte&gt; へ変換できる
    /// </summary>
    [Fact]
    public void ImplicitOperator_Utf8StringSequenceToReadOnlySequence_Works()
    {
        // Arrange
        Utf8StringSequence source = CreateSequence("Hel", "lo");

        // Act
        ReadOnlySequence<byte> result = source;

        // Assert
        Assert.Equal(5L, result.Length);
        Span<byte> buffer = stackalloc byte[5];
        result.CopyTo(buffer);
        Assert.Equal("Hello", Encoding.UTF8.GetString(buffer));
    }

    /// <summary>
    /// 暗黙的変換 - Utf8StringSequence と ReadOnlySequence&lt;byte&gt; の往復で内容が保たれる
    /// </summary>
    [Fact]
    public void ImplicitOperator_RoundTrip_PreservesContent()
    {
        // Arrange
        Utf8StringSequence original = CreateSequence("日本語", "A");

        // Act
        ReadOnlySequence<byte> asReadOnly = original;
        Utf8StringSequence roundTripped = asReadOnly;

        // Assert
        Assert.Equal(original.Length, roundTripped.Length);
        Assert.True(original.Equals(roundTripped));
    }

    #endregion
}
