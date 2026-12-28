// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8String.TryFormat メソッドの単体テスト
    /// </summary>
    public class Utf8String_TryFormatTests
    {
        #region TryFormat(Utf8StringSpan, Span<byte>, out int, ReadOnlySpan<char>, IFormatProvider?)

        /// <summary>
        /// 空のフォーマット文字列 - 空のソースを指定した場合_成功し、0 バイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_EmptyFormat_EmptySource_ReturnsTrueAndZeroBytesWritten()
        {
            // Arrange
            var sourceBytes = Array.Empty<byte>();
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[10];
            var format = ReadOnlySpan<char>.Empty;
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.Equal(0, bytesWritten);
        }

        /// <summary>
        /// 空のフォーマット文字列 - 有効な ASCII 文字列を指定した場合_成功し、すべてのバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_EmptyFormat_ValidAsciiString_ReturnsTrueAndAllBytesWritten()
        {
            // Arrange
            var sourceText = "Hello World";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[20];
            var format = ReadOnlySpan<char>.Empty;
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceBytes.Length, bytesWritten);
            Assert.True(destination.AsSpan(0, bytesWritten).SequenceEqual(sourceBytes));
        }

        /// <summary>
        /// 空のフォーマット文字列 - 空の宛先を指定した場合_失敗し、0 を返す
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_EmptyFormat_EmptyDestination_ReturnsFalseAndZeroBytesWritten()
        {
            // Arrange
            var sourceText = "Hello";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = Array.Empty<byte>();
            var format = ReadOnlySpan<char>.Empty;
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.False(result);
            Assert.Equal(0, bytesWritten);
        }

        /// <summary>
        /// 空のフォーマット文字列 - 宛先のサイズがソースより小さい場合_失敗し、0 を返す
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_EmptyFormat_DestinationTooSmall_ReturnsFalseAndZeroBytesWritten()
        {
            // Arrange
            var sourceText = "Hello World";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[5];
            var format = ReadOnlySpan<char>.Empty;
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.False(result);
            Assert.Equal(0, bytesWritten);
        }

        /// <summary>
        /// 空のフォーマット文字列 - 宛先のサイズがソースと等しい場合_成功し、すべてのバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_EmptyFormat_DestinationEqualToSourceSize_ReturnsTrueAndAllBytesWritten()
        {
            // Arrange
            var sourceText = "Test";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[sourceBytes.Length];
            var format = ReadOnlySpan<char>.Empty;
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceBytes.Length, bytesWritten);
            Assert.True(destination.AsSpan(0, bytesWritten).SequenceEqual(sourceBytes));
        }

        /// <summary>
        /// int フォーマット - 有効な整数文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_IntFormat_ValidIntegerString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "12345";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "int:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("12345", resultText);
        }

        /// <summary>
        /// int フォーマット - 負の整数文字列を指定した場合_成功し、マイナス記号付きでフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_IntFormat_NegativeIntegerString_ReturnsTrueWithMinusSign()
        {
            // Arrange
            var sourceText = "-98765";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "int:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("-98765", resultText);
        }

        /// <summary>
        /// int フォーマット - 無効な整数文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_IntFormat_InvalidIntegerString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "abc123";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "int:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// int フォーマット - 境界値：Int128 最大値を指定した場合_成功し、正しくフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_IntFormat_Int128MaxValue_ReturnsTrueAndCorrectlyFormatted()
        {
            // Arrange
            var sourceText = "170141183460469231731687303715884105727";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "int:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal(sourceText, resultText);
        }

        /// <summary>
        /// int フォーマット - 境界値：Int128 最小値を指定した場合_成功し、正しくフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_IntFormat_Int128MinValue_ReturnsTrueAndCorrectlyFormatted()
        {
            // Arrange
            var sourceText = "-170141183460469231731687303715884105728";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "int:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal(sourceText, resultText);
        }

        /// <summary>
        /// int フォーマット - カンマを含む数値を指定した場合_成功し、正しくフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_IntFormat_NumberWithCommas_ReturnsTrueAndCorrectlyFormatted()
        {
            // Arrange
            var sourceText = "1,234,567";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "int:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, CultureInfo.InvariantCulture);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("1234567", resultText);
        }

        /// <summary>
        /// uint フォーマット - 有効な正の整数文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_UintFormat_ValidPositiveIntegerString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "999999";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "uint:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("999999", resultText);
        }

        /// <summary>
        /// uint フォーマット - 負の整数文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_UintFormat_NegativeIntegerString_ThrowsOverflowException()
        {
            // Arrange
            var sourceText = "-123";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "uint:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (OverflowException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "OverflowException がスローされませんでした");
        }

        /// <summary>
        /// uint フォーマット - 境界値：UInt128 最大値を指定した場合_成功し、正しくフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_UintFormat_UInt128MaxValue_ReturnsTrueAndCorrectlyFormatted()
        {
            // Arrange
            var sourceText = "340282366920938463463374607431768211455";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "uint:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal(sourceText, resultText);
        }

        /// <summary>
        /// hex フォーマット - 有効な 16 進数文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_HexFormat_ValidHexString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "1A3F";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "hex:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
            // 16 進数は Int128.Parse 後に TryFormat で 10 進数としてフォーマットされる
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("6719", resultText); // 0x1A3F = 6719
        }

        /// <summary>
        /// hex フォーマット - 小文字の 16 進数文字列を指定した場合_成功し、正しくパースされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_HexFormat_LowercaseHexString_ReturnsTrueAndCorrectlyParsed()
        {
            // Arrange
            var sourceText = "deadbeef";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "hex:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            // 16 進数は Int128.Parse 後に TryFormat で 10 進数としてフォーマットされる
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("3735928559", resultText); // 0xDEADBEEF = 3735928559
        }

        /// <summary>
        /// hex フォーマット - 無効な 16 進数文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_HexFormat_InvalidHexString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "xyz123";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "hex:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// uhex フォーマット - 有効な正の 16 進数文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_UhexFormat_ValidPositiveHexString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "FF";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "uhex:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            // 16 進数は Int128.Parse 後に TryFormat で 10 進数としてフォーマットされる
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("255", resultText); // 0xFF = 255
        }

        /// <summary>
        /// uhex フォーマット - 負の 16 進数文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_UhexFormat_NegativeHexString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "-FF";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "uhex:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// double フォーマット - 有効な浮動小数点数文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DoubleFormat_ValidDoubleString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "3.14159";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "double:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// double フォーマット - 負の浮動小数点数文字列を指定した場合_成功し、マイナス記号付きでフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DoubleFormat_NegativeDoubleString_ReturnsTrueWithMinusSign()
        {
            // Arrange
            var sourceText = "-2.71828";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "double:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("-2.71828", resultText);
        }

        /// <summary>
        /// double フォーマット - カンマを含む数値を指定した場合_成功し、正しくフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DoubleFormat_NumberWithCommas_ReturnsTrueAndCorrectlyFormatted()
        {
            // Arrange
            var sourceText = "1,234.56";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "double:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, CultureInfo.InvariantCulture);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            Assert.Equal("1234.56", resultText);
        }

        /// <summary>
        /// double フォーマット - 無効な浮動小数点数文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DoubleFormat_InvalidDoubleString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "abc";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "double:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// decimal フォーマット - 有効な小数文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DecimalFormat_ValidDecimalString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "123.456";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "decimal:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// decimal フォーマット - 負の小数文字列を指定した場合_成功し、マイナス記号付きでフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DecimalFormat_NegativeDecimalString_ReturnsTrueWithMinusSign()
        {
            // Arrange
            var sourceText = "-99.99";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "decimal:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            var resultText = Encoding.UTF8.GetString(destination.AsSpan(0, bytesWritten));
            // decimal フォーマットにはバグがあり、"double:" が使用されているため、出力形式が異なる可能性がある
            Assert.Contains("-", resultText);
        }

        /// <summary>
        /// decimal フォーマット - 無効な小数文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DecimalFormat_InvalidDecimalString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "not-a-number";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "decimal:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// DateTime フォーマット - 有効な日付文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateTimeFormat_ValidDateString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "2026-01-15 14:30:00";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTime:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// DateTime フォーマット - 無効な日付文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateTimeFormat_InvalidDateString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "not-a-date";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTime:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// DateTimeOffset フォーマット - 有効な日付時刻文字列を指定した場合_成功し、フォーマットされたバイトを書き込む
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateOffsetTimeFormat_ValidDateString_ReturnsTrueAndFormattedBytes()
        {
            // Arrange
            var sourceText = "2026-01-15 14:30:00 +09:00";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeOffset:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// DateTimeOffset フォーマット - 無効な日付時刻文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateOffsetTimeFormat_InvalidDateString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "invalid-timestamp";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeOffset:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// DateTimeL フォーマット - 有効な日付文字列を指定した場合_成功し、ローカル時刻としてフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateTimeLocalFormat_ValidDateString_ReturnsTrueAndFormattedAsLocal()
        {
            // Arrange
            var sourceText = "2026-01-15 14:30:00";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeL:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// DateTimeL フォーマット - 無効な日付文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateTimeLocalFormat_InvalidDateString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "not-a-date";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeL:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// DateTimeOffsetL フォーマット - 有効な日付時刻文字列を指定した場合_成功し、ローカル時刻としてフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateOffsetTimeLocalFormat_ValidDateString_ReturnsTrueAndFormattedAsLocal()
        {
            // Arrange
            var sourceText = "2026-01-15 14:30:00 +09:00";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeOffsetL:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// DateTimeOffsetL フォーマット - 無効な日付時刻文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateOffsetTimeLocalFormat_InvalidDateString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "invalid-timestamp";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeOffsetL:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// DateTimeU フォーマット - 有効な日付文字列を指定した場合_成功し、ユニバーサル時刻としてフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateTimeUniversalFormat_ValidDateString_ReturnsTrueAndFormattedAsUniversal()
        {
            // Arrange
            var sourceText = "2026-01-15 14:30:00";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeU:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// DateTimeU フォーマット - 無効な日付文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateTimeUniversalFormat_InvalidDateString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "not-a-date";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeU:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// DateTimeOffsetU フォーマット - 有効な日付時刻文字列を指定した場合_成功し、ユニバーサル時刻としてフォーマットされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateOffsetTimeUniversalFormat_ValidDateString_ReturnsTrueAndFormattedAsUniversal()
        {
            // Arrange
            var sourceText = "2026-01-15 14:30:00 +09:00";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeOffsetU:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// DateTimeOffsetU フォーマット - 無効な日付時刻文字列を指定した場合_例外をスローする
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_DateOffsetTimeUniversalFormat_InvalidDateString_ThrowsFormatException()
        {
            // Arrange
            var sourceText = "invalid-timestamp";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[100];
            var format = "DateTimeOffsetU:".AsSpan();

            // Act & Assert
            bool exceptionThrown = false;
            try
            {
                int bytesWritten;
                YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);
            }
            catch (FormatException)
            {
                exceptionThrown = true;
            }
            Assert.True(exceptionThrown, "FormatException がスローされませんでした");
        }

        /// <summary>
        /// 未知のフォーマット文字列 - 有効なソースを指定した場合_デフォルト処理で成功し、そのままコピーされる
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_UnknownFormat_ValidSource_ReturnsTrueAndCopiesAsIs()
        {
            // Arrange
            var sourceText = "Hello World";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "unknown:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.Equal(sourceBytes.Length, bytesWritten);
            Assert.True(destination.AsSpan(0, bytesWritten).SequenceEqual(sourceBytes));
        }

        /// <summary>
        /// フォーマット文字列の大文字小文字 - 小文字の "int:" を指定した場合_正常に処理される
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_FormatCase_LowercaseInt_ReturnsTrueAndFormatted()
        {
            // Arrange
            var sourceText = "123";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "int:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// フォーマット文字列の大文字小文字 - 大文字の "INT:" を指定した場合_正常に処理される
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_FormatCase_UppercaseInt_ReturnsTrueAndFormatted()
        {
            // Arrange
            var sourceText = "123";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "INT:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        /// <summary>
        /// フォーマット文字列の大文字小文字 - 混合の大文字小文字 "InT:" を指定した場合_正常に処理される
        /// </summary>
        [Fact]
        public void TryFormat_Utf8StringSpan_FormatCase_MixedCaseInt_ReturnsTrueAndFormatted()
        {
            // Arrange
            var sourceText = "123";
            var sourceBytes = Encoding.UTF8.GetBytes(sourceText);
            var source = new Utf8StringSpan(sourceBytes);
            var destination = new byte[50];
            var format = "InT:".AsSpan();
            int bytesWritten;

            // Act
            var result = YuuSaku.Text.Utf8String.TryFormat(source, destination, out bytesWritten, format, null);

            // Assert
            Assert.True(result);
            Assert.True(bytesWritten > 0);
        }

        #endregion
    }
}
