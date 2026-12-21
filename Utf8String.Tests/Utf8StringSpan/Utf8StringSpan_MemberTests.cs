// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpan 構造体のインデクサ・変換・コピー・UTF-8 検証・暗黙的変換演算子の単体テスト
    /// </summary>
    public class Utf8StringSpan_MemberTests
    {
        #region this[int index]

        /// <summary>
        /// インデクサ - 有効なインデックスを指定した場合、該当するバイトを返す
        /// </summary>
        [Theory]
        [InlineData(0, (byte)0x48)]
        [InlineData(1, (byte)0x69)]
        [InlineData(2, (byte)0x21)]
        public void Item_ValidIndex_ReturnsByte(int index, byte expected)
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("Hi!");

            // Act
            var actual = span[index];

            // Assert
            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// インデクサ - インデックスが負の場合、IndexOutOfRangeException をスローする
        /// </summary>
        /// <remarks>
        /// 実装は <see cref="ReadOnlySpan{T}"/> のインデクサへ直接委譲するため、
        /// ArgumentOutOfRangeException ではなく IndexOutOfRangeException になる。
        /// </remarks>
        [Fact]
        public void Item_NegativeIndex_ThrowsIndexOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                Utf8StringSpan local = Encoding.UTF8.GetBytes("abc");
                return local[-1];
            });
        }

        /// <summary>
        /// インデクサ - インデックスが長さと等しい場合、IndexOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Item_IndexEqualToLength_ThrowsIndexOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                return span[3];
            });
        }

        /// <summary>
        /// インデクサ - 空のインスタンスでは常に IndexOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Item_EmptySpan_ThrowsIndexOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                Utf8StringSpan span = Utf8StringSpan.Empty;
                return span[0];
            });
        }

        #endregion

        #region ToList()

        /// <summary>
        /// ToList - 有効なスパンを指定した場合、全バイトを含む List が返る
        /// </summary>
        [Fact]
        public void ToList_ValidSpan_ReturnsAllBytes()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSpan span = bytes;

            // Act
            List<byte> actual = span.ToList();

            // Assert
            Assert.Equal(bytes, actual);
        }

        /// <summary>
        /// ToList - 空のスパンを指定した場合、空の List が返る
        /// </summary>
        [Fact]
        public void ToList_EmptySpan_ReturnsEmptyList()
        {
            // Arrange
            Utf8StringSpan span = Utf8StringSpan.Empty;

            // Act
            List<byte> actual = span.ToList();

            // Assert
            Assert.Empty(actual);
        }

        /// <summary>
        /// ToList - 返された List はコピーであり、変更しても元のスパンに影響しない
        /// </summary>
        [Fact]
        public void ToList_ReturnsCopy_ModifyingListDoesNotAffectSource()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("abc");
            Utf8StringSpan span = bytes;

            // Act
            List<byte> actual = span.ToList();
            actual[0] = 0xFF;
            actual.Add(0x21);

            // Assert
            Assert.Equal(new byte[] { 0x61, 0x62, 0x63 }, span.ToArray());
            Assert.Equal(3, span.Length);
        }

        /// <summary>
        /// ToList - マルチバイト文字でもバイト単位で列挙される
        /// </summary>
        [Fact]
        public void ToList_MultiByteText_ReturnsBytesNotChars()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("あ"); // E3 81 82

            // Act
            List<byte> actual = span.ToList();

            // Assert
            Assert.Equal(new byte[] { 0xE3, 0x81, 0x82 }, actual);
        }

        #endregion

        #region TryCopyTo(Span<byte>)

        /// <summary>
        /// TryCopyTo - 宛先が十分なサイズの場合、true を返しコピーする
        /// </summary>
        [Fact]
        public void TryCopyTo_DestinationLargeEnough_ReturnsTrueAndCopies()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSpan span = bytes;
            var destination = new byte[10];

            // Act
            var result = span.TryCopyTo(destination);

            // Assert
            Assert.True(result);
            Assert.Equal(bytes, destination.AsSpan(0, bytes.Length).ToArray());
        }

        /// <summary>
        /// TryCopyTo - 宛先がちょうど同じサイズの場合、true を返しコピーする
        /// </summary>
        [Fact]
        public void TryCopyTo_ExactSizeDestination_ReturnsTrueAndCopies()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            Utf8StringSpan span = bytes;
            var destination = new byte[bytes.Length];

            // Act
            var result = span.TryCopyTo(destination);

            // Assert
            Assert.True(result);
            Assert.Equal(bytes, destination);
        }

        /// <summary>
        /// TryCopyTo - 宛先が小さい場合、false を返し何もコピーしない
        /// </summary>
        [Fact]
        public void TryCopyTo_DestinationTooSmall_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("Hello");
            var destination = new byte[4];

            // Act
            var result = span.TryCopyTo(destination);

            // Assert
            Assert.False(result);
            Assert.True(destination.All(b => b == 0));
        }

        /// <summary>
        /// TryCopyTo - 空のソースの場合、常に true を返す
        /// </summary>
        [Fact]
        public void TryCopyTo_EmptySource_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan span = Utf8StringSpan.Empty;
            var destination = new byte[0];

            // Act
            var result = span.TryCopyTo(destination);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region CopyTo(Span<byte>) - 異常系

        /// <summary>
        /// CopyTo - 宛先がソースより小さい場合、ArgumentException をスローする
        /// </summary>
        [Fact]
        public void CopyTo_DestinationTooSmall_ThrowsArgumentException()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("Hello");
                var destination = new byte[4];
                span.CopyTo(destination);
                return 0;
            });
        }

        #endregion

        #region Slice - 異常系

        /// <summary>
        /// Slice(start) - 開始位置が長さを超える場合、ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_IntStart_StartGreaterThanLength_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                span.Slice(4);
            });
        }

        /// <summary>
        /// Slice(start) - 開始位置が負の場合、ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_IntStart_NegativeStart_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                span.Slice(-1);
            });
        }

        /// <summary>
        /// Slice(start, length) - 開始位置と長さの合計が長さを超える場合、ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_RangeExceedsLength_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                span.Slice(2, 5);
            });
        }

        /// <summary>
        /// Slice(start, length) - 長さが負の場合、ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_NegativeLength_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");
                span.Slice(0, -1);
            });
        }

        /// <summary>
        /// Slice(start, length) - 長さがゼロの場合、空のスパンを返す
        /// </summary>
        [Fact]
        public void Slice_IntStartAndLength_ZeroLength_ReturnsEmptySpan()
        {
            // Arrange
            Utf8StringSpan span = Encoding.UTF8.GetBytes("abc");

            // Act
            Utf8StringSpan actual = span.Slice(1, 0);

            // Assert
            Assert.True(actual.IsEmpty);
            Assert.Equal(0, actual.Length);
        }

        #endregion

        #region IsUtf8Valid() - 追加クラス

        /// <summary>
        /// IsUtf8Valid - 末尾で切り詰められた 2 バイトシーケンスは不正
        /// </summary>
        [Fact]
        public void IsUtf8Valid_TruncatedTwoByteSequence_ReturnsFalse()
        {
            // Arrange - 0xC3 は 2 バイトシーケンスの先頭だが後続バイトが無い
            Utf8StringSpan span = new byte[] { 0x41, 0xC3 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 末尾で切り詰められた 3 バイトシーケンスは不正
        /// </summary>
        [Fact]
        public void IsUtf8Valid_TruncatedThreeByteSequence_ReturnsFalse()
        {
            // Arrange - 'あ' (E3 81 82) の先頭 2 バイト
            Utf8StringSpan span = new byte[] { 0xE3, 0x81 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 末尾で切り詰められた 4 バイトシーケンスは不正
        /// </summary>
        [Fact]
        public void IsUtf8Valid_TruncatedFourByteSequence_ReturnsFalse()
        {
            // Arrange - 絵文字 (F0 9F 98 80) の先頭 3 バイト
            Utf8StringSpan span = new byte[] { 0xF0, 0x9F, 0x98 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 単独の後続バイト (0x80-0xBF) は不正
        /// </summary>
        [Fact]
        public void IsUtf8Valid_LoneContinuationByte_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan span = new byte[] { 0x41, 0x80, 0x42 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 不正な先頭バイト (0xF5-0xFF) は不正
        /// </summary>
        [Theory]
        [InlineData(0xF5)]
        [InlineData(0xF8)]
        [InlineData(0xFE)]
        [InlineData(0xFF)]
        public void IsUtf8Valid_InvalidLeadByte_ReturnsFalse(byte leadByte)
        {
            // Arrange
            Utf8StringSpan span = new byte[] { 0x41, leadByte, 0x42 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - オーバーロングエンコーディングは不正
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OverlongEncoding_ReturnsFalse()
        {
            // Arrange - U+0000 を 2 バイトで表現した C0 80
            Utf8StringSpan span = new byte[] { 0xC0, 0x80 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - サロゲート領域のエンコーディングは不正
        /// </summary>
        [Fact]
        public void IsUtf8Valid_SurrogateEncoding_ReturnsFalse()
        {
            // Arrange - U+D800 を UTF-8 で表現した ED A0 80
            Utf8StringSpan span = new byte[] { 0xED, 0xA0, 0x80 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - Unicode の最大コードポイント U+10FFFF は有効
        /// </summary>
        [Fact]
        public void IsUtf8Valid_MaxCodePoint_ReturnsTrue()
        {
            // Arrange - U+10FFFF は F4 8F BF BF
            Utf8StringSpan span = new byte[] { 0xF4, 0x8F, 0xBF, 0xBF };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 最大コードポイントを超える値は不正
        /// </summary>
        [Fact]
        public void IsUtf8Valid_BeyondMaxCodePoint_ReturnsFalse()
        {
            // Arrange - U+110000 は F5 80 80 80
            Utf8StringSpan span = new byte[] { 0xF5, 0x80, 0x80, 0x80 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 2 バイトシーケンスの境界値 U+0080 は有効
        /// </summary>
        [Fact]
        public void IsUtf8Valid_TwoByteBoundary_ReturnsTrue()
        {
            // Arrange - U+0080 は C2 80
            Utf8StringSpan span = new byte[] { 0xC2, 0x80 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 3 バイトシーケンスの境界値 U+0800 は有効
        /// </summary>
        [Fact]
        public void IsUtf8Valid_ThreeByteBoundary_ReturnsTrue()
        {
            // Arrange - U+0800 は E0 A0 80
            Utf8StringSpan span = new byte[] { 0xE0, 0xA0, 0x80 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 4 バイトシーケンスの境界値 U+10000 は有効
        /// </summary>
        [Fact]
        public void IsUtf8Valid_FourByteBoundary_ReturnsTrue()
        {
            // Arrange - U+10000 は F0 90 80 80
            Utf8StringSpan span = new byte[] { 0xF0, 0x90, 0x80, 0x80 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsUtf8Valid - 有効なテキストと不正なテキストが混在する場合 false を返す
        /// </summary>
        [Fact]
        public void IsUtf8Valid_MixedValidAndInvalid_ReturnsFalse()
        {
            // Arrange - 'A' + 不正バイト + 'あ'
            Utf8StringSpan span = new byte[] { 0x41, 0xC0, 0xE3, 0x81, 0x82 };

            // Act
            var actual = span.IsUtf8Valid();

            // Assert
            Assert.False(actual);
        }

        #endregion

        #region 暗黙的変換演算子

        /// <summary>
        /// 暗黙的変換 - ReadOnlySpan&lt;byte&gt; から Utf8StringSpan へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_ReadOnlySpanByte_ReturnsUtf8StringSpan()
        {
            // Arrange
            ReadOnlySpan<byte> source = new byte[] { 0x41, 0x42 };

            // Act
            Utf8StringSpan actual = source;

            // Assert
            Assert.Equal(2, actual.Length);
            Assert.Equal("AB", actual.ToString());
        }

        /// <summary>
        /// 暗黙的変換 - Span&lt;byte&gt; から Utf8StringSpan へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_SpanByte_ReturnsUtf8StringSpan()
        {
            // Arrange
            var source = new byte[] { 0x41, 0x42 };
            Span<byte> span = source.AsSpan();

            // Act
            Utf8StringSpan actual = span;

            // Assert
            Assert.Equal(source, actual.ToArray());
        }

        /// <summary>
        /// 暗黙的変換 - ReadOnlyMemory&lt;byte&gt; から Utf8StringSpan へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_ReadOnlyMemoryByte_ReturnsUtf8StringSpan()
        {
            // Arrange
            ReadOnlyMemory<byte> source = new byte[] { 0x41, 0x42 };

            // Act
            Utf8StringSpan actual = source;

            // Assert
            Assert.Equal(2, actual.Length);
            Assert.Equal("AB", actual.ToString());
        }

        /// <summary>
        /// 暗黙的変換 - Memory&lt;byte&gt; から Utf8StringSpan へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_MemoryByte_ReturnsUtf8StringSpan()
        {
            // Arrange
            Memory<byte> source = new byte[] { 0x41, 0x42 };

            // Act
            Utf8StringSpan actual = source;

            // Assert
            Assert.Equal("AB", actual.ToString());
        }

        /// <summary>
        /// 暗黙的変換 - byte[] から Utf8StringSpan へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_ByteArray_ReturnsUtf8StringSpan()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("abc");

            // Act
            Utf8StringSpan actual = source;

            // Assert
            Assert.Equal(3, actual.Length);
            Assert.Equal(source, actual.ToArray());
        }

        /// <summary>
        /// 暗黙的変換 - null の byte[] から空の Utf8StringSpan へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_NullByteArray_ReturnsEmptySpan()
        {
            // Arrange
            byte[]? source = null;

            // Act
            Utf8StringSpan actual = source!;

            // Assert
            Assert.True(actual.IsEmpty);
            Assert.Equal(0, actual.Length);
        }

        /// <summary>
        /// 暗黙的変換 - Utf8StringMemory から Utf8StringSpan へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_Utf8StringMemory_ReturnsUtf8StringSpan()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            Utf8StringSpan actual = source;

            // Assert
            Assert.Equal("abc", actual.ToString());
        }

        /// <summary>
        /// 暗黙的変換 - Utf8StringSpan から ReadOnlySpan&lt;byte&gt; へ変換できる
        /// </summary>
        [Fact]
        public void ImplicitOperator_ToReadOnlySpanByte_ReturnsSourceBytes()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("abc");
            Utf8StringSpan span = bytes;

            // Act
            ReadOnlySpan<byte> actual = span;

            // Assert
            Assert.Equal(bytes, actual.ToArray());
        }

        #endregion
    }
}
