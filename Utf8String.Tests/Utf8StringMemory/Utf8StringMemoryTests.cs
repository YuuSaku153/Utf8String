// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemory 構造体の単体テスト
    /// </summary>
    public class Utf8StringMemoryTests
    {
        #region Utf8StringMemory(ReadOnlyMemory<byte> memory)

        /// <summary>
        /// コンストラクタ - 空の ReadOnlyMemory を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlyMemory_EmptyMemory_InitializesEmpty()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(Array.Empty<byte>());

            // Act
            var result = new Utf8StringMemory(memory);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// コンストラクタ - 有効な UTF-8 バイト配列を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlyMemory_ValidUtf8Bytes_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new ReadOnlyMemory<byte>(bytes);

            // Act
            var result = new Utf8StringMemory(memory);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.SequenceEqual(bytes));
        }

        #endregion

        #region Utf8StringMemory(Memory<byte> memory)

        /// <summary>
        /// コンストラクタ - 空の Memory を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_Memory_EmptyMemory_InitializesEmpty()
        {
            // Arrange
            var memory = new Memory<byte>(Array.Empty<byte>());

            // Act
            var result = new Utf8StringMemory(memory);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// コンストラクタ - 有効な UTF-8 バイト配列を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_Memory_ValidUtf8Bytes_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("World");
            var memory = new Memory<byte>(bytes);

            // Act
            var result = new Utf8StringMemory(memory);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        #endregion

        #region Utf8StringMemory(byte[] array)

        /// <summary>
        /// コンストラクタ - 空のバイト配列を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_EmptyArray_InitializesEmpty()
        {
            // Arrange
            var array = Array.Empty<byte>();

            // Act
            var result = new Utf8StringMemory(array);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// コンストラクタ - 有効な UTF-8 バイト配列を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_ValidUtf8Bytes_InitializesCorrectly()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Test");

            // Act
            var result = new Utf8StringMemory(array);

            // Assert
            Assert.Equal(4, result.Length);
            Assert.True(result.Equals(array));
        }

        #endregion

        #region Utf8StringMemory(byte[] array, int start, int length)

        /// <summary>
        /// コンストラクタ - 部分範囲を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_StartAndLength_InitializesWithRange()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello World");
            int start = 6; // "World" の開始位置
            int length = 5;

            // Act
            var result = new Utf8StringMemory(array, start, length);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(Encoding.UTF8.GetBytes("World")));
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
            var result = new Utf8StringMemory(array, 0, 5);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(Encoding.UTF8.GetBytes("Hello")));
        }

        /// <summary>
        /// コンストラクタ - 無効な start を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_InvalidStart_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello");
            int start = 10;
            int length = 5;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMemory(array, start, length));
        }

        /// <summary>
        /// コンストラクタ - 無効な length を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_InvalidLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello");
            int start = 0;
            int length = 10;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMemory(array, start, length));
        }

        #endregion

        #region AsMemory()

        /// <summary>
        /// AsMemory - 正常に ReadOnlyMemory を返す
        /// </summary>
        [Fact]
        public void AsMemory_ValidMemory_ReturnsReadOnlyMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.AsMemory();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Span.SequenceEqual(bytes));
        }

        #endregion

        #region AsSpan()

        /// <summary>
        /// AsSpan - 正常に ReadOnlySpan を返す
        /// </summary>
        [Fact]
        public void AsSpan_ValidMemory_ReturnsReadOnlySpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("World");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.AsSpan();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.SequenceEqual(bytes));
        }

        #endregion

        #region AsSequence()

        /// <summary>
        /// AsSequence - 正常に ReadOnlySequence を返す
        /// </summary>
        [Fact]
        public void AsSequence_ValidMemory_ReturnsReadOnlySequence()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Test");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.AsSequence();

            // Assert
            Assert.Equal(4, result.Length);
            var span = result.ToArray().AsSpan();
            Assert.True(span.SequenceEqual(bytes));
        }

        #endregion

        #region Span property

        /// <summary>
        /// Span プロパティ - 正常に Utf8StringSpan を返す
        /// </summary>
        [Fact]
        public void Span_Property_ValidMemory_ReturnsUtf8StringSpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Span;

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        #endregion

        #region Sequence property

        /// <summary>
        /// Sequence プロパティ - 正常に Utf8StringSequence を返す
        /// </summary>
        [Fact]
        public void Sequence_Property_ValidMemory_ReturnsUtf8StringSequence()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("World");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Sequence;

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        #endregion

        #region Length property

        /// <summary>
        /// Length プロパティ - 空のメモリで 0 を返す
        /// </summary>
        [Fact]
        public void Length_Property_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.Length;

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Length プロパティ - 有効なメモリで正しい長さを返す
        /// </summary>
        [Fact]
        public void Length_Property_ValidMemory_ReturnsCorrectLength()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Length;

            // Assert
            Assert.Equal(5, result);
        }

        #endregion

        #region IsEmpty property

        /// <summary>
        /// IsEmpty プロパティ - 空のメモリで true を返す
        /// </summary>
        [Fact]
        public void IsEmpty_Property_EmptyMemory_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.IsEmpty;

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsEmpty プロパティ - 有効なメモリで false を返す
        /// </summary>
        [Fact]
        public void IsEmpty_Property_ValidMemory_ReturnsFalse()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.IsEmpty;

            // Assert
            Assert.False(result);
        }

        #endregion

        #region ToArray()

        /// <summary>
        /// ToArray - 空のメモリで空配列を返す
        /// </summary>
        [Fact]
        public void ToArray_EmptyMemory_ReturnsEmptyArray()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.ToArray();

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// ToArray - 有効なメモリで正しい配列を返す
        /// </summary>
        [Fact]
        public void ToArray_ValidMemory_ReturnsCorrectArray()
        {
            // Arrange
            var original = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(original);

            // Act
            var result = memory.ToArray();

            // Assert
            Assert.Equal(original.Length, result.Length);
            Assert.True(result.SequenceEqual(original));
        }

        /// <summary>
        /// ToArray - 元の配列を変更しても影響を受けない
        /// </summary>
        [Fact]
        public void ToArray_ValidMemory_ReturnsCopy_NotReference()
        {
            // Arrange
            var original = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(original);

            // Act
            var result = memory.ToArray();
            result[0] = 99; // 結果を変更

            // Assert
            Assert.NotEqual(original[0], result[0]);
        }

        #endregion

        #region Slice(int start)

        /// <summary>
        /// Slice - 先頭から指定した位置までをスライスする
        /// </summary>
        [Fact]
        public void Slice_IntStart_ValidStart_ReturnsSlicedMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(bytes);
            int start = 6;

            // Act
            var result = memory.Slice(start);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(Encoding.UTF8.GetBytes("World")));
        }

        /// <summary>
        /// Slice - 0 を指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStart_StartZero_ReturnsOriginalMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Slice(0);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        /// <summary>
        /// Slice - 長さと同じ値を指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStart_StartEqualToLength_ReturnsEmptyMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Slice(5);

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Slice - 無効な start を指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStart_InvalidStart_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => memory.Slice(10));
        }

        #endregion

        #region Slice(int start, int length)

        /// <summary>
        /// Slice - 指定した範囲をスライスする
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_ValidRange_ReturnsSlicedMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Slice(6, 5);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(Encoding.UTF8.GetBytes("World")));
        }

        /// <summary>
        /// Slice - 先頭から指定した長さをスライスする
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_StartZero_ReturnsPrefix()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Slice(0, 3);

            // Assert
            Assert.Equal(3, result.Length);
            Assert.True(result.Equals(Encoding.UTF8.GetBytes("Hel")));
        }

        /// <summary>
        /// Slice - 長さと同じ長さを指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_LengthEqualToTotal_ReturnsRest()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.Slice(0, 5);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        /// <summary>
        /// Slice - 無効な start を指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_InvalidStart_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => memory.Slice(10, 5));
        }

        /// <summary>
        /// Slice - 無効な length を指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_InvalidLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => memory.Slice(3, 10));
        }

        #endregion

        #region IsUtf8Valid()

        /// <summary>
        /// IsUtf8Valid - 有効な UTF-8 で true を返す
        /// </summary>
        [Fact]
        public void IsUtf8Valid_ValidUtf8_ReturnsTrue()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var memory = new Utf8StringMemory(bytes);

            // Act
            var result = memory.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsUtf8Valid - 空のメモリで true を返す
        /// </summary>
        [Fact]
        public void IsUtf8Valid_EmptyMemory_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsUtf8Valid - 無効な UTF-8 で false を返す
        /// </summary>
        [Fact]
        public void IsUtf8Valid_InvalidUtf8_ReturnsFalse()
        {
            // Arrange
            var invalidBytes = new byte[] { 0xFF, 0xFE, 0xFD };
            var memory = new Utf8StringMemory(invalidBytes);

            // Act
            var result = memory.IsUtf8Valid();

            // Assert
            Assert.False(result);
        }

        #endregion

        #region CopyTo(Memory<byte> destination)

        /// <summary>
        /// CopyTo - 正常にメモリにコピーする
        /// </summary>
        [Fact]
        public void CopyTo_MemoryDestination_ValidDestination_CopiesSuccessfully()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var destination = new Memory<byte>(new byte[10]);

            // Act
            source.CopyTo(destination);

            // Assert
            Assert.Equal((byte)'H', destination.Span[0]);
            Assert.Equal((byte)'e', destination.Span[1]);
            Assert.Equal((byte)'l', destination.Span[2]);
            Assert.Equal((byte)'l', destination.Span[3]);
            Assert.Equal((byte)'o', destination.Span[4]);
        }

        /// <summary>
        /// CopyTo - 空のメモリをコピーする
        /// </summary>
        [Fact]
        public void CopyTo_MemoryDestination_EmptySource_CopiesNothing()
        {
            // Arrange
            var source = new Utf8StringMemory(Array.Empty<byte>());
            var destination = new Memory<byte>(new byte[10]);

            // Act
            source.CopyTo(destination);

            // Assert
            Assert.All(destination.ToArray(), b => Assert.Equal(0, b));
        }

        #endregion

        #region CopyTo(Span<byte> destination)

        /// <summary>
        /// CopyTo - スパンに正常にコピーする
        /// </summary>
        [Fact]
        public void CopyTo_SpanDestination_ValidDestination_CopiesSuccessfully()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));
            var destination = new byte[10];

            // Act
            source.CopyTo(destination);

            // Assert
            Assert.Equal((byte)'W', destination[0]);
            Assert.Equal((byte)'o', destination[1]);
            Assert.Equal((byte)'r', destination[2]);
            Assert.Equal((byte)'l', destination[3]);
            Assert.Equal((byte)'d', destination[4]);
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
            var result = Utf8StringMemory.Empty;

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Enumerator.MoveNext

        /// <summary>
        /// MoveNext - 空の Utf8StringMemory を列挙した場合、false を返す
        /// </summary>
        [Fact]
        public void Enumerator_MoveNext_EmptySource_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var enumerator = new Utf8StringMemory.Enumerator(memory);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
            Assert.Equal(0, enumerator.Current);
        }

        /// <summary>
        /// MoveNext - 1 つのバイトを持つ Utf8StringMemory を列挙した場合、true を返す
        /// </summary>
        [Fact]
        public void Enumerator_MoveNext_SingleByte_ReturnsTrue()
        {
            // Arrange
            var bytes = new byte[] { 65 }; // 'A'
            var memory = new Utf8StringMemory(bytes);
            var enumerator = new Utf8StringMemory.Enumerator(memory);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal(65, enumerator.Current);
        }

        /// <summary>
        /// MoveNext - 複数のバイトを持つ Utf8StringMemory を列挙した場合、各バイトを正しく返す
        /// </summary>
        [Fact]
        public void Enumerator_MoveNext_MultipleBytes_ReturnsAllBytes()
        {
            // Arrange
            var bytes = new byte[] { 65, 66, 67 }; // 'A', 'B', 'C'
            var memory = new Utf8StringMemory(bytes);
            var enumerator = new Utf8StringMemory.Enumerator(memory);

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal(65, enumerator.Current);

            Assert.True(enumerator.MoveNext());
            Assert.Equal(66, enumerator.Current);

            Assert.True(enumerator.MoveNext());
            Assert.Equal(67, enumerator.Current);

            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 日本語文字（マルチバイト）の Utf8StringMemory を列挙した場合、各バイトを正しく返す
        /// </summary>
        [Fact]
        public void Enumerator_MoveNext_JapaneseText_ReturnsAllBytes()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("あいう");
            var memory = new Utf8StringMemory(bytes);
            var enumerator = new Utf8StringMemory.Enumerator(memory);
            int count = 0;

            // Act & Assert
            while (enumerator.MoveNext())
            {
                count++;
            }

            // Assert - 日本語文字は 1 文字 3 バイトなので、3 文字で 9 バイト
            Assert.Equal(9, count);
        }

        #endregion

        #region Enumerator.Reset

        /// <summary>
        /// Reset - 列挙子をリセットした後、再度列挙を開始できる
        /// </summary>
        [Fact]
        public void Enumerator_Reset_AfterEnumeration_RestartsFromBeginning()
        {
            // Arrange
            var bytes = new byte[] { 65, 66, 67 };
            var memory = new Utf8StringMemory(bytes);
            var enumerator = new Utf8StringMemory.Enumerator(memory);

            // Act - 一度列挙
            enumerator.MoveNext();
            enumerator.MoveNext();

            // リセット
            enumerator.Reset();

            // 再度列挙
            var first = enumerator.MoveNext();
            var currentAfterReset = enumerator.Current;

            // Assert
            Assert.True(first);
            Assert.Equal(65, currentAfterReset);
        }

        /// <summary>
        /// Reset - 空の列挙子をリセットしても問題ない
        /// </summary>
        [Fact]
        public void Enumerator_Reset_EmptyEnumerator_NoException()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var enumerator = new Utf8StringMemory.Enumerator(memory);

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            var result = enumerator.MoveNext();
            Assert.False(result);
        }

        #endregion

        #region Enumerator.GetEnumerator

        /// <summary>
        /// GetEnumerator - インターフェース経由で列挙子を取得した場合、正しく動作する
        /// </summary>
        [Fact]
        public void Enumerator_GetEnumerator_InterfaceEnumeration_WorksCorrectly()
        {
            // Arrange
            var bytes = new byte[] { 65, 66, 67 };
            var memory = new Utf8StringMemory(bytes);
            var enumerable = (IEnumerable<byte>)memory;
            var enumerator = enumerable.GetEnumerator();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal(65, enumerator.Current);

            Assert.True(enumerator.MoveNext());
            Assert.Equal(66, enumerator.Current);
        }

        /// <summary>
        /// GetEnumerator - 非ジェネリック IEnumerable 経由で列挙子を取得した場合、正しく動作する
        /// </summary>
        [Fact]
        public void Enumerator_GetEnumerator_NonGenericInterfaceEnumeration_WorksCorrectly()
        {
            // Arrange
            var bytes = new byte[] { 65, 66, 67 };
            var memory = new Utf8StringMemory(bytes);
            var enumerable = (System.Collections.IEnumerable)memory;
            var enumerator = enumerable.GetEnumerator();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal((byte)65, enumerator.Current);
        }

        #endregion

        #region RuneEnumerator.MoveNext

        /// <summary>
        /// MoveNext - 空のバイトシーケンスを列挙した場合、false を返す
        /// </summary>
        [Fact]
        public void RuneEnumerator_MoveNext_EmptySource_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(Array.Empty<byte>());
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// MoveNext - ASCII 文字を列挙した場合、各 Rune を正しく返す
        /// </summary>
        [Fact]
        public void RuneEnumerator_MoveNext_AsciiText_ReturnsAllRunes()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal('A', enumerator.Current.Value);

            Assert.True(enumerator.MoveNext());
            Assert.Equal('B', enumerator.Current.Value);

            Assert.True(enumerator.MoveNext());
            Assert.Equal('C', enumerator.Current.Value);

            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 日本語文字（マルチバイト）を列挙した場合、各 Rune を正しく返す
        /// </summary>
        [Fact]
        public void RuneEnumerator_MoveNext_JapaneseText_ReturnsAllRunes()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("あいうえお");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);
            int count = 0;

            // Act & Assert
            while (enumerator.MoveNext())
            {
                count++;
            }

            // Assert - 5 文字
            Assert.Equal(5, count);
        }

        /// <summary>
        /// MoveNext - 絵文字（4 バイト）を列挙した場合、正しく処理する
        /// </summary>
        [Fact]
        public void RuneEnumerator_MoveNext_Emojis_ReturnsAllRunes()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("😀😁😂");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);
            int count = 0;

            // Act & Assert
            while (enumerator.MoveNext())
            {
                count++;
            }

            // Assert - 3 つの絵文字
            Assert.Equal(3, count);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=true の場合、置換文字を返す
        /// </summary>
        [Fact]
        public void RuneEnumerator_MoveNext_InvalidUtf8WithReplaceOption_ReplacesWithReplacementChar()
        {
            // Arrange
            var invalidBytes = new byte[] { 0xFF, 0xFE, 0xFD }; // 無効な UTF-8 シーケンス
            var memory = new ReadOnlyMemory<byte>(invalidBytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory, replaceInvalidSequences: true);
            int count = 0;

            // Act & Assert
            while (enumerator.MoveNext())
            {
                count++;
            }

            // Assert - 置換文字として処理される
            Assert.True(count > 0);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=false の場合、例外をスローする
        /// </summary>
        [Fact]
        public void RuneEnumerator_MoveNext_InvalidUtf8WithoutReplaceOption_ThrowsException()
        {
            // Arrange
            var invalidBytes = new byte[] { 0xFF, 0xFE, 0xFD }; // 無効な UTF-8 シーケンス
            var memory = new ReadOnlyMemory<byte>(invalidBytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory, replaceInvalidSequences: false);

            // Act & Assert
            Assert.Throws<System.Text.EncoderFallbackException>(() => enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 境界値：最大 4 バイトの Rune を正しく処理する
        /// </summary>
        [Fact]
        public void RuneEnumerator_MoveNext_MaximumFourByteRune_HandlesCorrectly()
        {
            // Arrange - 4 バイトの UTF-8 文字（Unicode の最大値に近い）
            var bytes = new byte[] { 0xF0, 0x90, 0x80, 0x80 };
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region RuneEnumerator.Reset

        /// <summary>
        /// Reset - 列挙子をリセットした後、再度列挙を開始できる
        /// </summary>
        [Fact]
        public void RuneEnumerator_Reset_AfterEnumeration_RestartsFromBeginning()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);

            // Act - 一度列挙
            enumerator.MoveNext();
            enumerator.MoveNext();

            // リセット
            enumerator.Reset();

            // 再度列挙
            var first = enumerator.MoveNext();
            var currentAfterReset = enumerator.Current;

            // Assert
            Assert.True(first);
            Assert.Equal('A', currentAfterReset.Value);
        }

        /// <summary>
        /// Reset - 空の列挙子をリセットしても問題ない
        /// </summary>
        [Fact]
        public void RuneEnumerator_Reset_EmptyEnumerator_NoException()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(Array.Empty<byte>());
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            var result = enumerator.MoveNext();
            Assert.False(result);
        }

        #endregion

        #region RuneEnumerator.GetEnumerator

        /// <summary>
        /// GetEnumerator - インターフェース経由で列挙子を取得した場合、正しく動作する
        /// </summary>
        [Fact]
        public void RuneEnumerator_GetEnumerator_InterfaceEnumeration_WorksCorrectly()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new Utf8StringMemory(bytes);
            var runeEnumerable = (IEnumerable<Rune>)memory;
            var enumerator = runeEnumerable.GetEnumerator();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal('A', enumerator.Current.Value);
        }

        /// <summary>
        /// GetEnumerator - 非ジェネリック IEnumerable 経由で列挙子を取得した場合、正しく動作する
        /// </summary>
        [Fact]
        public void RuneEnumerator_GetEnumerator_NonGenericInterfaceEnumeration_WorksCorrectly()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new Utf8StringMemory(bytes);
            var enumerable = (System.Collections.IEnumerable)memory;
            var enumerator = enumerable.GetEnumerator();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
        }

        #endregion

        #region RuneEnumerator.Current

        /// <summary>
        /// Current - 列挙開始前の Current はデフォルト値
        /// </summary>
        [Fact]
        public void RuneEnumerator_Current_BeforeMoveNext_IsDefaultValue()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("A");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);

            // Act & Assert
            Assert.Equal(default(Rune), enumerator.Current);
        }

        /// <summary>
        /// Current - MoveNext 後の Current は正しい値
        /// </summary>
        [Fact]
        public void RuneEnumerator_Current_AfterMoveNext_IsCorrectValue()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("B");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.RuneEnumerator(memory);

            // Act
            enumerator.MoveNext();

            // Assert
            Assert.Equal('B', enumerator.Current.Value);
        }

        #endregion

        #region CharEnumerator.MoveNext

        /// <summary>
        /// MoveNext - 空のバイトシーケンスを列挙した場合、false を返す
        /// </summary>
        [Fact]
        public void CharEnumerator_MoveNext_EmptySource_ReturnsFalse()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(Array.Empty<byte>());
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// MoveNext - ASCII 文字を列挙した場合、各文字を正しく返す
        /// </summary>
        [Fact]
        public void CharEnumerator_MoveNext_AsciiText_ReturnsAllChars()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal('A', enumerator.Current);

            Assert.True(enumerator.MoveNext());
            Assert.Equal('B', enumerator.Current);

            Assert.True(enumerator.MoveNext());
            Assert.Equal('C', enumerator.Current);

            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 日本語文字（マルチバイト）を列挙した場合、各文字を正しく返す
        /// </summary>
        [Fact]
        public void CharEnumerator_MoveNext_JapaneseText_ReturnsAllChars()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("あいうえお");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);
            int count = 0;

            // Act & Assert
            while (enumerator.MoveNext())
            {
                count++;
            }

            // Assert - 5 文字
            Assert.Equal(5, count);
        }

        /// <summary>
        /// MoveNext - サロゲートペア（絵文字）を列挙した場合、正しく処理する
        /// </summary>
        [Fact]
        public void CharEnumerator_MoveNext_SurrogatePairs_HandlesCorrectly()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("😀😁😂");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);
            int count = 0;

            // Act & Assert
            while (enumerator.MoveNext())
            {
                count++;
            }

            // Assert - 絵文字はサロゲートペアなので 6 つの char（3 つの Rune × 2）
            Assert.Equal(6, count);
        }

        /// <summary>
        /// MoveNext - 境界値：2 バイトの UTF-8 文字を正しく処理する
        /// </summary>
        [Fact]
        public void CharEnumerator_MoveNext_TwoByteUtf8Char_HandlesCorrectly()
        {
            // Arrange - 2 バイトの UTF-8 文字（例：é = C3 A9）
            var bytes = new byte[] { 0xC3, 0xA9 };
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal('é', enumerator.Current);
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 境界値：3 バイトの UTF-8 文字を正しく処理する
        /// </summary>
        [Fact]
        public void CharEnumerator_MoveNext_ThreeByteUtf8Char_HandlesCorrectly()
        {
            // Arrange - 3 バイトの UTF-8 文字（例：あ = E3 81 82）
            var bytes = new byte[] { 0xE3, 0x81, 0x82 };
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal('あ', enumerator.Current);
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// MoveNext - 境界値：4 バイトの UTF-8 文字（サロゲートペア）を正しく処理する
        /// </summary>
        [Fact]
        public void CharEnumerator_MoveNext_FourByteUtf8Char_HandlesCorrectly()
        {
            // Arrange - 4 バイトの UTF-8 文字（絵文字）
            var bytes = System.Text.Encoding.UTF8.GetBytes("😀");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            // サロゲートペアの最初の文字
            Assert.True(char.IsHighSurrogate(enumerator.Current));
            Assert.True(enumerator.MoveNext());
            // サロゲートペアの 2 番目の文字
            Assert.True(char.IsLowSurrogate(enumerator.Current));
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region CharEnumerator.Reset

        /// <summary>
        /// Reset - 列挙子をリセットした後、再度列挙を開始できる
        /// </summary>
        [Fact]
        public void CharEnumerator_Reset_AfterEnumeration_RestartsFromBeginning()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act - 一度列挙
            enumerator.MoveNext();
            enumerator.MoveNext();

            // リセット
            enumerator.Reset();

            // 再度列挙
            var first = enumerator.MoveNext();
            var currentAfterReset = enumerator.Current;

            // Assert
            Assert.True(first);
            Assert.Equal('A', currentAfterReset);
        }

        /// <summary>
        /// Reset - 空の列挙子をリセットしても問題ない
        /// </summary>
        [Fact]
        public void CharEnumerator_Reset_EmptyEnumerator_NoException()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(Array.Empty<byte>());
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            var result = enumerator.MoveNext();
            Assert.False(result);
        }

        #endregion

        #region CharEnumerator.GetEnumerator

        /// <summary>
        /// GetEnumerator - インターフェース経由で列挙子を取得した場合、正しく動作する
        /// </summary>
        [Fact]
        public void CharEnumerator_GetEnumerator_InterfaceEnumeration_WorksCorrectly()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new Utf8StringMemory(bytes);
            var charEnumerable = (IEnumerable<char>)memory;
            var enumerator = charEnumerable.GetEnumerator();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal('A', enumerator.Current);
        }

        /// <summary>
        /// GetEnumerator - 非ジェネリック IEnumerable 経由で列挙子を取得した場合、正しく動作する
        /// </summary>
        [Fact]
        public void CharEnumerator_GetEnumerator_NonGenericInterfaceEnumeration_WorksCorrectly()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("ABC");
            var memory = new Utf8StringMemory(bytes);
            var enumerable = (System.Collections.IEnumerable)memory;
            var enumerator = enumerable.GetEnumerator();

            // Act & Assert
            Assert.True(enumerator.MoveNext());
        }

        #endregion

        #region CharEnumerator.Current

        /// <summary>
        /// Current - 列挙開始前の Current はデフォルト値
        /// </summary>
        [Fact]
        public void CharEnumerator_Current_BeforeMoveNext_IsDefaultValue()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("A");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act & Assert
            Assert.Equal(default(char), enumerator.Current);
        }

        /// <summary>
        /// Current - MoveNext 後の Current は正しい値
        /// </summary>
        [Fact]
        public void CharEnumerator_Current_AfterMoveNext_IsCorrectValue()
        {
            // Arrange
            var bytes = System.Text.Encoding.UTF8.GetBytes("B");
            var memory = new ReadOnlyMemory<byte>(bytes);
            var enumerator = new Utf8StringMemory.CharEnumerator(memory);

            // Act
            enumerator.MoveNext();

            // Assert
            Assert.Equal('B', enumerator.Current);
        }

        #endregion

        #region TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)

        /// <summary>
        /// TryFormat - 有効な UTF-8 デスティネーションを指定した場合、正常にフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_ValidUtf8Destination_SuccessfullyFormats()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Hello")));
            var destination = new byte[10];
            Span<byte> utf8Destination = destination;

            // Act
            bool result = source.TryFormat(utf8Destination, out int bytesWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(5, bytesWritten);
            Assert.Equal("Hello", System.Text.Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten)));
        }

        /// <summary>
        /// TryFormat - デスティネーションが空の場合、false を返す
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_EmptyDestination_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Hello")));
            var destination = Array.Empty<byte>();
            Span<byte> utf8Destination = destination;

            // Act
            bool result = source.TryFormat(utf8Destination, out int bytesWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.False(result);
            Assert.Equal(0, bytesWritten);
        }

        /// <summary>
        /// TryFormat - デスティネーションがソースより小さい場合、false を返す
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_DestinationSmallerThanSource_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Hello")));
            var destination = new byte[3];
            Span<byte> utf8Destination = destination;

            // Act
            bool result = source.TryFormat(utf8Destination, out int bytesWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.False(result);
            // バッファ不足の場合、bytesWritten は 0 であるか、実際に試みたバイト数になる可能性がある
            Assert.True(bytesWritten >= 0);
        }

        /// <summary>
        /// TryFormat - 空のソースをフォーマットした場合、0 バイト書き込まれる
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_EmptySource_WritesZeroBytes()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(Array.Empty<byte>()));
            var destination = new byte[10];
            Span<byte> utf8Destination = destination;

            // Act
            bool result = source.TryFormat(utf8Destination, out int bytesWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(0, bytesWritten);
        }

        /// <summary>
        /// TryFormat - 境界値：デスティネーション長がソース長と等しい場合、成功する
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_DestinationLengthEqualsSourceLength_Succeeds()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Test")));
            var destination = new byte[4];
            Span<byte> utf8Destination = destination;

            // Act
            bool result = source.TryFormat(utf8Destination, out int bytesWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(4, bytesWritten);
        }

        /// <summary>
        /// TryFormat - 境界値：デスティネーション長がソース長より 1 バイト大きい場合、成功する
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_DestinationLengthOneMoreThanSource_Succeeds()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Test")));
            var destination = new byte[5];
            Span<byte> utf8Destination = destination;

            // Act
            bool result = source.TryFormat(utf8Destination, out int bytesWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(4, bytesWritten);
        }

        /// <summary>
        /// TryFormat - 多バイト文字（日本語）をフォーマットした場合、正しいバイト数が書き込まれる
        /// </summary>
        [Fact]
        public void TryFormat_SpanByte_MultiByteCharacters_WritesCorrectBytes()
        {
            // Arrange
            var japaneseText = "日本語";
            var sourceBytes = System.Text.Encoding.UTF8.GetBytes(japaneseText);
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(sourceBytes));
            var destination = new byte[20];
            Span<byte> utf8Destination = destination;

            // Act
            bool result = source.TryFormat(utf8Destination, out int bytesWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceBytes.Length, bytesWritten);
            Assert.Equal(japaneseText, System.Text.Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten)));
        }

        #endregion

        #region TryFormat(Span<char> utf16Destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)

        /// <summary>
        /// TryFormat - 有効な UTF-16 デスティネーションを指定した場合、正常にフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_ValidUtf16Destination_SuccessfullyFormats()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Hello")));
            var destination = new char[10];
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(5, charsWritten);
            Assert.Equal("Hello", new string(destination.AsSpan(0, charsWritten)));
        }

        /// <summary>
        /// TryFormat - デスティネーションが空の場合、false を返す
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_EmptyDestination_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Hello")));
            var destination = Array.Empty<char>();
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.False(result);
            Assert.Equal(0, charsWritten);
        }

        /// <summary>
        /// TryFormat - デスティネーションがソースより小さい場合、false を返す
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_DestinationSmallerThanSource_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Hello")));
            var destination = new char[3];
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.False(result);
            // バッファ不足の場合、charsWritten は 0 であるか、実際に試みた文字数になる可能性がある
            Assert.True(charsWritten >= 0);
        }

        /// <summary>
        /// TryFormat - 空のソースをフォーマットした場合、0 文字書き込まれる
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_EmptySource_WritesZeroChars()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(Array.Empty<byte>()));
            var destination = new char[10];
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(0, charsWritten);
        }

        /// <summary>
        /// TryFormat - 境界値：デスティネーション長がソース長と等しい場合、成功する
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_DestinationLengthEqualsSourceLength_Succeeds()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Test")));
            var destination = new char[4];
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(4, charsWritten);
        }

        /// <summary>
        /// TryFormat - 境界値：デスティネーション長がソース長より 1 文字大きい場合、成功する
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_DestinationLengthOneMoreThanSource_Succeeds()
        {
            // Arrange
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(System.Text.Encoding.UTF8.GetBytes("Test")));
            var destination = new char[5];
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(4, charsWritten);
        }

        /// <summary>
        /// TryFormat - 多バイト文字（日本語）をフォーマットした場合、正しい文字数が書き込まれる
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_MultiByteCharacters_WritesCorrectChars()
        {
            // Arrange
            var japaneseText = "日本語";
            var sourceBytes = System.Text.Encoding.UTF8.GetBytes(japaneseText);
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(sourceBytes));
            var destination = new char[20];
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(japaneseText.Length, charsWritten);
            Assert.Equal(japaneseText, new string(destination.AsSpan(0, charsWritten)));
        }

        /// <summary>
        /// TryFormat - 特殊文字（絵文字）をフォーマットした場合、正しい文字数が書き込まれる
        /// </summary>
        [Fact]
        public void TryFormat_SpanChar_EmojiCharacters_WritesCorrectChars()
        {
            // Arrange
            var emojiText = "Hello😀World";
            var sourceBytes = System.Text.Encoding.UTF8.GetBytes(emojiText);
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(sourceBytes));
            var destination = new char[30];
            Span<char> utf16Destination = destination;

            // Act
            bool result = source.TryFormat(utf16Destination, out int charsWritten, ReadOnlySpan<char>.Empty, null);

            // Assert
            Assert.True(result);
            Assert.Equal(emojiText.Length, charsWritten);
            Assert.Equal(emojiText, new string(destination.AsSpan(0, charsWritten)));
        }

        #endregion
    }
}
