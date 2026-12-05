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
    /// Utf8StringSpan 構造体の単体テスト
    /// </summary>
    public class Utf8StringSpanTests
    {
        #region Utf8StringSpan(ReadOnlySpan<byte> span)

        /// <summary>
        /// コンストラクタ - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySpan_EmptySpan_InitializesEmpty()
        {
            // Arrange
            Span<byte> span = default;

            // Act
            var result = new Utf8StringSpan(span);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// コンストラクタ - 有効な UTF-8 スパンを指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySpan_ValidUtf8Span_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            Span<byte> span = bytes;

            // Act
            var result = new Utf8StringSpan(span);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(bytes));
        }

        #endregion

        #region Utf8StringSpan(Utf8StringMemory memory)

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
            var result = new Utf8StringSpan(memory);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(bytes));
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
            var result = new Utf8StringSpan(memory);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region Utf8StringSpan(ReadOnlyMemory<byte> memory)

        /// <summary>
        /// コンストラクタ - 空の ReadOnlyMemory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlyMemory_EmptyMemory_InitializesEmpty()
        {
            // Arrange
            var memory = new ReadOnlyMemory<byte>(Array.Empty<byte>());

            // Act
            var result = new Utf8StringSpan(memory);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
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
            var result = new Utf8StringSpan(memory);

            // Assert
            Assert.Equal(4, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(bytes));
        }

        #endregion

        #region Utf8StringSpan(Memory<byte> memory)

        /// <summary>
        /// コンストラクタ - 空の Memory から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Memory_EmptyMemory_InitializesEmpty()
        {
            // Arrange
            var memory = new Memory<byte>(Array.Empty<byte>());

            // Act
            var result = new Utf8StringSpan(memory);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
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
            var result = new Utf8StringSpan(memory);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        #endregion

        #region Utf8StringSpan(ref readonly byte reference)

        /// <summary>
        /// コンストラクタ - 単一バイトの参照から初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteReference_SingleByte_InitializesCorrectly()
        {
            // Arrange
            byte b = (byte)'A';

            // Act
            var result = new Utf8StringSpan(ref b);

            // Assert
            Assert.Equal(1, result.Length);
            Assert.Equal((byte)'A', result.AsSpan()[0]);
        }

        #endregion

        #region Utf8StringSpan(byte[]? array)

        /// <summary>
        /// コンストラクタ - null 配列を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_NullArray_InitializesEmpty()
        {
            // Arrange
            byte[]? array = null;

            // Act
            var result = new Utf8StringSpan(array);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// コンストラクタ - 空の配列を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_EmptyArray_InitializesEmpty()
        {
            // Arrange
            var array = Array.Empty<byte>();

            // Act
            var result = new Utf8StringSpan(array);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// コンストラクタ - 有効な配列を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_ValidArray_InitializesCorrectly()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello");

            // Act
            var result = new Utf8StringSpan(array);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(array));
        }

        #endregion

        #region Utf8StringSpan(void* pointer, int length)

        /// <summary>
        /// コンストラクタ - ポインタと長さから初期化した場合
        /// </summary>
        [Fact]
        public unsafe void Ctor_PointerAndLength_ValidPointer_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Test");
            fixed (byte* ptr = bytes)
            {
                // Act
                var result = new Utf8StringSpan(ptr, bytes.Length);

                // Assert
                Assert.Equal(4, result.Length);
                Assert.True(result.AsSpan().SequenceEqual(bytes));
            }
        }

        #endregion

        #region Utf8StringSpan(byte[]? array, int start, int length)

        /// <summary>
        /// コンストラクタ - 部分範囲を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_StartAndLength_ValidRange_InitializesCorrectly()
        {
            // Arrange
            var array = Encoding.UTF8.GetBytes("Hello World");

            // Act
            var result = new Utf8StringSpan(array, 6, 5);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("World")));
        }

        /// <summary>
        /// コンストラクタ - null 配列で start=0, length=0 を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ByteArray_NullArray_ZeroRange_InitializesEmpty()
        {
            // Arrange
            byte[]? array = null;

            // Act
            var result = new Utf8StringSpan(array, 0, 0);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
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
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSpan(array, 10, 5));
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
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSpan(array, 3, 10));
        }

        #endregion

        #region AsSpan()

        /// <summary>
        /// AsSpan - 正常に ReadOnlySpan を返す
        /// </summary>
        [Fact]
        public void AsSpan_ValidSpan_ReturnsReadOnlySpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.AsSpan();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.SequenceEqual(bytes));
        }

        #endregion

        #region Length property

        /// <summary>
        /// Length プロパティ - 空のスパンで 0 を返す
        /// </summary>
        [Fact]
        public void Length_Property_EmptySpan_ReturnsZero()
        {
            // Arrange
            var span = new Utf8StringSpan(default(ReadOnlySpan<byte>));

            // Act
            var result = span.Length;

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Length プロパティ - 有効なスパンで正しい長さを返す
        /// </summary>
        [Fact]
        public void Length_Property_ValidSpan_ReturnsCorrectLength()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("World");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.Length;

            // Assert
            Assert.Equal(5, result);
        }

        #endregion

        #region IsEmpty property

        /// <summary>
        /// IsEmpty プロパティ - 空のスパンで true を返す
        /// </summary>
        [Fact]
        public void IsEmpty_Property_EmptySpan_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(default(ReadOnlySpan<byte>));

            // Act
            var result = span.IsEmpty;

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsEmpty プロパティ - 有効なスパンで false を返す
        /// </summary>
        [Fact]
        public void IsEmpty_Property_ValidSpan_ReturnsFalse()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.IsEmpty;

            // Assert
            Assert.False(result);
        }

        #endregion

        #region ToArray()

        /// <summary>
        /// ToArray - 空のスパンで空配列を返す
        /// </summary>
        [Fact]
        public void ToArray_EmptySpan_ReturnsEmptyArray()
        {
            // Arrange
            var span = new Utf8StringSpan(default(ReadOnlySpan<byte>));

            // Act
            var result = span.ToArray();

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// ToArray - 有効なスパンで正しい配列を返す
        /// </summary>
        [Fact]
        public void ToArray_ValidSpan_ReturnsCorrectArray()
        {
            // Arrange
            var original = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(original);

            // Act
            var result = span.ToArray();

            // Assert
            Assert.Equal(original.Length, result.Length);
            Assert.True(result.SequenceEqual(original));
        }

        /// <summary>
        /// ToArray - 元のスパンとは独立したコピーを返す
        /// </summary>
        [Fact]
        public void ToArray_ValidSpan_ReturnsCopy_NotReference()
        {
            // Arrange
            var original = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(original);

            // Act
            var result = span.ToArray();
            result[0] = 99;

            // Assert
            Assert.NotEqual(original[0], result[0]);
        }

        #endregion

        #region ToMemory()

        /// <summary>
        /// ToMemory - Utf8StringMemory を返す
        /// </summary>
        [Fact]
        public void ToMemory_ValidSpan_ReturnsUtf8StringMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.ToMemory();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        /// <summary>
        /// ToMemory - 空のスパンで空のメモリを返す
        /// </summary>
        [Fact]
        public void ToMemory_EmptySpan_ReturnsEmptyMemory()
        {
            // Arrange
            var span = new Utf8StringSpan(default(ReadOnlySpan<byte>));

            // Act
            var result = span.ToMemory();

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region ToStringMemory()

        /// <summary>
        /// ToStringMemory - Utf8StringMemory を返す
        /// </summary>
        [Fact]
        public void ToStringMemory_ValidSpan_ReturnsUtf8StringMemory()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("World");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.ToStringMemory();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.Equals(bytes));
        }

        #endregion

        #region Slice(int start)

        /// <summary>
        /// Slice - 指定した位置からスライスする
        /// </summary>
        [Fact]
        public void Slice_IntStart_ValidStart_ReturnsSlicedSpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.Slice(6);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("World")));
        }

        /// <summary>
        /// Slice - 0 を指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStart_StartZero_ReturnsOriginalSpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.Slice(0);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(bytes));
        }

        /// <summary>
        /// Slice - 長さと同じ値を指定した場合
        /// </summary>
        [Fact]
        public void Slice_IntStart_StartEqualToLength_ReturnsEmptySpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.Slice(5);

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        #endregion

        #region Slice(int start, int length)

        /// <summary>
        /// Slice - 指定した範囲をスライスする
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_ValidRange_ReturnsSlicedSpan()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.Slice(6, 5);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("World")));
        }

        /// <summary>
        /// Slice - 先頭から指定した長さをスライスする
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_StartZero_ReturnsPrefix()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.Slice(0, 3);

            // Assert
            Assert.Equal(3, result.Length);
            Assert.True(result.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("Hel")));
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
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// IsUtf8Valid - 空のスパンで true を返す
        /// </summary>
        [Fact]
        public void IsUtf8Valid_EmptySpan_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(default(ReadOnlySpan<byte>));

            // Act
            var result = span.IsUtf8Valid();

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
            var span = new Utf8StringSpan(invalidBytes);

            // Act
            var result = span.IsUtf8Valid();

            // Assert
            Assert.False(result);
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
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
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
        /// CopyTo - 空のスパンをコピーする
        /// </summary>
        [Fact]
        public void CopyTo_SpanDestination_EmptySource_CopiesNothing()
        {
            // Arrange
            var source = new Utf8StringSpan(default(ReadOnlySpan<byte>));
            var destination = new byte[10];

            // Act
            source.CopyTo(destination);

            // Assert
            Assert.All(destination, b => Assert.Equal(0, b));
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
            var result = Utf8StringSpan.Empty;

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion

        #region GetPinnableReference()

        /// <summary>
        /// GetPinnableReference - 有効な参照を返す
        /// </summary>
        [Fact]
        public void GetPinnableReference_ValidSpan_ReturnsReference()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var result = span.GetPinnableReference();

            // Assert
            Assert.Equal((byte)'H', result);
        }

        #endregion
    }
}
