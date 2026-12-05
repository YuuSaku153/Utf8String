// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8String 静的クラスの単体テスト
    /// </summary>
    public class Utf8StringTests
    {
        #region Utf8StringMemory Convert(string value)

        /// <summary>
        /// Convert - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Convert_String_EmptyString_ReturnsEmptyMemory()
        {
            // Arrange
            string value = "";

            // Act
            var result = YuuSaku.Text.Utf8String.Convert(value);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Convert - 通常の ASCII 文字列を指定した場合
        /// </summary>
        [Fact]
        public void Convert_String_ValidAsciiString_ReturnsUtf8Memory()
        {
            // Arrange
            string value = "Hello";

            // Act
            var result = YuuSaku.Text.Utf8String.Convert(value);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.Equal((byte)'H', result.Span[0]);
            Assert.Equal((byte)'e', result.Span[1]);
            Assert.Equal((byte)'l', result.Span[2]);
            Assert.Equal((byte)'l', result.Span[3]);
            Assert.Equal((byte)'o', result.Span[4]);
        }

        /// <summary>
        /// Convert - 日本語文字列を指定した場合
        /// </summary>
        [Fact]
        public void Convert_String_JapaneseString_ReturnsCorrectUtf8Bytes()
        {
            // Arrange
            string value = "こんにちは";
            var expected = Encoding.UTF8.GetBytes(value);

            // Act
            var result = YuuSaku.Text.Utf8String.Convert(value);

            // Assert
            Assert.Equal(expected.Length, result.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], result.Span[i]);
            }
        }

        /// <summary>
        /// Convert - 絵文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Convert_String_EmoteString_ReturnsCorrectUtf8Bytes()
        {
            // Arrange
            string value = "😀🎉";
            var expected = Encoding.UTF8.GetBytes(value);

            // Act
            var result = YuuSaku.Text.Utf8String.Convert(value);

            // Assert
            Assert.Equal(expected.Length, result.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], result.Span[i]);
            }
        }

        /// <summary>
        /// Convert - null 文字列を指定した場合
        /// </summary>
        [Fact]
        public void Convert_String_NullString_ThrowsArgumentNullException()
        {
            // Arrange
            string value = null!;

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => YuuSaku.Text.Utf8String.Convert(value));
        }

        #endregion

        #region Utf8StringMemory Format(ref InterpolatedUtf8StringHandler handler)

        /// <summary>
        /// Format - 空の補間文字列を指定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_Empty_ReturnsEmptyMemory()
        {
            // Arrange & Act
            var result = YuuSaku.Text.Utf8String.Format($"");

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Format - 単純なリテラル文字列を指定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_SimpleLiteral_ReturnsUtf8Memory()
        {
            // Arrange & Act
            var result = YuuSaku.Text.Utf8String.Format($"Hello");

            // Assert
            Assert.Equal(5, result.Length);
            Assert.Equal((byte)'H', result.Span[0]);
            Assert.Equal((byte)'e', result.Span[1]);
            Assert.Equal((byte)'l', result.Span[2]);
            Assert.Equal((byte)'l', result.Span[3]);
            Assert.Equal((byte)'o', result.Span[4]);
        }

        /// <summary>
        /// Format - 整数値を補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_WithIntValue_ReturnsFormattedUtf8Memory()
        {
            // Arrange
            int value = 42;

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"Value: {value}");

            // Assert
            Assert.Equal(9, result.Length); // "Value: 42" の UTF-8 バイト数
            var span = result.Span;
            Assert.True(span.Equals(Encoding.UTF8.GetBytes("Value: 42")));
        }

        /// <summary>
        /// Format - 文字列値を補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_WithStringValue_ReturnsFormattedUtf8Memory()
        {
            // Arrange
            string name = "World";

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"Hello, {name}!");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Hello, World!");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 複数の値を補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_WithMultipleValues_ReturnsFormattedUtf8Memory()
        {
            // Arrange
            string name = "Alice";
            int age = 30;

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{name} is {age} years old.");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Alice is 30 years old.");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - Utf8StringMemory 値を補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_WithUtf8StringMemory_ReturnsFormattedUtf8Memory()
        {
            // Arrange
            var utf8Value = YuuSaku.Text.Utf8String.Convert("World");

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"Hello, {utf8Value}!");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Hello, World!");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - Utf8StringSpan 値を補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_WithUtf8StringSpan_ReturnsFormattedUtf8Memory()
        {
            // Arrange
            var utf8Value = YuuSaku.Text.Utf8String.Convert("World").Span;

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"Hello, {utf8Value}!");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Hello, World!");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        #endregion

        #region Utf8StringSpan Format(Span<byte> buffer, ref InterpolatedUtf8StringHandler handler)

        /// <summary>
        /// Format - バッファーに収まる補間文字列を指定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_FitsInBuffer_ReturnsSliceOfBuffer()
        {
            // Arrange
            var buffer = new byte[100];

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"Hello");

            // Assert
            Assert.Equal(5, result.Length);
            Assert.Equal((byte)'H', result[0]);
            Assert.Equal((byte)'e', result[1]);
            Assert.Equal((byte)'l', result[2]);
            Assert.Equal((byte)'l', result[3]);
            Assert.Equal((byte)'o', result[4]);
        }

        /// <summary>
        /// Format - 整数値を補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_WithIntValue_ReturnsFormattedUtf8Span()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 42;

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"Value: {value}");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Value: 42");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 文字列値を補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_WithStringValue_ReturnsFormattedUtf8Span()
        {
            // Arrange
            var buffer = new byte[100];
            string name = "World";

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"Hello, {name}!");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Hello, World!");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 複数の値を補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_WithMultipleValues_ReturnsFormattedUtf8Span()
        {
            // Arrange
            var buffer = new byte[100];
            string name = "Alice";
            int age = 30;

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{name} is {age} years old.");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Alice is 30 years old.");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - Utf8StringMemory 値を補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_WithUtf8StringMemory_ReturnsFormattedUtf8Span()
        {
            // Arrange
            var buffer = new byte[100];
            var utf8Value = YuuSaku.Text.Utf8String.Convert("World");

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"Hello, {utf8Value}!");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Hello, World!");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - Utf8StringSpan 値を補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_WithUtf8StringSpan_ReturnsFormattedUtf8Span()
        {
            // Arrange
            var buffer = new byte[100];
            var utf8Value = YuuSaku.Text.Utf8String.Convert("World").Span;

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"Hello, {utf8Value}!");

            // Assert
            var expected = Encoding.UTF8.GetBytes("Hello, World!");
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 空の補間文字列を指定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_Empty_ReturnsEmptySpan()
        {
            // Arrange
            var buffer = new byte[100];

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"");

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        #endregion
    }
}
