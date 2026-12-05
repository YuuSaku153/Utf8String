// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// InterpolatedUtf8StringHandler 構造体の単体テスト
    /// </summary>
    public class InterpolatedUtf8StringHandlerTests
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ - 基本コンストラクタを呼び出した場合
        /// </summary>
        [Fact]
        public void Ctor_Default_InitializesWithPooledBuffer()
        {
            // Arrange
            int literalLength = 0;
            int formattedCount = 0;

            // Act
            var handler = new InterpolatedUtf8StringHandler(literalLength, formattedCount, out bool shouldAppend);

            // Assert
            Assert.True(shouldAppend);
        }

        /// <summary>
        /// コンストラクタ - バッファー付きコンストラクタを呼び出した場合
        /// </summary>
        [Fact]
        public void Ctor_WithBuffer_InitializesWithProvidedBuffer()
        {
            // Arrange
            int literalLength = 0;
            int formattedCount = 0;
            var buffer = new byte[100];

            // Act
            var handler = new InterpolatedUtf8StringHandler(literalLength, formattedCount, buffer, out bool shouldAppend);

            // Assert
            Assert.True(shouldAppend);
        }

        #endregion

        #region AppendLiteral(string value)

        /// <summary>
        /// AppendLiteral - 空の文字列を追加した場合
        /// </summary>
        [Fact]
        public void AppendLiteral_EmptyString_AppendsNothing()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            var result = handler.AppendLiteral("");

            // Assert
            Assert.True(result);
            Assert.Equal(0, handler.BytesWritten);
        }

        /// <summary>
        /// AppendLiteral - 単純な ASCII 文字列を追加した場合
        /// </summary>
        [Fact]
        public void AppendLiteral_SimpleAsciiString_AppendsUtf8Bytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            var result = handler.AppendLiteral("Hello");

            // Assert
            Assert.True(result);
            Assert.Equal(5, handler.BytesWritten);
            var bytes = handler.ToArray();
            Assert.Equal((byte)'H', bytes[0]);
            Assert.Equal((byte)'e', bytes[1]);
            Assert.Equal((byte)'l', bytes[2]);
            Assert.Equal((byte)'l', bytes[3]);
            Assert.Equal((byte)'o', bytes[4]);
        }

        /// <summary>
        /// AppendLiteral - 日本語文字列を追加した場合
        /// </summary>
        [Fact]
        public void AppendLiteral_JapaneseString_AppendsCorrectUtf8Bytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            var expected = Encoding.UTF8.GetBytes("こんにちは");

            // Act
            var result = handler.AppendLiteral("こんにちは");

            // Assert
            Assert.True(result);
            Assert.Equal(expected.Length, handler.BytesWritten);
            var bytes = handler.ToArray();
            Assert.True(bytes.SequenceEqual(expected));
        }

        /// <summary>
        /// AppendLiteral - 複数の文字列を追加した場合
        /// </summary>
        [Fact]
        public void AppendLiteral_MultipleCalls_AppendsAllBytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendLiteral("Hello");
            handler.AppendLiteral(" ");
            handler.AppendLiteral("World");

            // Assert
            Assert.Equal(11, handler.BytesWritten);
            var bytes = handler.ToArray();
            var expected = Encoding.UTF8.GetBytes("Hello World");
            Assert.True(bytes.SequenceEqual(expected));
        }

        #endregion

        #region AppendFormatted<T>(T value, ReadOnlySpan<char> format)

        /// <summary>
        /// AppendFormatted - 整数値をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_IntValue_FormatsAndAppends()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            int value = 42;

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(2, handler.BytesWritten);
            var bytes = handler.ToArray();
            Assert.Equal((byte)'4', bytes[0]);
            Assert.Equal((byte)'2', bytes[1]);
        }

        /// <summary>
        /// AppendFormatted - 文字列値をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_StringValue_FormatsAndAppends()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            string value = "Hello";

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(5, handler.BytesWritten);
            var bytes = handler.ToArray();
            Assert.Equal((byte)'H', bytes[0]);
            Assert.Equal((byte)'e', bytes[1]);
            Assert.Equal((byte)'l', bytes[2]);
            Assert.Equal((byte)'l', bytes[3]);
            Assert.Equal((byte)'o', bytes[4]);
        }

        /// <summary>
        /// AppendFormatted - null 文字列をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_NullStringValue_SkipsAndReturnsTrue()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            string? value = null;

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, handler.BytesWritten);
        }

        /// <summary>
        /// AppendFormatted - Utf8StringSpan 値をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_Utf8StringSpanValue_AppendsBytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            var value = YuuSaku.Text.Utf8String.Convert("Hello").Span;

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(5, handler.BytesWritten);
            var bytes = handler.ToArray();
            Assert.Equal((byte)'H', bytes[0]);
            Assert.Equal((byte)'e', bytes[1]);
            Assert.Equal((byte)'l', bytes[2]);
            Assert.Equal((byte)'l', bytes[3]);
            Assert.Equal((byte)'o', bytes[4]);
        }

        /// <summary>
        /// AppendFormatted - Utf8StringMemory 値をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_Utf8StringMemoryValue_AppendsBytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            var value = YuuSaku.Text.Utf8String.Convert("World");

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(5, handler.BytesWritten);
            var bytes = handler.ToArray();
            Assert.Equal((byte)'W', bytes[0]);
            Assert.Equal((byte)'o', bytes[1]);
            Assert.Equal((byte)'r', bytes[2]);
            Assert.Equal((byte)'l', bytes[3]);
            Assert.Equal((byte)'d', bytes[4]);
        }

        /// <summary>
        /// AppendFormatted - 複数の値をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_MultipleValues_AppendsAllBytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            string name = "Alice";
            int age = 30;

            // Act
            handler.AppendLiteral("Name: ");
            handler.AppendFormatted(name);
            handler.AppendLiteral(", Age: ");
            handler.AppendFormatted(age);

            // Assert
            var bytes = handler.ToArray();
            var expected = Encoding.UTF8.GetBytes("Name: Alice, Age: 30");
            Assert.Equal(expected.Length, handler.BytesWritten);
            Assert.True(bytes.SequenceEqual(expected));
        }

        /// <summary>
        /// AppendFormatted - 大きな整数値をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_LargeIntValue_FormatsCorrectly()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            int value = int.MaxValue;

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            var bytes = handler.ToArray();
            var expected = Encoding.UTF8.GetBytes(value.ToString());
            Assert.Equal(expected.Length, handler.BytesWritten);
            Assert.True(bytes.SequenceEqual(expected));
        }

        /// <summary>
        /// AppendFormatted - 負の整数値をフォーマットした場合
        /// </summary>
        [Fact]
        public void AppendFormatted_NegativeIntValue_FormatsCorrectly()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            int value = -123;

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            var bytes = handler.ToArray();
            var expected = Encoding.UTF8.GetBytes("-123");
            Assert.Equal(expected.Length, handler.BytesWritten);
            Assert.True(bytes.SequenceEqual(expected));
        }

        #endregion

        #region ToArray()

        /// <summary>
        /// ToArray - 何も追加していない場合
        /// </summary>
        [Fact]
        public void ToArray_NoContent_ReturnsEmptyArray()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            var result = handler.ToArray();

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// ToArray - コンテンツを追加した場合
        /// </summary>
        [Fact]
        public void ToArray_WithContent_ReturnsCorrectArray()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            handler.AppendLiteral("Hello");

            // Act
            var result = handler.ToArray();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.Equal((byte)'H', result[0]);
            Assert.Equal((byte)'e', result[1]);
            Assert.Equal((byte)'l', result[2]);
            Assert.Equal((byte)'l', result[3]);
            Assert.Equal((byte)'o', result[4]);
        }

        #endregion

        #region BytesWritten プロパティ

        /// <summary>
        /// BytesWritten - 何も追加していない場合 0 を返す
        /// </summary>
        [Fact]
        public void BytesWritten_Property_NoContent_ReturnsZero()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            var result = handler.BytesWritten;

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// BytesWritten - コンテンツを追加した場合、正しい長さを返す
        /// </summary>
        [Fact]
        public void BytesWritten_Property_WithContent_ReturnsCorrectLength()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            handler.AppendLiteral("Hello");

            // Act
            var result = handler.BytesWritten;

            // Assert
            Assert.Equal(5, result);
        }

        #endregion
    }
}
