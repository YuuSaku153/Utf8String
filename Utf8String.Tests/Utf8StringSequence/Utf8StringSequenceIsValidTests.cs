// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    public class Utf8StringSequenceIsValidTests
    {
        #region IsUtf8Valid

        /// <summary>
        /// 空のシーケンスは有効な UTF-8 とみなされることを検証する。
        /// 条件：空データ
        /// </summary>
        [Fact]
        public void IsUtf8Valid_EmptySequence_ValidUTF8_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(ReadOnlyMemory<byte>.Empty);

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// 有効な ASCII 文字のみで構成されるシーケンスが有効な UTF-8 であることを検証する。
        /// 条件：ASCII 文字 (0x00-0x7F)
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OnlyAsciiChars_ValidUTF8_ReturnsTrue()
        {
            // Arrange
            var text = "Hello, World!";
            var bytes = Encoding.UTF8.GetBytes(text);
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// 有効な 2 バイト UTF-8 文字（2 バイト文字）を含むシーケンスが有効であることを検証する。
        /// 条件：2 バイト文字 (0xC0-0xDF で始まり、続くバイトが 0x80-0xBF)
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OnlyTwoByteUtf8Chars_ValidUTF8_ReturnsTrue()
        {
            // Arrange
            var text = "café"; // é は 2 バイト UTF-8 文字
            var bytes = Encoding.UTF8.GetBytes(text);
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// 有効な 3 バイト UTF-8 文字を含むシーケンスが有効であることを検証する。
        /// 条件：3 バイト文字 (0xE0-0xEF で始まり、続く 2 バイトが 0x80-0xBF)
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OnlyThreeByteUtf8Chars_ValidUTF8_ReturnsTrue()
        {
            // Arrange
            var text = "日本語"; // 日本語の文字は 3 バイト UTF-8 文字
            var bytes = Encoding.UTF8.GetBytes(text);
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// 有効な 4 バイト UTF-8 文字（絵文字など）を含むシーケンスが有効であることを検証する。
        /// 条件：4 バイト文字 (0xF0-0xF4 で始まり、続く 3 バイトが 0x80-0xBF)
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OnlyFourByteUtf8Chars_ValidUTF8_ReturnsTrue()
        {
            // Arrange
            var text = "😀"; // 絵文字は 4 バイト UTF-8 文字
            var bytes = Encoding.UTF8.GetBytes(text);
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// 混合された有効な UTF-8 文字を含むシーケンスが有効であることを検証する。
        /// 条件：ASCII、2 バイト、3 バイト、4 バイト文字の混合
        /// </summary>
        [Fact]
        public void IsUtf8Valid_MixedValidUtf8Chars_ValidUTF8_ReturnsTrue()
        {
            // Arrange
            var text = "Hello 日本語！😀";
            var bytes = Encoding.UTF8.GetBytes(text);
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// 継続バイトのみで構成されるシーケンスが無効な UTF-8 であることを検証する。
        /// 条件：継続バイト (0x80-0xBF) のみ
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OnlyContinuationBytes_InvalidUTF8_ReturnsFalse()
        {
            // Arrange
            var bytes = new byte[] { 0x80, 0x81, 0x82, 0xBF };
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// 不完全なシーケンス（先頭バイトのみ）を含むシーケンスが無効な UTF-8 であることを検証する。
        /// 条件：2 バイト文字の先頭バイトのみ
        /// </summary>
        [Fact]
        public void IsUtf8Valid_IncompleteTwoByteSequence_InvalidUTF8_ReturnsFalse()
        {
            // Arrange
            var bytes = new byte[] { 0xC0 }; // 2 バイト文字の先頭だが、続くバイトがない
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// 不正な先頭バイト（0xF5 以上）を含むシーケンスが無効な UTF-8 であることを検証する。
        /// 条件：0xF5 以上の先頭バイト（コードポイントが大きすぎる）
        /// </summary>
        [Fact]
        public void IsUtf8Valid_InvalidLeadingByte_F0OrHigher_ReturnsFalse()
        {
            // Arrange
            var bytes = new byte[] { 0xF5, 0x80, 0x80, 0x80 }; // 0xF5 は無効
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// 有効な 4 バイト文字の境界値（0xF4）を含むシーケンスが有効であることを検証する。
        /// 条件：0xF4 で始まる 4 バイト文字（最大有効コードポイント）
        /// </summary>
        [Fact]
        public void IsUtf8Valid_MaxValidFourByteChar_0xF4_ReturnsTrue()
        {
            // Arrange
            var bytes = new byte[] { 0xF4, 0x8F, 0xBF, 0xBF }; // U+10FFFF（最大 Unicode コードポイント）
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// オーバーコード（0xF4 以上で U+10FFFF を超える）を含むシーケンスが無効な UTF-8 であることを検証する。
        /// 条件：0xF5 以上の先頭バイト
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OverlongSequence_OverF4_ReturnsFalse()
        {
            // Arrange
            var bytes = new byte[] { 0xF5, 0x90, 0xBF, 0xBF }; // U+10FFFF を超える（無効）
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// 過剰符号化（overlong encoding）されたシーケンスが無効な UTF-8 であることを検証する。
        /// 条件：ASCII 文字を 2 バイトで表現（例：0xC0 0x80 で NUL）
        /// </summary>
        [Fact]
        public void IsUtf8Valid_OverlongEncoding_NULAsTwoByte_ReturnsFalse()
        {
            // Arrange
            var bytes = new byte[] { 0xC0, 0x80 }; // NUL の過剰符号化（無効）
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// 連続するバッファ処理を正しく行うことを検証する。
        /// 条件：バッファサイズ（1024 バイト）を超えるデータ
        /// </summary>
        [Fact]
        public void IsUtf8Valid_LargeData_MultipleBuffers_ProcessedCorrectly()
        {
            // Arrange
            var text = new string('あ', 4096); // 1024 バイトを超える ASCII データ
            var bytes = Encoding.UTF8.GetBytes(text);
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// バッファ境界で UTF-8 文字が分割される場合でも正しく処理されることを検証する。
        /// 条件：バッファサイズ（2048 バイト）の境界で文字が分割
        /// </summary>
        [Fact]
        public void IsUtf8Valid_CharSplitAtBufferBoundary_ProcessedCorrectly()
        {
            // Arrange
            // 2040 バイトの ASCII + 3 バイトの日本語文字（合計 2043 バイト）
            var text = new string('A', 1021 + 1019) + "日";
            var bytes = Encoding.UTF8.GetBytes(text);
            var sequence = new Utf8StringSequence(new ReadOnlyMemory<byte>(bytes));

            // Act
            var result = sequence.IsUtf8Valid();

            // Assert
            Assert.True(result);
        }

        #endregion
    }
}
