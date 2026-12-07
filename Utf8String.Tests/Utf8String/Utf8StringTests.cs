// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;

namespace Utf8String.Tests
{
    using YuuSaku.Text;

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

        #region Utf8StringMemory Format - 右詰めテスト

        /// <summary>
        /// Format - 整数値を右詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_RightAlignedWidth10_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            int value = 42;
            var expected = Encoding.UTF8.GetBytes("        42"); // 8 個のスペース + "42"

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 文字列値を右詰め（幅 15）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_StringValue_RightAlignedWidth15_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            string name = "Alice";
            var expected = Encoding.UTF8.GetBytes("          Alice"); // 10 個のスペース + "Alice"

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{name,15}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 日本語文字列を右詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_JapaneseString_RightAlignedWidth10_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            string value = "こんにちは";

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,10}");

            // Assert
            Assert.Equal(20, result.Length);
            Assert.Equal("     こんにちは", result.ToString());
        }

        /// <summary>
        /// Format - 負の整数値を右詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_NegativeIntValue_RightAlignedWidth10_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            int value = -123;
            var expected = Encoding.UTF8.GetBytes("      -123"); // 6 個のスペース + "-123"

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 値が幅より大きい場合、右詰め（幅 3）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_RightAlignedWidth3_ValueLongerThanWidth_ReturnsUnpaddedValue()
        {
            // Arrange
            int value = 12345; // 5 桁で幅 3 より大きい
            var expected = Encoding.UTF8.GetBytes("12345");

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,3}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        #endregion

        #region Utf8StringMemory Format - 左詰めテスト

        /// <summary>
        /// Format - 整数値を左詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_LeftAlignedWidth10_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            int value = 42;
            var expected = Encoding.UTF8.GetBytes("42        "); // "42" + 8 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,-10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 文字列値を左詰め（幅 15）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_StringValue_LeftAlignedWidth15_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            string name = "Alice";
            var expected = Encoding.UTF8.GetBytes("Alice          "); // "Alice" + 10 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{name,-15}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 日本語文字列を左詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_JapaneseString_LeftAlignedWidth10_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            string value = "こんにちは";

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,-10}");

            // Assert
            Assert.Equal(20, result.Length);
            Assert.Equal("こんにちは     ", result.ToString());
        }

        /// <summary>
        /// Format - 負の整数値を左詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_NegativeIntValue_LeftAlignedWidth10_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            int value = -123;
            var expected = Encoding.UTF8.GetBytes("-123      "); // "-123" + 6 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,-10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 値が幅より大きい場合、左詰め（幅 3）で補間した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_LeftAlignedWidth3_ValueLongerThanWidth_ReturnsUnpaddedValue()
        {
            // Arrange
            int value = 12345; // 5 桁で幅 3 より大きい
            var expected = Encoding.UTF8.GetBytes("12345");

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,-3}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        #endregion

        #region Utf8StringMemory Format - 書式設定テスト

        /// <summary>
        /// Format - 整数値を 16 進数大文字で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_HexFormatUpper_ReturnsFormattedHex()
        {
            // Arrange
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("FF");

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value:X}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を 16 進数小文字で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_HexFormatLower_ReturnsFormattedHex()
        {
            // Arrange
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("ff");

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value:x}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を 3 桁区切りで書式設定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_CommaFormat_ReturnsFormattedWithCommas()
        {
            // Arrange
            int value = 1234567;
            var expected = Encoding.UTF8.GetBytes("1,234,567");

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value:N0}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 浮動小数点数を小数点 2 桁で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_DoubleValue_FixedFormat2Decimals_ReturnsFormattedWith2Decimals()
        {
            // Arrange
            double value = 123.456;
            var expected = Encoding.UTF8.GetBytes("123.46");

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value:F2}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を右詰めかつ 16 進数で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_RightAlignedAndHexFormat_ReturnsFormattedWithLeadingSpacesAndHex()
        {
            // Arrange
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("         FF"); // 9 個のスペース + "FF"

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,11:X}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を左詰めかつ 16 進数で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_LeftAlignedAndHexFormat_ReturnsFormattedWithTrailingSpacesAndHex()
        {
            // Arrange
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("FF         "); // "FF" + 9 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format($"{value,-11:X}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        #endregion

        /// <summary>
        /// Format - 整数値を左詰めかつ 16 進数で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_InterpolatedString_IntValue_ParseAndTryFormat()
        {
            var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
            var targetCulture = new System.Globalization.CultureInfo("en-US");
            try
            {
                System.Globalization.CultureInfo.CurrentCulture = targetCulture;

                // Arrange
                var value0 = new Utf8StringSequence(" 254                        "u8.ToArray());
                var value1 = new Utf8StringMemory("   BC                         "u8.ToArray());

                var value2 = new Utf8StringSpan("     2026-12-08 14:30:00        "u8);
                var value3 = new Utf8StringSpan("     2026-12-08T05:25:00.0001+01:00  "u8);

                var value4 = new Utf8StringSequence(" 123.456                    "u8.ToArray());
                var value5 = new Utf8StringMemory("   456.123                     "u8.ToArray());

                // Act
                var result0 = Utf8String.Format($" |{value0,-5:int:X}|{value0,5:uint:D4}| ");
                var result1 = Utf8String.Format($" |{value1,-5:hex:X}|{value1,5:uhex:D4}| ");

                var result2   = Utf8String.Format($" |{value2:DateTime:yyyy-MM-dd HH:mm:ss zzz}| ");
                var result2_L = Utf8String.Format($" |{value2:DateTimeL:r}| ");
                var result2_U = Utf8String.Format($" |{value2:DateTimeU:o}| ");

                var result3   = Utf8String.Format($" |{value3:DateTimeOffset:ddd, MMM d, yyyy h:mm tt (zzz)}| ");
                var result3_L = Utf8String.Format($" |{value3:DateTimeOffsetL:yyyy / MM / dd}| ");
                var result3_U = Utf8String.Format($" |{value3:DateTimeOffsetU:HH / mm / ss.ffff}| ");

                var result4 = Utf8String.Format($" |{value4:double:F2}|{value4:double:E}| ");
                var result5 = Utf8String.Format($" |{value5:decimal:F2}|{value5:decimal:E}| ");

                // Assert
                Assert.Equal(" |FE   | 0254| ", result0.ToString());
                Assert.Equal(" |BC   | 0188| ", result1.ToString());

                Assert.Equal(" |2026-12-08 14:30:00 +09:00| ", result2.ToString());
                Assert.Equal(" |Tue, 08 Dec 2026 14:30:00 GMT| ", result2_L.ToString());
                Assert.Equal(" |2026-12-08T14:30:00.0000000Z| ", result2_U.ToString());

                Assert.Equal(" |Tue, Dec 8, 2026 5:25 AM (+01:00)| ", result3.ToString());
                Assert.Equal(" |2026 / 12 / 08| ", result3_L.ToString());
                Assert.Equal(" |04 / 25 / 00.0001| ", result3_U.ToString());

                Assert.Equal(" |123.46|1.234560E+002| ", result4.ToString());
                Assert.Equal(" |456.12|4.561230E+002| ", result5.ToString());
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentCulture = originalCulture;
            }
        }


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

        #region Utf8StringSpan Format - 右詰めテスト

        /// <summary>
        /// Format - 整数値を右詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_RightAlignedWidth10_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 42;
            var expected = Encoding.UTF8.GetBytes("        42"); // 8 個のスペース + "42"

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 文字列値を右詰め（幅 15）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_StringValue_RightAlignedWidth15_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            string name = "Alice";
            var expected = Encoding.UTF8.GetBytes("          Alice"); // 10 個のスペース + "Alice"

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{name,15}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 日本語文字列を右詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_JapaneseString_RightAlignedWidth10_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            string value = "こんにちは";

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,10}");

            // Assert
            Assert.Equal(20, result.Length);
            Assert.Equal("     こんにちは", result.ToString());
        }

        /// <summary>
        /// Format - 負の整数値を右詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_NegativeIntValue_RightAlignedWidth10_ReturnsFormattedWithLeadingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            int value = -123;
            var expected = Encoding.UTF8.GetBytes("      -123"); // 6 個のスペース + "-123"

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 値が幅より大きい場合、右詰め（幅 3）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_RightAlignedWidth3_ValueLongerThanWidth_ReturnsUnpaddedValue()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 12345; // 5 桁で幅 3 より大きい
            var expected = Encoding.UTF8.GetBytes("12345");

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,3}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        #endregion

        #region Utf8StringSpan Format - 左詰めテスト

        /// <summary>
        /// Format - 整数値を左詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_LeftAlignedWidth10_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 42;
            var expected = Encoding.UTF8.GetBytes("42        "); // "42" + 8 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,-10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 文字列値を左詰め（幅 15）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_StringValue_LeftAlignedWidth15_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            string name = "Alice";
            var expected = Encoding.UTF8.GetBytes("Alice          "); // "Alice" + 10 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{name,-15}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 日本語文字列を左詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_JapaneseString_LeftAlignedWidth10_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            string value = "こんにちは";

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,-10}");

            // Assert
            Assert.Equal(20, result.Length);
            Assert.Equal("こんにちは     ", result.ToString());
        }

        /// <summary>
        /// Format - 負の整数値を左詰め（幅 10）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_NegativeIntValue_LeftAlignedWidth10_ReturnsFormattedWithTrailingSpaces()
        {
            // Arrange
            var buffer = new byte[100];
            int value = -123;
            var expected = Encoding.UTF8.GetBytes("-123      "); // "-123" + 6 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,-10}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 値が幅より大きい場合、左詰め（幅 3）で補間した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_LeftAlignedWidth3_ValueLongerThanWidth_ReturnsUnpaddedValue()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 12345; // 5 桁で幅 3 より大きい
            var expected = Encoding.UTF8.GetBytes("12345");

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,-3}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        #endregion

        #region Utf8StringSpan Format - 書式設定テスト

        /// <summary>
        /// Format - 整数値を 16 進数大文字で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_HexFormatUpper_ReturnsFormattedHex()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("FF");

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value:X}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を 16 進数小文字で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_HexFormatLower_ReturnsFormattedHex()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("ff");

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value:x}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を 3 桁区切りで書式設定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_CommaFormat_ReturnsFormattedWithCommas()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 1234567;
            var expected = Encoding.UTF8.GetBytes("1,234,567");

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value:N0}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 浮動小数点数を小数点 2 桁で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_DoubleValue_FixedFormat2Decimals_ReturnsFormattedWith2Decimals()
        {
            // Arrange
            var buffer = new byte[100];
            double value = 123.456;
            var expected = Encoding.UTF8.GetBytes("123.46");

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value:F2}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を右詰めかつ 16 進数で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_RightAlignedAndHexFormat_ReturnsFormattedWithLeadingSpacesAndHex()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("         FF"); // 9 個のスペース + "FF"

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,11:X}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        /// <summary>
        /// Format - 整数値を左詰めかつ 16 進数で書式設定した場合
        /// </summary>
        [Fact]
        public void Format_Buffer_InterpolatedString_IntValue_LeftAlignedAndHexFormat_ReturnsFormattedWithTrailingSpacesAndHex()
        {
            // Arrange
            var buffer = new byte[100];
            int value = 255;
            var expected = Encoding.UTF8.GetBytes("FF         "); // "FF" + 9 個のスペース

            // Act
            var result = YuuSaku.Text.Utf8String.Format(buffer, $"{value,-11:X}");

            // Assert
            Assert.Equal(expected.Length, result.Length);
            Assert.True(result.Equals(expected));
        }

        #endregion
    }
}
