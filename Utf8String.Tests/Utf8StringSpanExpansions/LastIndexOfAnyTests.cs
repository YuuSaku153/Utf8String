// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using System.Text.Unicode;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.LastIndexOfAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_LastIndexOfAnyTests
    {
        #region Helper Methods

        /// <summary>
        /// Creates a 3-segment Utf8StringSequence using Utf8StringBuilder.
        /// Utf8StringBuilder を使用して 3 セグメントの Utf8StringSequence を作成します。
        /// </summary>
        private static Utf8StringSequence CreateThreeSegmentSequence(byte[] segment1, byte[] segment2, byte[] segment3)
        {
            var builder = new Utf8StringBuilder();

            builder.Append(new Utf8StringMemory(segment1));
            builder.Append(new Utf8StringMemory(segment2));
            builder.Append(new Utf8StringMemory(segment3));

            return builder.AsStringSequence();
        }

        /// <summary>
        /// 長さを指定して <see cref="SpanAdvanceToAnyHelper"/> のチャンク境界付近のデータを生成するヘルパー。
        /// 全体を <c>'a'</c> で埋めた上で、<paramref name="needleIndex"/> に <paramref name="needle"/> を配置する。
        /// </summary>
        private static byte[] CreateBoundaryTarget(int length, int needleIndex, ReadOnlySpan<byte> needle)
        {
            var data = new byte[length];
            Array.Fill(data, (byte)'a');
            needle.CopyTo(data.AsSpan(needleIndex, needle.Length));
            return data;
        }

        /// <summary>
        /// ターゲットの直後 64 バイトに <paramref name="padding"/> を敷いたバッファから、先頭 <paramref name="length"/> バイトだけを見せる <see cref="Utf8StringSpan"/> を生成するヘルパー。
        /// SIMD がターゲット末尾を超えて読み取り、パディングと誤一致しないことを確認するために使う。
        /// </summary>
        private static Utf8StringSpan CreateTargetWithPaddedTail(int length, byte padding)
        {
            var array = new byte[length + 64];
            Array.Fill(array, padding);
            for (int i = 0; i < length; i++)
            {
                array[i] = (byte)'a';
            }

            return new Utf8StringSpan(array, 0, length);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, SearchValues<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0 }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 127 }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 255 }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(Array.Empty<byte>()));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 重複する検索値の場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_DuplicateValues_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'b' は位置 1 と位置 3 に出現するため、最後の位置 3 が返る
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - すべてのバイトが一致する場合、最後の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_AllBytesMatch_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'a' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xC3 }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xE4 }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_SearchValuesByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = SearchValues.Create(new ReadOnlySpan<byte>(new byte[] { 0xF0 }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<byte> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a', (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'c', (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x', (byte)'y', (byte)'z' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が先頭（位置 0）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_SingleValueAtPosition0_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が末尾にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_SingleValueAtLastPosition_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'x' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_SingleValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 0（null バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueZero_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)0, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0 });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 127（DEL）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_Value127_DEL_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 127, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 127 });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 255（最大バイト値）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_Value255_MaxByte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 255 });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索スパンの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(Array.Empty<byte>());

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 重複する検索値の場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_DuplicateValues_ReturnsLastMatch()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'b', (byte)'b', (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'b' は位置 1 と位置 3 に出現するため、最後の位置 3 が返る
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - すべてのバイトが一致する場合、最後の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_AllBytesMatch_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'a', (byte)'a', (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'a' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 大きな入力（1000+ バイト）の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_LargeInput_1000Bytes_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[1500];
            Array.Fill(input, (byte)'a');
            input[500] = (byte)'x';
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(500, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 1）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index1_ReturnsOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'x', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が境界直後（インデックス 2）にある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ValueImmediatelyAfterBoundary_Index2_ReturnsTwo()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'x', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { (byte)'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_TwoByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 2 バイト UTF-8 文字：C3 A9 (é)
            var input = new byte[] { (byte)'a', (byte)'b', 0xC3, 0xA9, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xC3 });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 3 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_ThreeByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 3 バイト UTF-8 文字：E4 B8 AD (中)
            var input = new byte[] { (byte)'a', 0xE4, 0xB8, 0xAD, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xE4 });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト UTF-8 文字の境界で検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanByte_FourByteUtf8CharAtBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            // 4 バイト UTF-8 文字：F0 9F 98 80 (😀)
            var input = new byte[] { (byte)'a', 0xF0, 0x9F, 0x98, 0x80, (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<byte>(new byte[] { 0xF0 });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<char> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'b' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'a', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'c', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'x', 'y', 'z' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }


        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Japanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'う', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan でアラビア語文字（2 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Arabic_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc أ");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'أ', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"أ" = 2 バイト
            Assert.Equal(4, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、3 バイト文字がソース中に存在しない場合、1 バイト文字の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'a' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した 'あ' (3 バイト) は "xa" 中に存在しないため、'a' の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイト文字と 1 バイト文字を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'x' は "abcあいう" 中に存在せず、'あ' はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'こ', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'は', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<char>(new char[] { '界', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'م', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<char>(new char[] { 'ح', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 混合文字（ASCII、日本語、アラビア語）の境界値チェック
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم");
            var span = new Utf8StringSpan(input);
            // 各文字のバイトインデックス：A=0, あ=1, م=4
            var searchValues = new ReadOnlySpan<char>(new char[] { 'M', 'あ', 'م' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'あ' は位置 1、'م' は位置 4 に出現するため、最後の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語の境界値（文字の中間バイト位置）で検索した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_JapaneseByteBoundary_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ABC 日本語 DEF");
            var span = new Utf8StringSpan(input);
            // "本" はバイトインデックス 7（文字インデックス 5）
            var searchValues = new ReadOnlySpan<char>(new char[] { '本', 'x' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(7, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 63 バイト（Vector512 のチャンク 64 バイトより 1 少ない）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_TargetLength63NeedleAtLastIndex_Returns62()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(63, 62, new byte[] { (byte)'Z' }));
            var searchValues = new ReadOnlySpan<char>(new char[] { 'Z', 'Q' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(62, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さがちょうど 64 バイト（Vector512 のチャンク境界）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_TargetLength64NeedleAtLastIndex_Returns63()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, new byte[] { (byte)'Z' }));
            var searchValues = new ReadOnlySpan<char>(new char[] { 'Z', 'Q' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 65 バイト（2 つ目のチャンクの先頭を含む）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_TargetLength65NeedleAtLastIndex_Returns64()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(65, 64, new byte[] { (byte)'Z' }));
            var searchValues = new ReadOnlySpan<char>(new char[] { 'Z', 'Q' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 65 バイトのターゲットで 1 つ目のチャンクの最終バイト（64 バイト目）に一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_TargetLength65NeedleAtLastByteOfFirstChunk_Returns63()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(65, 63, new byte[] { (byte)'Z' }));
            var searchValues = new ReadOnlySpan<char>(new char[] { 'Z', 'Q' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：64 バイト目（1 つ目のチャンクの最終バイト）から始まりチャンクをまたぐ 3 バイトの文字を指定した場合、開始位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ThreeByteValueStraddlingChunkBoundary_Returns63()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(66, 63, Encoding.UTF8.GetBytes("あ")));
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'ん' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 先頭バイトは 1 つ目のチャンクの最終バイト、続きの 2 バイトは 2 つ目のチャンク側にある
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット末尾が 64 バイトのチャンク境界に重なり 3 バイトの文字が途中で切れる場合、一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_ThreeByteValueTruncatedAtChunkBoundary_ReturnsMinusOne()
        {
            // Arrange
            var data = CreateBoundaryTarget(65, 63, Encoding.UTF8.GetBytes("あ").AsSpan(0, 2));
            var span = new Utf8StringSpan(data);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'あ', 'ん' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 63 番目から 'あ' の先頭 2 バイトはあるが 3 バイト目がターゲット外のため不一致
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲットの直後（パディング）にのみ検索値の先頭バイトが並んでいる場合、末尾を超えて読み取らず一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_NeedleOnlyInPaddingAfterTarget_ReturnsMinusOne()
        {
            // Arrange
            var span = CreateTargetWithPaddedTail(63, (byte)'Z');
            var searchValues = new ReadOnlySpan<char>(new char[] { 'Z', 'Q' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：1 つ目のチャンク末尾と 2 つ目のチャンク先頭の両方に一致箇所がある場合、チャンク先頭側の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_MatchAtBothSidesOfChunkBoundary_ReturnsLatestIndex()
        {
            // Arrange
            var data = CreateBoundaryTarget(66, 64, new byte[] { (byte)'Z' });
            data[60] = (byte)'Z';
            var span = new Utf8StringSpan(data);
            var searchValues = new ReadOnlySpan<char>(new char[] { 'Z', 'Q' });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 位置 60 にも位置 64 にも 'Z' があるため、最後の位置 64 が返る
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット長 56〜72 バイト・全開始位置について、1 バイトの検索値の位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanChar_TargetLengthsAroundChunkBoundary_MatchAllNeedlePositions()
        {
            // Arrange
            var needle = new byte[] { (byte)'Z' };
            var searchValues = new ReadOnlySpan<char>(new char[] { 'Z', 'Q' });

            for (int length = 56; length <= 72; length++)
            {
                for (int index = 0; index + needle.Length <= length; index++)
                {
                    var span = new Utf8StringSpan(CreateBoundaryTarget(length, index, needle));

                    // Act
                    var result = span.LastIndexOfAny(searchValues);

                    // Assert
                    // ターゲット中に検索値は 1 か所しか存在しないため、最後の位置は配置した位置と同じ
                    Assert.Equal(index, result);
                }
            }
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<Rune> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('b') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('a'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcde");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値のみが存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('c'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('x'), new Rune('y'), new Rune('z') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Utf8StringSpan_Japanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('う'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Multibyte_Utf8StringSpan_Emoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringSpan で 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Emoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの Rune と 1 バイトの Rune を指定し、3 バイトの Rune がソース中に存在しない場合、1 バイトの Rune の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ThreeByteAndOneByteRune_ThreeByteRuneAbsent_ReturnsOneByteRuneIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('a') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 先に指定した Rune('あ') (3 バイト) は "xa" 中に存在しないため、Rune('a') の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語（3 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_JapaneseAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('こ'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語（3 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_JapaneseInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "は" は 3 バイト文字、バイトインデックス 12（文字インデックス 4）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('は'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語（3 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_JapaneseAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            // "界" は 3 バイト文字、バイトインデックス 18（文字インデックス 6）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('界'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語（2 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ArabicAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('م'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - アラビア語（2 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ArabicInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا");
            var span = new Utf8StringSpan(input);
            // "ح" は 2 バイト文字、バイトインデックス 4（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('ح'), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 絵文字（4 バイト文字）の先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmojisAtStart_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 絵文字（4 バイト文字）の中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmojisInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            // "😁" は 4 バイト文字、バイトインデックス 4（文字インデックス 1）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F601), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 絵文字（4 バイト文字）の末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_EmojisAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂");
            var span = new Utf8StringSpan(input);
            // "😂" は 4 バイト文字、バイトインデックス 8（文字インデックス 2）
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 混合文字（ASCII、日本語、アラビア語、絵文字）の境界値チェック
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_MixedCharacters_BoundaryCheck()
        {
            // Arrange
            // ASCII(1 バイト) + 日本語 (3 バイト) + アラビア語 (2 バイト) + 絵文字 (4 バイト)
            var input = Encoding.UTF8.GetBytes("Aあم😀");
            var span = new Utf8StringSpan(input);
            // 各文字のバイトインデックス：A=0, あ=1, م=4, 😀=6
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('M'), new Rune('あ'), new Rune(0x1F600) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // Rune('あ') は位置 1、Rune('😀') は位置 6 に出現するため、最後の位置 6 が返る
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の絵文字を検索する場合、最後の一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_MultipleEmojis_ReturnsLastMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀😁😂😃");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune(0x1F602), new Rune(0x1F600), new Rune('x') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // Rune('😀') は位置 0、Rune('😂') は位置 8 に出現するため、最後の位置 8 が返る
            Assert.Equal(8, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 63 バイト（Vector512 のチャンク 64 バイトより 1 少ない）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_TargetLength63NeedleAtLastIndex_Returns62()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(63, 62, new byte[] { (byte)'Z' }));
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('Z'), new Rune('Q') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(62, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さがちょうど 64 バイト（Vector512 のチャンク境界）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_TargetLength64NeedleAtLastIndex_Returns63()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, new byte[] { (byte)'Z' }));
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('Z'), new Rune('Q') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 65 バイト（2 つ目のチャンクの先頭を含む）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_TargetLength65NeedleAtLastIndex_Returns64()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(65, 64, new byte[] { (byte)'Z' }));
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('Z'), new Rune('Q') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：64 バイト目（1 つ目のチャンクの最終バイト）から始まりチャンクをまたぐ 3 バイトの Rune を指定した場合、開始位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ThreeByteRuneStraddlingChunkBoundary_Returns63()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(66, 63, Encoding.UTF8.GetBytes("あ")));
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('ん') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 先頭バイトは 1 つ目のチャンクの最終バイト、続きの 2 バイトは 2 つ目のチャンク側にある
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット末尾が 64 バイトのチャンク境界に重なり 3 バイトの Rune が途中で切れる場合、一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_ThreeByteRuneTruncatedAtChunkBoundary_ReturnsMinusOne()
        {
            // Arrange
            var data = CreateBoundaryTarget(65, 63, Encoding.UTF8.GetBytes("あ").AsSpan(0, 2));
            var span = new Utf8StringSpan(data);
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('ん') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 63 番目から Rune('あ') の先頭 2 バイトはあるが 3 バイト目がターゲット外のため不一致
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲットの直後（パディング）にのみ検索値の先頭バイトが並んでいる場合、末尾を超えて読み取らず一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_NeedleOnlyInPaddingAfterTarget_ReturnsMinusOne()
        {
            // Arrange
            var span = CreateTargetWithPaddedTail(63, (byte)'Z');
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('Z'), new Rune('Q') });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット長 60〜70 バイト・全開始位置について、チャンク境界をまたぐ 3 バイトの Rune の位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_ReadOnlySpanRune_TargetLengthsAroundChunkBoundary_MatchAllNeedlePositions()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("あ");
            var searchValues = new ReadOnlySpan<Rune>(new Rune[] { new Rune('あ'), new Rune('ん') });

            for (int length = 60; length <= 70; length++)
            {
                for (int index = 0; index + needle.Length <= length; index++)
                {
                    var span = new Utf8StringSpan(CreateBoundaryTarget(length, index, needle));

                    // Act
                    var result = span.LastIndexOfAny(searchValues);

                    // Assert
                    // ターゲット中に検索値は 1 か所しか存在しないため、最後の位置は配置した位置と同じ
                    Assert.Equal(index, result);
                }
            }
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, params ReadOnlySpan<Utf8StringMemory> anyOf)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'x' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'c' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最後の出現は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：文字列長さが 1 の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchValue_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Array.Empty<byte>()) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var span = new Utf8StringSpan(input);
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }


        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が自身と同じ先頭バイトを後続に持つ場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_RepeatedFirstByteInValue_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("ll")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "hello" の 2 番目と 3 番目が 'l' だが、"ll" が一致するのは位置 2 のみ
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値の配列が空の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchList_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var anyOf = Array.Empty<Utf8StringMemory>();

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 2 つ目の検索値が見つかる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SecondSearchValueFoundLast_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("axbc");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("a")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 'a' は位置 0、'x' は位置 1。最後の出現は 1
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の検索値が見つかる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SingleSearchValue_Found()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("l")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "hello" の 'l' は位置 2 と 3 にあり、最後の出現は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 1 バイトの検索値が存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(new byte[] { (byte)'b' }) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値がターゲットより長い（部分一致では一致しない）場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("abcd")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さ 63 のターゲットの最後の位置に検索値がある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_TargetLength63NeedleAtLastIndex_Returns62()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(63, 62, needle));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Q"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(62, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さ 64 のターゲットの最後の位置に検索値がある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_TargetLength64NeedleAtLastIndex_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, needle));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Q"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さ 65 のターゲットの最後の位置に検索値がある場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_TargetLength65NeedleAtLastIndex_Returns64()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(65, 64, needle));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Q"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がチャンク境界をまたぐ場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_NeedleStraddlingChunkBoundary_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var span = new Utf8StringSpan(CreateBoundaryTarget(66, 63, needle));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "Z" が 1 つ目のチャンクの末尾（63）、"q" が 2 つ目のチャンクの先頭（64）
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値が 2 つ目のチャンクの先頭から始まる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_NeedleAtFirstByteOfSecondChunk_Returns64()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var span = new Utf8StringSpan(CreateBoundaryTarget(66, 64, needle));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がチャンク境界で切り捨てられる場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_NeedleTruncatedAtChunkBoundary_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, new byte[] { (byte)'Z' }));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Zq")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "Z" は 63 番目のチャンクの末尾にあるが "q" が続くため一致しない
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：チャンク境界で部分一致しても、その後ろに続きがない場合は前の完全一致を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_PartialMatchAtChunkBoundary_ReturnsEarlierFullMatchIndex()
        {
            // Arrange
            var data = CreateBoundaryTarget(68, 61, Encoding.UTF8.GetBytes("Zq"));
            data[65] = (byte)'Z';
            var span = new Utf8StringSpan(data);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("Zq")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 位置 65 の "Z" には "q" が続かないためスキップされ、位置 61 の完全一致が返る
            Assert.Equal(61, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がターゲットより後ろの余白にしか存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_NeedleOnlyInPaddingAfterTarget_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateTargetWithPaddedTail(63, (byte)'Z'));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Zq")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Zkm"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 'Z' はターゲット（長さ 63）より後ろの余白にしか存在しない
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：チャンク境界前後の長さで検索値の全位置を確認する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_TargetLengthsAroundChunkBoundary_MatchAllNeedlePositions()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz"))
            });

            // Act & Assert
            for (var length = 60; length <= 70; length++)
            {
                for (var index = 0; index <= length - 2; index++)
                {
                    var span = new Utf8StringSpan(CreateBoundaryTarget(length, index, needle));

                    var result = span.LastIndexOfAny(anyOf);

                    // 検索値は 1 回しか出現しないため、最後の位置は一致位置そのもの
                    Assert.Equal(index, result);
                }
            }
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索値が最初の検索値の場合、ソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchValueAsFirstValue_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("b"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // string.LastIndexOf(string.Empty) と同様に末尾で見つかった扱いになり、ソースのバイト長を返す
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索値が 2 つ目の検索値の場合、ソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchValueAsSecondValue_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabc");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("ca")),
                new Utf8StringMemory(Array.Empty<byte>())
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索値が存在しない検索値と混在する場合でも、ソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchValueWithNonMatchingValues_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz")),
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("qq"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索値が複数ある場合、ソースのバイト長を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_MultipleEmptySearchValues_ReturnsSourceLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("b"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空のソースに空の検索値を指定した場合、0 を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySourceWithEmptySearchValue_ReturnsSourceLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("a"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索値を含む検索値の組は <see cref="string.LastIndexOf(string)"/> と同様に末尾で見つかった扱いになり、返り値はバイト長（ASCII では同じ値）
        /// </summary>
        [Theory]
        [InlineData("", 0)]
        [InlineData("a", 1)]
        [InlineData("abc", 3)]
        [InlineData("あいう", 9)]
        [InlineData("😀😁", 8)]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMemoryArray_EmptySearchValue_MatchesStringLastIndexOf(string source, int expected)
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes(source));
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("zz")),
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("qq"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // string.LastIndexOf(string.Empty) は文字数、LastIndexOfAny はバイト数を返す（ASCII では一致）
            Assert.Equal(expected, result);
            Assert.Equal(Encoding.UTF8.GetByteCount(source), result);
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, Utf8SearchValues searchValues)

        /// <summary>
        /// LastIndexOfAny - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var searchValues = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(new byte[] { (byte)'a' }) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'x' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'a' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'c' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'c' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最後の出現は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：文字列長さが 1 の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory(new byte[] { (byte)'a' }));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("う")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("😀")) });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMemory[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            });

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var span = new Utf8StringSpan(input);
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("aba")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値の中で最後に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_SecondSearchValueFoundLast_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new[] { search1, search2 });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 'x' は位置 0、'a' は位置 1。最後の出現は 1
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 'l' は位置 2 と 3 にあり、最後の出現は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new[] { search });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 63 バイト（Vector512 のチャンク 64 バイトより 1 少ない）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_TargetLength63NeedleAtLastIndex_Returns62()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(63, 62, needle));
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(needle), new Utf8StringMemory(Encoding.UTF8.GetBytes("Q")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(62, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さがちょうど 64 バイト（Vector512 のチャンク境界）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_TargetLength64NeedleAtLastIndex_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, needle));
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(needle), new Utf8StringMemory(Encoding.UTF8.GetBytes("Q")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 65 バイト（2 つ目のチャンクの先頭を含む）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_TargetLength65NeedleAtLastIndex_Returns64()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(65, 64, needle));
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(needle), new Utf8StringMemory(Encoding.UTF8.GetBytes("Q")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：64 バイト目（1 つ目のチャンクの最終バイト）から始まりチャンクをまたぐ検索値が指定場合、開始位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_NeedleStraddlingChunkBoundary_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var span = new Utf8StringSpan(CreateBoundaryTarget(66, 63, needle));
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(needle), new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 先頭バイトは 1 つ目のチャンクの最終バイト、続きのバイトは 2 つ目のチャンク側にある
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット末尾が 64 バイトのチャンク境界に重なり検索値が途中で切れる場合、一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_NeedleTruncatedAtChunkBoundary_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, new byte[] { (byte)'Z' }));
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("Zq")), new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz")) });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 63 番目に 'Z' はあるが続きの 'q' がターゲット外のため不一致
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット長 60〜70 バイト・全開始位置について、チャンク境界をまたぐ 2 バイトの検索値の位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValues_TargetLengthsAroundChunkBoundary_MatchAllNeedlePositions()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var anyOf = new Utf8SearchValues(new[] { new Utf8StringMemory(needle), new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz")) });

            for (int length = 60; length <= 70; length++)
            {
                for (int index = 0; index + needle.Length <= length; index++)
                {
                    var span = new Utf8StringSpan(CreateBoundaryTarget(length, index, needle));

                    // Act
                    var result = span.LastIndexOfAny(anyOf);

                    // Assert
                    // 検索値は 1 回しか出現しないため、最後の位置は一致位置そのもの
                    Assert.Equal(index, result);
                }
            }
        }

        #endregion

        #region int LastIndexOfAny(this Utf8StringSpan self, Utf8SearchValues searchValues) - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// LastIndexOfAny - 検索値が見つからない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SearchValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'x' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'c' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値のうち最後の出現位置を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultipleSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'b', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(new byte[] { (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            ));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 'b' がインデックス 1 と 4 に存在し、最後の出現は 4
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：文字列長さが 1 の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SingleCharacter_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(new byte[] { (byte)'a' })));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 日本語文字（3 バイト）が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultibyteJapanese_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいう");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("う"))));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc " = 4 バイト、"あ" = 3 バイト、"い" = 3 バイト、"う" = 3 バイト
            // "う" の開始位置は 4 + 3 + 3 = 10
            Assert.Equal(10, result);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイト絵文字が存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultibyteEmoji4Byte_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc😀def");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("😀"))));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" = 3 バイト、"😀" = 4 バイト
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値でマルチバイト文字を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_MultipleMultibyteValues_ReturnsLastOccurrence()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc あいうえお");
            var span = new Utf8StringSpan(input);
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("う")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("お"))
            ));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "あ" = 位置 4、"う" = 位置 10、"お" = 位置 16
            Assert.Equal(16, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("lll"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("o"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、3 バイトの検索値がソース中に存在しない場合、1 バイトの検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_ThreeByteValueAbsent_ReturnsOneByteValueIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xa");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("a"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "あい" (6 バイト) は "xa" 中に存在しないため、"a" の位置 1 が返る
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("ababa");
            var span = new Utf8StringSpan(input);
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Encoding.UTF8.GetBytes("aba"))));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcあいう");
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var search2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("x"));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 空の Utf8StringSpan を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 複数の検索値の中で最後に見つかるものが 2 番目の場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SecondSearchValueFoundLast_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var search2 = new Utf8StringMemory(new byte[] { (byte)'x' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search1, search2));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 'x' は位置 0、'a' は位置 1。最後の出現は 1
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 単一の文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'l' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 'l' は位置 2 と 3 にあり、最後の出現は 3
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値として単一バイト文字列で一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'b' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 部分一致ではなく完全一致を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_PartialMatchNotMatched_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var search = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' });
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(search));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 63 バイト（Vector512 のチャンク 64 バイトより 1 少ない）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_TargetLength63NeedleAtLastIndex_Returns62()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(63, 62, needle));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Q"))
            ));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(62, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さがちょうど 64 バイト（Vector512 のチャンク境界）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_TargetLength64NeedleAtLastIndex_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, needle));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Q"))
            ));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 65 バイト（2 つ目のチャンクの先頭を含む）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_TargetLength65NeedleAtLastIndex_Returns64()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(65, 64, needle));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Q"))
            ));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：64 バイト目（1 つ目のチャンクの最終バイト）から始まりチャンクをまたぐ検索値が指定場合、開始位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_NeedleStraddlingChunkBoundary_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var span = new Utf8StringSpan(CreateBoundaryTarget(66, 63, needle));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz"))
            ));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 先頭バイトは 1 つ目のチャンクの最終バイト、続きのバイトは 2 つ目のチャンク側にある
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット末尾が 64 バイトのチャンク境界に重なり検索値が途中で切れる場合、一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_NeedleTruncatedAtChunkBoundary_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, new byte[] { (byte)'Z' }));
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Zq")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz"))
            ));

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            // 63 番目に 'Z' はあるが続きの 'q' がターゲット外のため不一致
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット長 60〜70 バイト・全開始位置について、チャンク境界をまたぐ 2 バイトの検索値の位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8SearchValuesFromMultiSpan_TargetLengthsAroundChunkBoundary_MatchAllNeedlePositions()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var anyOf = new Utf8SearchValues(new Utf8StringMultiSpan(
                new Utf8StringMemory(needle),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Qz"))
            ));

            for (int length = 60; length <= 70; length++)
            {
                for (int index = 0; index + needle.Length <= length; index++)
                {
                    var span = new Utf8StringSpan(CreateBoundaryTarget(length, index, needle));

                    // Act
                    var result = span.LastIndexOfAny(anyOf);

                    // Assert
                    // 検索値は 1 回しか出現しないため、最後の位置は一致位置そのもの
                    Assert.Equal(index, result);
                }
            }
        }

        #endregion

        #region int LastIndexOfAny(in this Utf8StringSpan source, Utf8StringMultiSpan searchValues)

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が末尾にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueAtEndOnly_ReturnsLastIndex()
        {
            // Arrange
            var span = ToSpan("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("de"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が先頭にのみ存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueAtStartOnly_ReturnsZero()
        {
            // Arrange
            var span = ToSpan("abcdef");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("xy"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が中央に存在する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("xxabcyy");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("qrs"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：単一の検索値が複数回出現する場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MultipleOccurrences_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("abcabcabc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "abc" は 0, 3, 6 に出現し、最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数の検索値のうち最も後ろの出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MultipleSearchValues_ReturnsLastPositionAcrossValues()
        {
            // Arrange
            var span = ToSpan("zzabzzcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("cd"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "ab" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：検索値が 1 つだけの場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SingleSearchValue_Found()
        {
            // Arrange
            var span = ToSpan("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ll"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：複数バイトの UTF-8 文字列を検索する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MultiByteUtf8String_Found()
        {
            // Arrange
            var span = ToSpan("Hello 世界");
            var searchValues = new Utf8StringMultiSpan(ToSpan("世界"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "Hello " は 6 バイト
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：4 バイトの絵文字を含む検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_FourByteEmoji_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("😀😁🐰😂😃");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😁"), ToSpan("😂😃"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "😁" = 位置 4、"😂😃" = 位置 12 のうち最後は 12
            Assert.Equal(12, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：ASCII と複数バイト文字が混在する検索値で最後の出現を返す場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MixedAsciiAndMultiByte_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("ab😀cd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("😀"), ToSpan("cd"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "😀" = 位置 2、"cd" = 位置 6 のうち最後は 6
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一の検索値を重複指定した場合に最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_DuplicateSearchValues_ReturnsLastOccurrence()
        {
            // Arrange
            var span = ToSpan("abab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan("ab"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：上限の 16 個の検索値を指定し最後の検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SixteenSearchValues_LastValueFound_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("hello Gx");
            var searchValues = new Utf8StringMultiSpan(
                ToSpan("0x"), ToSpan("1x"), ToSpan("2x"), ToSpan("3x"),
                ToSpan("4x"), ToSpan("5x"), ToSpan("6x"), ToSpan("7x"),
                ToSpan("8x"), ToSpan("Ax"), ToSpan("Bx"), ToSpan("Cx"),
                ToSpan("Dx"), ToSpan("Ex"), ToSpan("Fx"), ToSpan("Gx"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(6, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：同一位置に一致する長さの異なる検索値を指定した場合に位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_OverlappingValuesAtSamePosition_ReturnsPosition()
        {
            // Arrange
            var span = ToSpan("abcd");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"), ToSpan("abcd"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：先頭バイトが同一で長さが異なる検索値のうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SameStartByteShorterValueMatches_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("aXbaXc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は "abc" には一致しないが "a" には一致する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも存在しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("x"), ToSpan("y"), ToSpan("z"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：空のスパンを検索対象にした場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"), ToSpan("b"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値が 1 つも設定されていない（default）場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_EmptySearchValues_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = default(Utf8StringMultiSpan);

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：検索値の先頭バイトが一致しても後続が一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_StartByteMatchesButRemainderDiffers_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("aXb");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：すべての検索値がソースより長い場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_AllSearchValuesLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("ab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcd"), ToSpan("abef"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 否定系：単一バイトのソースで一致しない場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SingleByteNoMatch_ReturnsMinusOne()
        {
            // Arrange
            var span = ToSpan("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("b"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：単一バイトのソースと検索値が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SingleByteSourceAndValue_ReturnsZero()
        {
            // Arrange
            var span = ToSpan("a");
            var searchValues = new Utf8StringMultiSpan(ToSpan("a"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースの最終バイトが一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MatchAtLastByteOfSource_ReturnsCorrectIndex()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("c"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ソースと検索値が完全に一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SourceEqualsSearchValue_ReturnsZero()
        {
            // Arrange
            var span = ToSpan("abc");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾に先頭バイトだけが残って後続バイトが不足する場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_StartByteAtEndWithInsufficientRemainingBytes_ReturnsEarlierMatch()
        {
            // Arrange
            var span = ToSpan("abca");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 位置 3 の "a" は残り 1 バイトで "abc" に一致しないため、位置 0 を返す
            Assert.Equal(0, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：末尾が検索値の部分一致の場合、前方の完全一致を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_PartialMatchAtEnd_ReturnsEarlierFullMatch()
        {
            // Arrange
            var span = ToSpan("xxabcab");
            var searchValues = new Utf8StringMultiSpan(ToSpan("abc"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値の長さ上限（255 バイト）が一致する場合
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MaxSearchValueLength255Bytes_Found()
        {
            // Arrange
            var searchValue = new string('a', 255);
            var span = ToSpan("z" + searchValue);
            var searchValues = new Utf8StringMultiSpan(ToSpan(searchValue));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：空の検索値を指定した場合、検索値の構築時に ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_EmptySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var span = ToSpan("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            // Utf8StringMultiSpan は空のスパンを保持できないため、LastIndexOfAny に渡す検索値の生成時点で拒否される
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(string.Empty));
                span.LastIndexOfAny(searchValues);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
            Assert.Equal("span0", exception!.ParamName);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：検索値の長さ上限（255 バイト）を超える検索値を指定した場合、ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SearchValueLongerThan255Bytes_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var span = ToSpan("abc");
            var tooLong = new string('a', 256);
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan(tooLong));
                span.LastIndexOfAny(searchValues);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
            Assert.Equal("span0", exception!.ParamName);
        }

        /// <summary>
        /// LastIndexOfAny - 異常系：複数の検索値のうち 2 番目が空の場合、ArgumentOutOfRangeException がスローされる
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_SecondSearchValueEmpty_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var span = ToSpan("abc");
            var exception = default(ArgumentOutOfRangeException);

            // Act
            try
            {
                var searchValues = new Utf8StringMultiSpan(ToSpan("ab"), ToSpan(string.Empty));
                span.LastIndexOfAny(searchValues);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
            Assert.Equal("span1", exception!.ParamName);
        }


        /// <summary>
        /// LastIndexOfAny - 正常系：長い検索値がソースに残っていない場合、後続の短い検索値の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_LongerValueCannotMatch_ShorterValueMatchesAtEnd_ReturnsShorterValueIndex()
        {
            // Arrange
            var span = ToSpan("hello");
            var searchValues = new Utf8StringMultiSpan(ToSpan("lll"), ToSpan("o"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "lll" は "hello" 中に存在しないため、末尾の "o" の位置 4 が返る
            Assert.Equal(4, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：検索値がソース中で先頭バイトを共有しながら重複して現れる場合、最後の出現位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_OverlappingValueInSource_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var span = ToSpan("ababa");
            var searchValues = new Utf8StringMultiSpan(ToSpan("aba"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "ababa" の 0 番目と 2 番目に "aba" が重複して出現するため、最後の位置 2 が返る
            Assert.Equal(2, result);
        }

        /// <summary>
        /// LastIndexOfAny - 正常系：3 バイトの検索値と 1 バイトの検索値を指定し、両方がソース中に存在する場合、最後に出現した位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_ThreeByteAndOneByteValue_BothPresent_ReturnsLastOccurrenceIndex()
        {
            // Arrange
            var span = ToSpan("abcあいう");
            var searchValues = new Utf8StringMultiSpan(ToSpan("あ"), ToSpan("x"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // "x" は "abcあいう" 中に存在せず、"あ" はバイト位置 3 に出現する
            Assert.Equal(3, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 63 バイト（Vector512 のチャンク 64 バイトより 1 少ない）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_TargetLength63NeedleAtLastIndex_Returns62()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(63, 62, needle));
            var searchValues = new Utf8StringMultiSpan(new Utf8StringSpan(needle), ToSpan("Q"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(62, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さがちょうど 64 バイト（Vector512 のチャンク境界）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_TargetLength64NeedleAtLastIndex_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, needle));
            var searchValues = new Utf8StringMultiSpan(new Utf8StringSpan(needle), ToSpan("Q"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：長さが 65 バイト（2 つ目のチャンクの先頭を含む）のターゲットの最終バイトに一致する場合、その位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_TargetLength65NeedleAtLastIndex_Returns64()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Z");
            var span = new Utf8StringSpan(CreateBoundaryTarget(65, 64, needle));
            var searchValues = new Utf8StringMultiSpan(new Utf8StringSpan(needle), ToSpan("Q"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(64, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：64 バイト目（1 つ目のチャンクの最終バイト）から始まりチャンクをまたぐ検索値が指定場合、開始位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_NeedleStraddlingChunkBoundary_Returns63()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var span = new Utf8StringSpan(CreateBoundaryTarget(66, 63, needle));
            var searchValues = new Utf8StringMultiSpan(new Utf8StringSpan(needle), ToSpan("Qz"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 先頭バイトは 1 つ目のチャンクの最終バイト、続きのバイトは 2 つ目のチャンク側にある
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット末尾が 64 バイトのチャンク境界に重なり検索値が途中で切れる場合、一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_NeedleTruncatedAtChunkBoundary_ReturnsMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(CreateBoundaryTarget(64, 63, new byte[] { (byte)'Z' }));
            var searchValues = new Utf8StringMultiSpan(ToSpan("Zq"), ToSpan("Qz"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 63 番目に 'Z' はあるが続きの 'q' がターゲット外のため不一致
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲットの直後（パディング）にのみ検索値の先頭バイトが並んでいる場合、末尾を超えて読み取らず一致しない
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_NeedleOnlyInPaddingAfterTarget_ReturnsMinusOne()
        {
            // Arrange
            var span = CreateTargetWithPaddedTail(63, (byte)'Z');
            var searchValues = new Utf8StringMultiSpan(ToSpan("Zq"), ToSpan("Qz"), ToSpan("Zkm"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：チャンク境界の前後 2 か所に検索値が現れる場合、後の位置を返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_MatchAtBothSidesOfChunkBoundary_ReturnsLatestIndex()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var data = CreateBoundaryTarget(70, 63, needle);
            needle.CopyTo(data.AsSpan(60, needle.Length));
            var span = new Utf8StringSpan(data);
            var searchValues = new Utf8StringMultiSpan(new Utf8StringSpan(needle), ToSpan("Qz"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            // 60 番目と 63 番目に出現するため、最後である 63 が返る
            Assert.Equal(63, result);
        }

        /// <summary>
        /// LastIndexOfAny - 境界値：ターゲット長 60〜70 バイト・全開始位置について、チャンク境界をまたぐ 2 バイトの検索値の位置を正しく返す
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpan_Utf8StringMultiSpan_TargetLengthsAroundChunkBoundary_MatchAllNeedlePositions()
        {
            // Arrange
            var needle = Encoding.UTF8.GetBytes("Zq");
            var searchValues = new Utf8StringMultiSpan(new Utf8StringSpan(needle), ToSpan("Qz"));

            for (int length = 60; length <= 70; length++)
            {
                for (int index = 0; index + needle.Length <= length; index++)
                {
                    var span = new Utf8StringSpan(CreateBoundaryTarget(length, index, needle));

                    // Act
                    var result = span.LastIndexOfAny(searchValues);

                    // Assert
                    Assert.Equal(index, result);
                }
            }
        }

        /// <summary>
        /// 文字列から UTF-8 の <see cref="Utf8StringSpan"/> を生成するヘルパー
        /// </summary>
        private static Utf8StringSpan ToSpan(string value)
        {
            return new Utf8StringSpan(Encoding.UTF8.GetBytes(value));
        }

        #endregion

        #region 1つ目の検索値がターゲットより長くても2つ目がマッチする

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索文字がターゲットより長くても2つ目の検索文字がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("あ", 0)]
        public void LastIndexOfAny_ReadOnlySpanChar_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var anyOf = new char[] { 'あ', 'x' };

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索ルーヌがターゲットより長くても2つ目の検索ルーヌがマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("あ", 0)]
        public void LastIndexOfAny_ReadOnlySpanRune_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var anyOf = new Rune[] { new Rune('あ'), new Rune('x') };

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - 1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("abcdefgh", 0)]
        public void LastIndexOfAny_ReadOnlySpanUtf8StringMemory_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var anyOf = new ReadOnlySpan<Utf8StringMemory>(new[] {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            });

            // Act
            var result = span.LastIndexOfAny(anyOf);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8SearchValuesで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("abcdefgh", 0)]
        public void LastIndexOfAny_Utf8SearchValues_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var searchValues = new Utf8SearchValues([
                new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefgh")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("x"))
            ]);

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// LastIndexOfAny - Utf8StringMultiSpanで1つ目の検索値がターゲットより長くても2つ目の検索値がマッチすること
        /// </summary>
        [Theory]
        [InlineData("x", 0)]
        [InlineData("qx", 1)]
        [InlineData("xy", 0)]
        [InlineData("abcdefgh", 0)]
        public void LastIndexOfAny_Utf8StringMultiSpan_FirstValueLongerThanTarget_SecondValueMatches(string source, int expected)
        {
            // Arrange
            var span = ToSpan(source);
            var searchValues = new Utf8StringMultiSpan(ToSpan("abcdefgh"), ToSpan("x"));

            // Act
            var result = span.LastIndexOfAny(searchValues);

            // Assert
            Assert.Equal(expected, result);
        }

        #endregion

    }
}
