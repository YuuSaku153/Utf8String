// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequence 構造体の単体テスト
    /// </summary>
    public class Utf8StringSequenceTests
    {
        #region Utf8StringSequence(ReadOnlySequence<byte> sequence)

        /// <summary>
        /// コンストラクタ - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySequence_EmptySequence_InitializesEmpty()
        {
            // Arrange
            var sequence = new ReadOnlySequence<byte>(Array.Empty<byte>());

            // Act
            var result = new Utf8StringSequence(sequence);

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// コンストラクタ - 有効な UTF-8 シーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySequence_ValidUtf8Sequence_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new ReadOnlySequence<byte>(bytes);

            // Act
            var result = new Utf8StringSequence(sequence);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(bytes));
        }

        #endregion

        #region Utf8StringSequence(Utf8StringMemory memory)

        /// <summary>
        /// コンストラクタ - Utf8StringMemory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Utf8StringMemory_ValidMemory_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("World");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = new Utf8StringSequence(memory);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(bytes));
        }

        /// <summary>
        /// コンストラクタ - 空の Utf8StringMemory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Utf8StringMemory_EmptyMemory_InitializesEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = new Utf8StringSequence(memory);

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        #endregion

        #region Utf8StringSequence(ReadOnlyMemory<byte> memory)

        /// <summary>
        /// コンストラクタ - 空の ReadOnlyMemory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlyMemory_EmptyMemory_InitializesEmpty()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(Array.Empty<byte>());

            // Act
            var result = new Utf8StringSequence(memory);

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// コンストラクタ - 有効な ReadOnlyMemory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlyMemory_ValidMemory_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Test");
            var memory = new ReadOnlyMemory<byte>(bytes);

            // Act
            var result = new Utf8StringSequence(memory);

            // Assert
            Assert.Equal(4, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(bytes));
        }

        #endregion

        #region Utf8StringSequence(Memory<byte> memory)

        /// <summary>
        /// コンストラクタ - 空の Memory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Memory_EmptyMemory_InitializesEmpty()
        {
            // Arrange
            var memory = new Memory<byte>(Array.Empty<byte>());

            // Act
            var result = new Utf8StringSequence(memory);

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// コンストラクタ - 有効な Memory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Memory_ValidMemory_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Memory<byte>(bytes);

            // Act
            var result = new Utf8StringSequence(memory);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(bytes));
        }

        #endregion

        #region Utf8StringSequence(byte[] array, int start, int length)

        /// <summary>
        /// コンストラクタ - 部分範囲を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_StartAndLength_ValidRange_InitializesCorrectly()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello World");

            // Act
            var result = new Utf8StringSequence(array, 6, 5);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("World")));
        }

        /// <summary>
        /// コンストラクタ - 先頭から指定した範囲を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_StartZero_InitializesFromStart()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello");

            // Act
            var result = new Utf8StringSequence(array, 0, 5);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("Hello")));
        }

        /// <summary>
        /// コンストラクタ - 無効な start を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_StartAndLength_InvalidStart_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSequence(array, 10, 5));
        }

        /// <summary>
        /// コンストラクタ - 無効な length を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_StartAndLength_InvalidLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSequence(array, 3, 10));
        }

        #endregion

        #region Utf8StringSequence(Utf8StringSequenceSegment startSegment, int startIndex, Utf8StringSequenceSegment endSegment, int endIndex)

        /// <summary>
        /// コンストラクタ - セグメントから初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Segments_ValidSegments_InitializesCorrectly()
        {
            // Arrange
            var bytes1 = Encoding.UTF8.GetBytes("Hello");
            var bytes2 = Encoding.UTF8.GetBytes(" World");
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(bytes1));
            var segment2 = segment1.Append(new Utf8StringMemory(bytes2));

            // Act
            var result = new Utf8StringSequence(segment1, 0, segment2, bytes2.Length);

            // Assert
            Assert.Equal(11L, result.Length);
            Assert.True(result.ToArray().SequenceEqual(Encoding.UTF8.GetBytes("Hello World")));
        }

        /// <summary>
        /// コンストラクタ - 単一セグメントから初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Segments_SingleSegment_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var segment = new Utf8StringSequenceSegment(new Utf8StringMemory(bytes));

            // Act
            var result = new Utf8StringSequence(segment, 0, segment, bytes.Length);

            // Assert
            Assert.Equal(5L, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(bytes));
        }

        #endregion

        #region Length property

        /// <summary>
        /// Length プロパティ - 空のシーケンスで 0 を返す
        /// </summary>
        [Fact]
        public void Length_Property_EmptySequence_ReturnsZero()
        {
            // Arrange
            var sequence = new Utf8StringSequence();

            // Act
            var result = sequence.Length;

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Length プロパティ - 有効なシーケンスで正しい長さを返す
        /// </summary>
        [Fact]
        public void Length_Property_ValidSequence_ReturnsCorrectLength()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.Length;

            // Assert
            Assert.Equal(5, result);
        }

        #endregion

        #region IsEmpty property

        /// <summary>
        /// IsEmpty プロパティ - 空のシーケンスで true を返す
        /// </summary>
        [Fact]
        public void IsEmpty_Property_EmptySequence_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence();

            // Act
            var result = sequence.IsEmpty;

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsEmpty プロパティ - 有効なシーケンスで false を返す
        /// </summary>
        [Fact]
        public void IsEmpty_Property_ValidSequence_ReturnsFalse()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.IsEmpty;

            // Assert
            Assert.False(result);
        }

        #endregion

        #region IsSingleSegment property

        /// <summary>
        /// IsSingleSegment - 単一セグメントで true を返す
        /// </summary>
        [Fact]
        public void IsSingleSegment_Property_SingleSegment_ReturnsTrue()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.IsSingleSegment;

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsSingleSegment - マルチセグメントで false を返す
        /// </summary>
        [Fact]
        public void IsSingleSegment_Property_MultiSegment_ReturnsFalse()
        {
            // Arrange
            var bytes1 = Encoding.UTF8.GetBytes("Hello");
            var bytes2 = Encoding.UTF8.GetBytes(" World");
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(bytes1));
            var segment2 = new Utf8StringSequenceSegment(new Utf8StringMemory(bytes2));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, bytes2.Length);

            // Act
            var result = sequence.IsSingleSegment;

            // Assert
            Assert.False(result);
        }

        #endregion

        #region FirstSpan property

        /// <summary>
        /// FirstSpan プロパティ - 最初のスパンを返す
        /// </summary>
        [Fact]
        public void FirstSpan_Property_ValidSequence_ReturnsFirstSpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.FirstSpan;

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(bytes));
        }

        /// <summary>
        /// FirstSpan プロパティ - 空のシーケンスで空のスパンを返す
        /// </summary>
        [Fact]
        public void FirstSpan_Property_EmptySequence_ReturnsEmptySpan()
        {
            // Arrange
            var sequence = new Utf8StringSequence();

            // Act
            var result = sequence.FirstSpan;

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region First property

        /// <summary>
        /// First プロパティ - 最初のメモリを返す
        /// </summary>
        [Fact]
        public void First_Property_ValidSequence_ReturnsFirstMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("World");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.First;

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        #endregion

        #region Start property

        /// <summary>
        /// Start プロパティ - 開始位置を返す
        /// </summary>
        [Fact]
        public void Start_Property_ValidSequence_ReturnsStartPosition()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.Start;

            // Assert
            // 開始位置はデフォルトで 0 番目の位置
            Assert.Equal(sequence.AsSequence().Start, result);
        }

        #endregion

        #region End property

        /// <summary>
        /// End プロパティ - 終了位置を返す
        /// </summary>
        [Fact]
        public void End_Property_ValidSequence_ReturnsEndPosition()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.End;

            // Assert
            Assert.Equal(sequence.AsSequence().End, result);
        }

        #endregion

        #region CopyTo(Span<byte> destination)

        /// <summary>
        /// CopyTo - 正常にスパンにコピーする
        /// </summary>
        [Fact]
        public void CopyTo_SpanDestination_ValidDestination_CopiesSuccessfully()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var destination = new byte[10];

            // Act
            source.CopyTo(destination);

            // Assert
            Assert.Equal((byte)'H', destination[0]);
            Assert.Equal((byte)'e', destination[1]);
            Assert.Equal((byte)'l', destination[2]);
            Assert.Equal((byte)'l', destination[3]);
            Assert.Equal((byte)'o', destination[4]);
        }

        /// <summary>
        /// CopyTo - 空のシーケンスをコピーする
        /// </summary>
        [Fact]
        public void CopyTo_SpanDestination_EmptySource_CopiesNothing()
        {
            // Arrange
            var source = new Utf8StringSequence();
            var destination = new byte[10];

            // Act
            source.CopyTo(destination);

            // Assert
            Assert.All(destination, b => Assert.Equal(0, b));
        }

        #endregion

        #region ToArray()

        /// <summary>
        /// ToArray - 空のシーケンスで空配列を返す
        /// </summary>
        [Fact]
        public void ToArray_EmptySequence_ReturnsEmptyArray()
        {
            // Arrange
            var sequence = new Utf8StringSequence();

            // Act
            var result = sequence.ToArray();

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// ToArray - 有効なシーケンスで正しい配列を返す
        /// </summary>
        [Fact]
        public void ToArray_ValidSequence_ReturnsCorrectArray()
        {
            // Arrange
            var original = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(original);

            // Act
            var result = sequence.ToArray();

            // Assert
            Assert.Equal(original.Length, result.Length);
            Assert.True(result.SequenceEqual(original));
        }

        /// <summary>
        /// ToArray - マルチセグメントシーケンスで正しい配列を返す
        /// </summary>
        [Fact]
        public void ToArray_MultiSegmentSequence_ReturnsCorrectArray()
        {
            // Arrange
            var bytes1 = Encoding.UTF8.GetBytes("Hello");
            var bytes2 = Encoding.UTF8.GetBytes(" World");
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(bytes1));
            var segment2 = segment1.Append(new Utf8StringMemory(bytes2));
            var sequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var expected = Encoding.UTF8.GetBytes("Hello World");

            // Act
            var result = sequence.ToArray();

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.SequenceEqual(expected));
        }

        #endregion

        #region ToMemory()

        /// <summary>
        /// ToMemory - Utf8StringMemory を返す
        /// </summary>
        [Fact]
        public void ToMemory_ValidSequence_ReturnsUtf8StringMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var result = sequence.ToMemory();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        /// <summary>
        /// ToMemory - 空のシーケンスで空のメモリを返す
        /// </summary>
        [Fact]
        public void ToMemory_EmptySequence_ReturnsEmptyMemory()
        {
            // Arrange
            var sequence = new Utf8StringSequence();

            // Act
            var result = sequence.ToMemory();

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Empty property

        /// <summary>
        /// Empty - 空のインスタンスを返す
        /// </summary>
        [Fact]
        public void Empty_Property_ReturnsEmptyInstance()
        {
            // Act
            var result = Utf8StringSequence.Empty;

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        #endregion

        #region Enumerator.MoveNext()

        /// <summary>
        /// MoveNext - 空のシーケンスで false を返す
        /// </summary>
        [Fact]
        public void MoveNext_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var enumerator = sequence.GetEnumerator();

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
            Assert.Equal(0, enumerator.Current);
        }

        /// <summary>
        /// MoveNext - 単一バイトのシーケンスで true を返し、次に false を返す
        /// </summary>
        [Fact]
        public void MoveNext_SingleByteSequence_FirstCallReturnsTrueSecondCallReturnsFalse()
        {
            // Arrange
            var bytes = new byte[] { 0x41 }; // 'A'
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.GetEnumerator();

            // Act
            var firstResult = enumerator.MoveNext();
            var firstCurrent = enumerator.Current;
            var secondResult = enumerator.MoveNext();

            // Assert
            Assert.True(firstResult);
            Assert.Equal(0x41, firstCurrent);
            Assert.False(secondResult);
        }

        /// <summary>
        /// MoveNext - 複数の ASCII バイトシーケンスを正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_MultipleAsciiBytes_SequenceEnumeratesCorrectly()
        {
            // Arrange
            var bytes = new byte[] { 0x41, 0x42, 0x43 }; // "ABC"
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.GetEnumerator();
            var results = new List<byte>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(3, results.Count);
            Assert.Equal(0x41, results[0]);
            Assert.Equal(0x42, results[1]);
            Assert.Equal(0x43, results[2]);
        }

        /// <summary>
        /// MoveNext - 2 バイト UTF-8 シーケンスを正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_TwoByteUtf8Sequence_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("café"); // é は 2 バイト
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.GetEnumerator();
            var results = new List<byte>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(bytes.Length, results.Count);
            Assert.True(bytes.SequenceEqual(results));
        }

        /// <summary>
        /// MoveNext - 境界値：最大バイト数（127）のシーケンスを列挙する
        /// </summary>
        [Fact]
        public void MoveNext_MaxByteSequence_EnumeratesAllBytes()
        {
            // Arrange
            var bytes = Enumerable.Range(0, 127).Select(i => (byte)i).ToArray();
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.GetEnumerator();
            var results = new List<byte>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(127, results.Count);
        }

        #endregion

        #region Enumerator.Reset()

        /// <summary>
        /// Reset - 列挙子を先頭にリセットする
        /// </summary>
        [Fact]
        public void Reset_AfterMoveNext_ResetsToBeginning()
        {
            // Arrange
            var bytes = new byte[] { 0x41, 0x42, 0x43 };
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.GetEnumerator();

            // Act - 最初のバイトに進む
            enumerator.MoveNext();
            var firstByte = enumerator.Current;

            // リセットして再度列挙
            enumerator.Reset();
            var results = new List<byte>();
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(0x41, firstByte);
            Assert.Equal(3, results.Count);
            Assert.Equal(0x41, results[0]);
        }

        /// <summary>
        /// Reset - 空のシーケンスでリセットしても問題ない
        /// </summary>
        [Fact]
        public void Reset_EmptySequence_NoException()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var enumerator = sequence.GetEnumerator();

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            var result = enumerator.MoveNext();
            Assert.False(result);
        }

        #endregion

        #region Enumerator.Current

        /// <summary>
        /// Current - MoveNext 前にアクセスするとデフォルト値を返す
        /// </summary>
        [Fact]
        public void Current_BeforeMoveNext_ReturnsDefaultValue()
        {
            // Arrange
            var bytes = new byte[] { 0x41 };
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.GetEnumerator();

            // Act
            var current = enumerator.Current;

            // Assert
            Assert.Equal(0, current);
        }

        /// <summary>
        /// Current - MoveNext 後にアクセスすると現在のバイトを返す
        /// </summary>
        [Fact]
        public void Current_AfterMoveNext_ReturnsCurrentByte()
        {
            // Arrange
            var bytes = new byte[] { 0x42 };
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.GetEnumerator();

            // Act
            enumerator.MoveNext();
            var current = enumerator.Current;

            // Assert
            Assert.Equal(0x42, current);
        }

        #endregion

        #region Enumerator.IEnumerator

        /// <summary>
        /// IEnumerator.Current - 非ジェネリックインターフェースで正しく動作する
        /// </summary>
        [Fact]
        public void IEnumerator_Current_ReturnsCorrectByte()
        {
            // Arrange
            var bytes = new byte[] { 0x43 };
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = (System.Collections.IEnumerator)sequence.GetEnumerator();

            // Act
            enumerator.MoveNext();
            var current = enumerator.Current;

            // Assert
            Assert.Equal((byte)0x43, current);
        }

        /// <summary>
        /// IEnumerator.GetEnumerator - 非ジェネリック列挙子を返す
        /// </summary>
        [Fact]
        public void IEnumerator_GetEnumerator_ReturnsIEnumerator()
        {
            // Arrange
            var bytes = new byte[] { 0x44 };
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var enumerator = ((System.Collections.IEnumerable)sequence).GetEnumerator();

            // Assert
            Assert.NotNull(enumerator);
            Assert.IsType<Utf8StringSequence.Enumerator>(enumerator);
        }

        #endregion

        #region Enumerator.IEnumerable<byte>

        /// <summary>
        /// IEnumerable<byte>.GetEnumerator - ジェネリック列挙子を返す
        /// </summary>
        [Fact]
        public void IEnumerableByte_GetEnumerator_ReturnsGenericEnumerator()
        {
            // Arrange
            var bytes = new byte[] { 0x45 };
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var enumerator = ((IEnumerable<byte>)sequence).GetEnumerator();

            // Assert
            Assert.NotNull(enumerator);
            Assert.IsType<Utf8StringSequence.Enumerator>(enumerator);
        }

        #endregion

        #region RuneEnumerator.MoveNext()

        /// <summary>
        /// MoveNext - 空のシーケンスで false を返す
        /// </summary>
        [Fact]
        public void RuneMoveNext_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
            Assert.Equal(default(Rune), enumerator.Current);
        }

        /// <summary>
        /// MoveNext - 単一 ASCII 文字で true を返す
        /// </summary>
        [Fact]
        public void RuneMoveNext_SingleAsciiChar_ReturnsTrue()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("A");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal('A', enumerator.Current.Value);
        }

        /// <summary>
        /// MoveNext - 複数の ASCII 文字を正しく列挙する
        /// </summary>
        [Fact]
        public void RuneMoveNext_MultipleAsciiChars_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("ABC");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();
            var results = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(3, results.Count);
            Assert.Equal('A', results[0].Value);
            Assert.Equal('B', results[1].Value);
            Assert.Equal('C', results[2].Value);
        }

        /// <summary>
        /// MoveNext - 2 バイト UTF-8 文字（例：é）を正しく列挙する
        /// </summary>
        [Fact]
        public void RuneMoveNext_TwoByteUtf8Char_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("café");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();
            var results = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(4, results.Count); // c, a, f, é
            Assert.Equal('é', results[3].Value);
        }

        /// <summary>
        /// MoveNext - 3 バイト UTF-8 文字（例：中）を正しく列挙する
        /// </summary>
        [Fact]
        public void RuneMoveNext_ThreeByteUtf8Char_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("中文");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();
            var results = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(2, results.Count); // 中，文
            Assert.Equal('中', results[0].Value);
            Assert.Equal('文', results[1].Value);
        }

        /// <summary>
        /// MoveNext - 4 バイト UTF-8 文字（絵文字）を正しく列挙する
        /// </summary>
        [Fact]
        public void RuneMoveNext_FourByteUtf8Char_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("😀");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();
            var results = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(1, (int)results.Count);
            Assert.Equal(new Rune("😀"[0], "😀"[1]), results[0]);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=true の場合、置換文字を返す
        /// </summary>
        [Fact]
        public void RuneMoveNext_InvalidUtf8WithReplaceTrue_ReturnsReplacementChar()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(new byte[] { 0xFF, 0xFE }); // 無効な UTF-8
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes(replaceInvalidSequences: true);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal(Rune.ReplacementChar.Value, enumerator.Current.Value);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=false の場合、例外をスローする
        /// </summary>
        [Fact]
        public void RuneMoveNext_InvalidUtf8WithReplaceFalse_ThrowsDecoderFallbackException()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(new byte[] { 0xFF, 0xFE }); // 無効な UTF-8
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes(replaceInvalidSequences: false);

            // Act & Assert
            Assert.Throws<System.Text.EncoderFallbackException>(() => enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 境界値：最大 Rune 値（U+10FFFF）を列挙する
        /// </summary>
        [Fact]
        public void RuneMoveNext_MaxRuneValue_EnumeratesCorrectly()
        {
            // Arrange
            var maxRuneBytes = Encoding.UTF8.GetBytes(new string(char.MaxValue, 1));
            var sequence = new Utf8StringSequence(maxRuneBytes);
            var enumerator = sequence.EnumerateRunes();
            var results = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.NotEmpty(results);
        }

        #endregion

        #region RuneEnumerator.Reset()

        /// <summary>
        /// Reset - 列挙子を先頭にリセットする
        /// </summary>
        [Fact]
        public void RuneReset_AfterMoveNext_ResetsToBeginning()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("ABC");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();

            // Act - 最初の Rune に進む
            enumerator.MoveNext();
            var firstRune = enumerator.Current;

            // リセットして再度列挙
            enumerator.Reset();
            var results = new List<Rune>();
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal('A', firstRune.Value);
            Assert.Equal(3, results.Count);
            Assert.Equal('A', results[0].Value);
        }

        /// <summary>
        /// Reset - 空のシーケンスでリセットしても問題ない
        /// </summary>
        [Fact]
        public void RuneReset_EmptySequence_NoException()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            var result = enumerator.MoveNext();
            Assert.False(result);
        }

        #endregion

        #region RuneEnumerator.Current

        /// <summary>
        /// Current - MoveNext 前にアクセスするとデフォルト値を返す
        /// </summary>
        [Fact]
        public void RuneCurrent_BeforeMoveNext_ReturnsDefaultValue()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("A");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();

            // Act
            var current = enumerator.Current;

            // Assert
            Assert.Equal(default(Rune), current);
        }

        /// <summary>
        /// Current - MoveNext 後にアクセスすると現在の Rune を返す
        /// </summary>
        [Fact]
        public void RuneCurrent_AfterMoveNext_ReturnsCurrentRune()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("B");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateRunes();

            // Act
            enumerator.MoveNext();
            var current = enumerator.Current;

            // Assert
            Assert.Equal('B', current.Value);
        }

        #endregion

        #region RuneEnumerator.IEnumerator

        /// <summary>
        /// IEnumerator.Current - 非ジェネリックインターフェースで正しく動作する
        /// </summary>
        [Fact]
        public void RuneIEnumerator_Current_ReturnsCorrectRune()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("C");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = (System.Collections.IEnumerator)sequence.EnumerateRunes();

            // Act
            enumerator.MoveNext();
            var current = enumerator.Current;

            // Assert
            Assert.Equal(new Rune('C'), (Rune)current!);
        }

        /// <summary>
        /// IEnumerator.GetEnumerator - 非ジェネリック列挙子を返す
        /// </summary>
        [Fact]
        public void RuneIEnumerator_GetEnumerator_ReturnsIEnumerator()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("D");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var enumerator = ((System.Collections.IEnumerable)sequence).GetEnumerator();

            // Assert
            Assert.NotNull(enumerator);
        }

        #endregion

        #region RuneEnumerator.IEnumerable<Rune>

        /// <summary>
        /// IEnumerable<Rune>.GetEnumerator - ジェネリック列挙子を返す
        /// </summary>
        [Fact]
        public void RuneIEnumerable_GetEnumerator_ReturnsGenericEnumerator()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("E");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var enumerator = ((System.Collections.Generic.IEnumerable<Rune>)sequence).GetEnumerator();

            // Assert
            Assert.NotNull(enumerator);
            Assert.IsType<Utf8StringSequence.RuneEnumerator>(enumerator);
        }

        #endregion

        #region CharEnumerator.MoveNext()

        /// <summary>
        /// MoveNext - 空のシーケンスで false を返す
        /// </summary>
        [Fact]
        public void CharMoveNext_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
            Assert.Equal(default(char), enumerator.Current);
        }

        /// <summary>
        /// MoveNext - 単一 ASCII 文字で true を返す
        /// </summary>
        [Fact]
        public void CharMoveNext_SingleAsciiChar_ReturnsTrue()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("A");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal('A', enumerator.Current);
        }

        /// <summary>
        /// MoveNext - 複数の ASCII 文字を正しく列挙する
        /// </summary>
        [Fact]
        public void CharMoveNext_MultipleAsciiChars_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("ABC");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();
            var results = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(3, results.Count);
            Assert.Equal('A', results[0]);
            Assert.Equal('B', results[1]);
            Assert.Equal('C', results[2]);
        }

        /// <summary>
        /// MoveNext - 2 バイト UTF-8 文字（例：é）を正しく列挙する
        /// </summary>
        [Fact]
        public void CharMoveNext_TwoByteUtf8Char_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("café");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();
            var results = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(4, results.Count); // c, a, f, é
            Assert.Equal('é', results[3]);
        }

        /// <summary>
        /// MoveNext - 3 バイト UTF-8 文字（例：中）を正しく列挙する
        /// </summary>
        [Fact]
        public void CharMoveNext_ThreeByteUtf8Char_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("中文");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();
            var results = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(2, results.Count); // 中，文
            Assert.Equal('中', results[0]);
            Assert.Equal('文', results[1]);
        }

        /// <summary>
        /// MoveNext - 4 バイト UTF-8 文字（絵文字、サロゲートペア）を正しく列挙する
        /// </summary>
        [Fact]
        public void CharMoveNext_FourByteUtf8Char_SurrogatePair_EnumeratesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("😀");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();
            var results = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert - 絵文字はサロゲートペア（2 つの char）で表現される
            Assert.Equal(2, results.Count);
            Assert.True(char.IsHighSurrogate(results[0]));
            Assert.True(char.IsLowSurrogate(results[1]));
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=true の場合、置換文字を返す
        /// </summary>
        [Fact]
        public void CharMoveNext_InvalidUtf8WithReplaceTrue_ReturnsReplacementChars()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(new byte[] { 0xFF, 0xFE }); // 無効な UTF-8
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars(replaceInvalidSequences: true);
            var results = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert - 不正な先頭バイトは 1 バイトずつ置換文字になる
            Assert.Equal(new[] { '\uFFFD', '\uFFFD' }, results);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=false の場合、例外をスローする
        /// </summary>
        [Fact]
        public void CharMoveNext_InvalidUtf8WithReplaceFalse_ThrowsDecoderFallbackException()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(new byte[] { 0xFF, 0xFE }); // 無効な UTF-8
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars(replaceInvalidSequences: false);

            // Act & Assert
            Assert.Throws<System.Text.EncoderFallbackException>(() => enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 境界値：最大 char 値（ushort.MaxValue）を列挙する
        /// </summary>
        [Fact]
        public void CharMoveNext_MaxCharValue_EnumeratesCorrectly()
        {
            // Arrange
            var maxChar = (char)ushort.MaxValue;
            var maxCharBytes = Encoding.UTF8.GetBytes(new string(maxChar, 1));
            var sequence = new Utf8StringSequence(maxCharBytes);
            var enumerator = sequence.EnumerateChars();
            var results = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Single(results);
            Assert.Equal(maxChar, results[0]);
        }

        #endregion

        #region CharEnumerator.Reset()

        /// <summary>
        /// Reset - 列挙子を先頭にリセットする
        /// </summary>
        [Fact]
        public void CharReset_AfterMoveNext_ResetsToBeginning()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("ABC");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();

            // Act - 最初の文字に進む
            enumerator.MoveNext();
            var firstChar = enumerator.Current;

            // リセットして再度列挙
            enumerator.Reset();
            var results = new List<char>();
            while (enumerator.MoveNext())
            {
                results.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal('A', firstChar);
            Assert.Equal(3, results.Count);
            Assert.Equal('A', results[0]);
        }

        /// <summary>
        /// Reset - 空のシーケンスでリセットしても問題ない
        /// </summary>
        [Fact]
        public void CharReset_EmptySequence_NoException()
        {
            // Arrange
            var bytes = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            var result = enumerator.MoveNext();
            Assert.False(result);
        }

        #endregion

        #region CharEnumerator.Current

        /// <summary>
        /// Current - MoveNext 前にアクセスするとデフォルト値を返す
        /// </summary>
        [Fact]
        public void CharCurrent_BeforeMoveNext_ReturnsDefaultValue()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("A");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();

            // Act
            var current = enumerator.Current;

            // Assert
            Assert.Equal(default(char), current);
        }

        /// <summary>
        /// Current - MoveNext 後にアクセスすると現在の文字を返す
        /// </summary>
        [Fact]
        public void CharCurrent_AfterMoveNext_ReturnsCurrentChar()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("B");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = sequence.EnumerateChars();

            // Act
            enumerator.MoveNext();
            var current = enumerator.Current;

            // Assert
            Assert.Equal('B', current);
        }

        #endregion

        #region CharEnumerator.IEnumerator

        /// <summary>
        /// IEnumerator.Current - 非ジェネリックインターフェースで正しく動作する
        /// </summary>
        [Fact]
        public void CharIEnumerator_Current_ReturnsCorrectChar()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("C");
            var sequence = new Utf8StringSequence(bytes);
            var enumerator = (System.Collections.IEnumerator)sequence.EnumerateChars();

            // Act
            enumerator.MoveNext();
            var current = enumerator.Current;

            // Assert
            Assert.Equal('C', (char)current!);
        }

        /// <summary>
        /// IEnumerator.GetEnumerator - 非ジェネリック列挙子を返す
        /// </summary>
        [Fact]
        public void CharIEnumerator_GetEnumerator_ReturnsIEnumerator()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("D");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var enumerator = ((System.Collections.IEnumerable)sequence.EnumerateChars()).GetEnumerator();

            // Assert
            Assert.NotNull(enumerator);
            Assert.IsType<Utf8StringSequence.CharEnumerator>(enumerator);
            Assert.True(enumerator.MoveNext());
            Assert.Equal('D', enumerator.Current);
        }

        #endregion

        #region CharEnumerator.IEnumerable<char>

        /// <summary>
        /// IEnumerable<char>.GetEnumerator - ジェネリック列挙子を返す
        /// </summary>
        [Fact]
        public void CharIEnumerable_GetEnumerator_ReturnsGenericEnumerator()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("E");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            var enumerator = ((IEnumerable<char>)sequence).GetEnumerator();

            // Assert
            Assert.NotNull(enumerator);
            Assert.IsType<Utf8StringSequence.CharEnumerator>(enumerator);
        }

        #endregion

        #region TryFormat(Span<byte>, out int, ReadOnlySpan<char>, IFormatProvider?)

        /// <summary>
        /// TryFormat - 有効なバイト配列と十分なサイズの宛先を指定した場合_成功し、書き込まれたバイト数を返す
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_ValidDestinationAndSufficientSize_ReturnsTrueAndBytesWritten()
        {
            // Arrange
            var sourceText = "Hello";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new byte[10];
            int bytesWritten;

            // Act
            var result = sequence.TryFormat(destination, out bytesWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(bytes.Length, bytesWritten);
            Assert.Equal(bytes, destination.AsSpan(0, bytesWritten).ToArray());
        }

        /// <summary>
        /// TryFormat - 空のシーケンスを指定した場合_成功し、0 バイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_EmptySequence_ReturnsTrueAndZeroBytesWritten()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var destination = new byte[10];
            int bytesWritten;

            // Act
            var result = sequence.TryFormat(destination, out bytesWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(0, bytesWritten);
        }

        /// <summary>
        /// TryFormat - 宛先のサイズがソースより小さい場合_失敗し、0 を返す
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_DestinationTooSmall_ReturnsFalseAndZeroBytesWritten()
        {
            // Arrange
            var sourceText = "Hello World";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new byte[5]; // ソースより小さい
            int bytesWritten;

            // Act
            var result = sequence.TryFormat(destination, out bytesWritten, default, null);

            // Assert
            Assert.False(result);
            Assert.Equal(0, bytesWritten);
        }

        /// <summary>
        /// TryFormat - 宛先のサイズがソースと等しい場合_成功し、すべてのバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_DestinationEqualToSourceSize_ReturnsTrueAndAllBytesWritten()
        {
            // Arrange
            var sourceText = "Test";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new byte[bytes.Length]; // ちょうど同じサイズ
            int bytesWritten;

            // Act
            var result = sequence.TryFormat(destination, out bytesWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(bytes.Length, bytesWritten);
            Assert.Equal(bytes, destination);
        }

        /// <summary>
        /// TryFormat - ソース長が 0x20000000 を超える場合_InternalBufferOverflowException をスローする
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_SourceLengthExceedsLimit_ThrowsInternalBufferOverflowException()
        {
            // Arrange
            // 0x20000000 (536870912) バイトのシーケンスをシミュレートするために、
            // 実際の大きな配列を作成するのは非現実的なので、
            // ReadOnlySequence を直接作成してテストする
            var largeSegment = new byte[0x20000001]; // 0x20000000 より 1 バイト大きい
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(largeSegment));
            var destination = new byte[0x20000001];
            int bytesWritten;

            // Act & Assert
            Assert.Throws<InternalBufferOverflowException>(() =>
                sequence.TryFormat(destination, out bytesWritten, default, null)
            );
        }

        /// <summary>
        /// TryFormat - 宛先長が 0x20000000 を超える場合_InternalBufferOverflowException をスローする
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_DestinationLengthExceedsLimit_ThrowsInternalBufferOverflowException()
        {
            // Arrange
            var sourceText = "Test";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var largeDestination = new byte[0x20000001]; // 0x20000000 より 1 バイト大きい
            int bytesWritten;

            // Act & Assert
            Assert.Throws<InternalBufferOverflowException>(() =>
                sequence.TryFormat(largeDestination, out bytesWritten, default, null)
            );
        }

        /// <summary>
        /// TryFormat - フォーマット引数を指定した場合_無視され、正常にフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_FormatProviderSpecified_IgnoredAndFormatsSuccessfully()
        {
            // Arrange
            var sourceText = "Hello";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new byte[10];
            int bytesWritten;
            var format = "N";
            var provider = System.Globalization.CultureInfo.InvariantCulture;

            // Act
            var result = sequence.TryFormat(destination, out bytesWritten, format.AsSpan(), provider);

            // Assert
            Assert.True(result);
            Assert.Equal(bytes.Length, bytesWritten);
        }

        #endregion

        #region TryFormat(Span<char>, out int, ReadOnlySpan<char>, IFormatProvider?)

        /// <summary>
        /// TryFormat - 有効な文字配列と十分なサイズの宛先を指定した場合_成功し、ASCII 文字は 1 バイト=1 文字に変換される
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_ValidDestinationAndSufficientSize_ReturnsTrueAndCharsWrittenForAscii()
        {
            // Arrange
            var sourceText = "Hello";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new char[10];
            int charsWritten;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceText.Length, charsWritten);
            Assert.Equal(sourceText, new string(destination.AsSpan(0, charsWritten)));
        }

        /// <summary>
        /// TryFormat - 空のシーケンスを指定した場合_成功し、0 文字を書き込む
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_EmptySequence_ReturnsTrueAndZeroCharsWritten()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var destination = new char[10];
            int charsWritten;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(0, charsWritten);
        }

        /// <summary>
        /// TryFormat - 宛先のサイズが変換後の文字数より小さい場合_失敗し、部分的に書き込まれたか 0 を返す
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_DestinationTooSmall_ReturnsFalse()
        {
            // Arrange
            var sourceText = "Hello World";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new char[5]; // 変換後の文字数より小さい
            int charsWritten;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, default, null);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// TryFormat - 宛先のサイズが変換後の文字数と等しい場合_成功し、すべての文字を書き込む
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_DestinationEqualToCharSize_ReturnsTrueAndAllCharsWritten()
        {
            // Arrange
            var sourceText = "Test";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new char[sourceText.Length]; // ちょうど同じサイズ
            int charsWritten;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceText.Length, charsWritten);
            Assert.Equal(sourceText, new string(destination));
        }

        /// <summary>
        /// TryFormat - 多言語文字 (サロゲート対) を含む場合_正常に変換される
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_SurrogatePairCharacters_ConvertedCorrectly()
        {
            // Arrange
            var sourceText = "Hello 世界"; // 日本語文字を含む
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new char[sourceText.Length + 5];
            int charsWritten;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceText.Length, charsWritten);
            Assert.Equal(sourceText, new string(destination.AsSpan(0, charsWritten)));
        }

        /// <summary>
        /// TryFormat - 3 バイト UTF-8 文字 (ギリシャ文字) を含む場合_正常に変換される
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_ThreeByteUtf8Characters_ConvertedCorrectly()
        {
            // Arrange
            var sourceText = "αβγδ"; // ギリシャ文字（各 3 バイト）
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new char[sourceText.Length + 5];
            int charsWritten;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceText.Length, charsWritten);
            Assert.Equal(sourceText, new string(destination.AsSpan(0, charsWritten)));
        }

        /// <summary>
        /// TryFormat - 境界値：0x20000000 バイトのソース長の場合_InternalBufferOverflowException をスローする
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_SourceLengthAtBoundary_ThrowsInternalBufferOverflowException()
        {
            // Arrange
            // 0x20000000 バイトのシーケンス（境界値）
            var largeSegment = new byte[0x20000001]; // 0x20000000 より 1 バイト大きい
            var sequence = new Utf8StringSequence(new ReadOnlySequence<byte>(largeSegment));
            var destination = new char[100];
            int charsWritten;

            // Act & Assert
            Assert.Throws<InternalBufferOverflowException>(() =>
                sequence.TryFormat(destination, out charsWritten, default, null)
            );
        }

        /// <summary>
        /// TryFormat - 宛先長が 0x20000000 を超える場合_InternalBufferOverflowException をスローする
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_DestinationLengthExceedsLimit_ThrowsInternalBufferOverflowException()
        {
            // Arrange
            var sourceText = "Test";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var largeDestination = new char[0x20000001]; // 0x20000000 より 1 バイト大きい
            int charsWritten;

            // Act & Assert
            Assert.Throws<InternalBufferOverflowException>(() =>
                sequence.TryFormat(largeDestination, out charsWritten, default, null)
            );
        }

        /// <summary>
        /// TryFormat - フォーマット引数を指定した場合_無視され、正常にフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_FormatProviderSpecified_IgnoredAndFormatsSuccessfully()
        {
            // Arrange
            var sourceText = "Hello";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new char[10];
            int charsWritten;
            var format = "N";
            var provider = System.Globalization.CultureInfo.InvariantCulture;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, format.AsSpan(), provider);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceText.Length, charsWritten);
        }

        /// <summary>
        /// TryFormat - 境界値文字：1 バイト文字と 4 バイト文字の混合
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_MixedByteLengthCharacters_ConvertedCorrectly()
        {
            // Arrange
            // ASCII(1 バイト) + 2 バイト文字 + 3 バイト文字 + 4 バイト文字 (絵文字)
            var sourceText = "Aあ🎉";
            var bytes = Encoding.UTF8.GetBytes(sourceText);
            var sequence = new Utf8StringSequence(bytes);
            var destination = new char[sourceText.Length + 5];
            int charsWritten;

            // Act
            var result = sequence.TryFormat(destination, out charsWritten, default, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceText.Length, charsWritten);
            Assert.Equal(sourceText, new string(destination.AsSpan(0, charsWritten)));
        }

        #endregion
    }
}
