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

        #region アライメント（alignment）

        /// <summary>
        /// AppendLiteral - 正のアライメントは前に空白を詰めて右揃えにする
        /// </summary>
        [Fact]
        public void AppendLiteral_PositiveAlignment_PadsOnTheLeft()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendLiteral("abc", 6);

            // Assert
            Assert.Equal("   abc", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendLiteral - 負のアライメントは後に空白を詰めて左揃えにする
        /// </summary>
        [Fact]
        public void AppendLiteral_NegativeAlignment_PadsOnTheRight()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendLiteral("abc", -6);

            // Assert
            Assert.Equal("abc   ", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendLiteral - アライメント幅が値以下の場合、空白は追加されない
        /// </summary>
        [Fact]
        public void AppendLiteral_AlignmentNotWiderThanValue_AppendsWithoutPadding()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendLiteral("abcdef", 3);
            handler.AppendLiteral("!", -3);

            // Assert
            Assert.Equal("abcdef!  ", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendLiteral - アライメントはバイト数ではなく UTF-16 の文字数で計算される
        /// </summary>
        [Fact]
        public void AppendLiteral_AlignmentCountsCharsNotBytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendLiteral("あ", 3);

            // Assert
            Assert.Equal(5, handler.BytesWritten);
            Assert.Equal("  あ", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted - 正のアライメントは前に空白を詰めて右揃えにする
        /// </summary>
        [Fact]
        public void AppendFormatted_PositiveAlignment_PadsOnTheLeft()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendFormatted(42, 5);

            // Assert
            Assert.Equal("   42", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted - 負のアライメントは後に空白を詰めて左揃えにする
        /// </summary>
        [Fact]
        public void AppendFormatted_NegativeAlignment_PadsOnTheRight()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendFormatted(42, -5);

            // Assert
            Assert.Equal("42   ", Encoding.UTF8.GetString(handler.ToArray()));
        }

        #endregion

        #region フォーマット指定子（format）

        /// <summary>
        /// AppendFormatted - フォーマット指定子が値に適用される
        /// </summary>
        [Theory]
        [InlineData("X", "FF")]
        [InlineData("D5", "00255")]
        public void AppendFormatted_FormatSpecifier_IsApplied(string format, string expected)
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendFormatted(255, 0, format);

            // Assert
            Assert.Equal(expected, Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted - フォーマット指定子がアライメントと併用できる
        /// </summary>
        [Fact]
        public void AppendFormatted_FormatSpecifierWithAlignment_AppliesBoth()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendFormatted(255, 6, "X");

            // Assert
            Assert.Equal("    FF", Encoding.UTF8.GetString(handler.ToArray()));
        }

        #endregion

        #region AppendFormatted(ReadOnlySpan<char>)

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - UTF-8 バイトとして追加される
        /// </summary>
        [Fact]
        public void AppendFormatted_ReadOnlySpanChar_AppendsUtf8Bytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            var result = handler.AppendFormatted("Hello".AsSpan());

            // Assert
            Assert.True(result);
            Assert.Equal("Hello", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 空のスパンは何も追加しない
        /// </summary>
        [Fact]
        public void AppendFormatted_ReadOnlySpanChar_Empty_AppendsNothing()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            var result = handler.AppendFormatted(ReadOnlySpan<char>.Empty);

            // Assert
            Assert.True(result);
            Assert.Equal(0, handler.BytesWritten);
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 正のアライメントで左に空白を詰める
        /// </summary>
        [Fact]
        public void AppendFormatted_ReadOnlySpanChar_PositiveAlignment_PadsOnTheLeft()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendFormatted("ab".AsSpan(), 5);

            // Assert
            Assert.Equal("   ab", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 負のアライメントで右に空白を詰める
        /// </summary>
        [Fact]
        public void AppendFormatted_ReadOnlySpanChar_NegativeAlignment_PadsOnTheRight()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendFormatted("ab".AsSpan(), -5);

            // Assert
            Assert.Equal("ab   ", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - マルチバイト文字が正しくエンコードされる
        /// </summary>
        [Fact]
        public void AppendFormatted_ReadOnlySpanChar_MultiByteText_EncodesAsUtf8()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            var expected = Encoding.UTF8.GetBytes("あA\U0001F600");

            // Act
            handler.AppendFormatted("あA\U0001F600".AsSpan());

            // Assert
            Assert.Equal(expected.Length, handler.BytesWritten);
            Assert.True(handler.ToArray().SequenceEqual(expected));
        }

        #endregion

        #region AppendFormatted(bool)

        /// <summary>
        /// AppendFormatted(bool) - True と False が大文字始まりで出力される
        /// </summary>
        [Theory]
        [InlineData(true, "True")]
        [InlineData(false, "False")]
        public void AppendFormatted_Bool_AppendsCapitalizedLiteral(bool value, string expected)
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(expected, Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted(bool) - アライメントが適用される
        /// </summary>
        [Fact]
        public void AppendFormatted_BoolWithAlignment_Pads()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);

            // Act
            handler.AppendFormatted(true, 6);

            // Assert
            Assert.Equal("  True", Encoding.UTF8.GetString(handler.ToArray()));
        }

        #endregion

        #region AppendFormatted(object?)

        /// <summary>
        /// AppendFormatted(object?) - null の場合はスキップして true を返す
        /// </summary>
        [Fact]
        public void AppendFormatted_ObjectNull_SkipsAndReturnsTrue()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            object? value = null;

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, handler.BytesWritten);
        }

        /// <summary>
        /// AppendFormatted(object?) - IFormattable はフォーマット指定子を使って出力される
        /// </summary>
        [Fact]
        public void AppendFormatted_ObjectFormattable_AppliesFormat()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            object value = 255;

            // Act
            handler.AppendFormatted(value, 0, "X");

            // Assert
            Assert.Equal("FF", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted(object?) - IFormattable でもフォーマット指定子がなければ既定の出力になる
        /// </summary>
        [Fact]
        public void AppendFormatted_ObjectFormattableNoFormat_UsesDefaultToString()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            object value = DayOfWeek.Tuesday;

            // Act
            handler.AppendFormatted(value);

            // Assert
            Assert.Equal("Tuesday", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted(object?) - IFormattable でない型は ToString() で出力される
        /// </summary>
        [Fact]
        public void AppendFormatted_ObjectNotFormattable_UsesToString()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            object value = new PlainValue();

            // Act
            handler.AppendFormatted(value);

            // Assert
            Assert.Equal("plain", Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted(object?) - ToString() が null を返す型は何も追加されない
        /// </summary>
        [Fact]
        public void AppendFormatted_ObjectToStringReturnsNull_AppendsNothing()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            object value = new NullToStringValue();

            // Act
            var result = handler.AppendFormatted(value);

            // Assert
            Assert.True(result);
            Assert.Equal(0, handler.BytesWritten);
        }

        /// <summary>
        /// AppendFormatted(object?) - アライメントが適用される
        /// </summary>
        [Fact]
        public void AppendFormatted_ObjectWithAlignment_Pads()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            object value = new PlainValue();

            // Act
            handler.AppendFormatted(value, -7);

            // Assert
            Assert.Equal("plain  ", Encoding.UTF8.GetString(handler.ToArray()));
        }

        private sealed class PlainValue
        {
            public override string ToString() => "plain";
        }

        private sealed class NullToStringValue
        {
            public override string? ToString() => null;
        }

        #endregion

        #region バッファー拡張・固定バッファー

        /// <summary>
        /// AppendLiteral - 初期容量を超える内容でも倍増を繰り返して全て保持される
        /// </summary>
        [Fact]
        public void AppendLiteral_ExceedsInitialCapacity_GrowsAndKeepsAllBytes()
        {
            // Arrange
            var handler = new InterpolatedUtf8StringHandler(0, 0, out _);
            var expected = string.Concat(Enumerable.Repeat("0123456789", 200));

            // Act
            handler.AppendLiteral(expected);

            // Assert
            Assert.Equal(expected.Length, handler.BytesWritten);
            Assert.Equal(expected, Encoding.UTF8.GetString(handler.ToArray()));
        }

        /// <summary>
        /// AppendFormatted - 固定バッファー使用時、ToArray は空配列を返し BytesWritten は進む
        /// </summary>
        [Fact]
        public void ToArray_FixedBufferHandler_ReturnsEmptyArray()
        {
            // Arrange
            var buffer = new byte[64];
            var handler = new InterpolatedUtf8StringHandler(0, 0, buffer, out bool shouldAppend);

            // Act
            handler.AppendLiteral("Hello");

            // Assert
            Assert.True(shouldAppend);
            Assert.Equal(5, handler.BytesWritten);
            Assert.Empty(handler.ToArray());
        }

        /// <summary>
        /// AppendLiteral - 固定バッファーに収まらない内容も正常に書き込める
        /// </summary>
        [Fact]
        public void AppendLiteral_FixedBufferWithinCapacity_AppendsIntoProvidedBuffer()
        {
            // Arrange
            var buffer = new byte[16];
            var handler = new InterpolatedUtf8StringHandler(0, 0, buffer, out _);

            // Act
            handler.AppendLiteral("Hello");

            // Assert
            Assert.Equal(5, handler.BytesWritten);
            Assert.True(buffer.AsSpan(0, 5).SequenceEqual(Encoding.UTF8.GetBytes("Hello")));
        }

        #endregion
    }
}
