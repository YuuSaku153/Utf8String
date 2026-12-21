// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Globalization;
using Xunit;

namespace Utf8String.Tests
{
    using YuuSaku.Text;

    /// <summary>
    /// <see cref="InterpolatedUtf8StringHandler"/> の AppendFormatted オーバーロードが
    /// 対応する値の型（object・列挙体・bool・文字スパン・Null 許容値型）の単体テスト
    /// </summary>
    public class Utf8StringFormatTypeCoverageTests
    {
        /// <summary>
        /// <see cref="IFormattable"/> を実装しない列挙体
        /// </summary>
        private enum SampleKind
        {
            /// <summary>最初の値</summary>
            Alpha,
            /// <summary>二番目の値</summary>
            Beta,
        }

        #region object

        /// <summary>
        /// AppendFormatted(object?) - IFormattable を実装しないオブジェクトを ToString() で出力する
        /// </summary>
        [Fact]
        public void Format_ObjectNonFormattable_UsesToString()
        {
            // Arrange
            object value = "hello";

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - IFormattable を実装するオブジェクトに書式を適用する
        /// </summary>
        [Fact]
        public void Format_ObjectFormattable_AppliesFormat()
        {
            // Arrange
            object value = 255;

            // Act
            var result = Utf8String.Format($"{value:X}");

            // Assert
            Assert.Equal("FF", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - null の値は空文字列としてスキップされる
        /// </summary>
        [Fact]
        public void Format_ObjectNull_SkipsValue()
        {
            // Arrange
            object? value = null;

            // Act
            var result = Utf8String.Format($"[{value}]");

            // Assert
            Assert.Equal("[]", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - 右詰め（正の alignment）で空白を埋める
        /// </summary>
        [Fact]
        public void Format_ObjectRightAligned_PadsLeadingSpaces()
        {
            // Arrange
            object value = "abc";

            // Act
            var result = Utf8String.Format($"{value,8}");

            // Assert
            Assert.Equal("     abc", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - 左詰め（負の alignment）で空白を埋める
        /// </summary>
        [Fact]
        public void Format_ObjectLeftAligned_PadsTrailingSpaces()
        {
            // Arrange
            object value = "abc";

            // Act
            var result = Utf8String.Format($"{value,-8}");

            // Assert
            Assert.Equal("abc     ", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - ToString() が null を返す型でも例外にならない
        /// </summary>
        [Fact]
        public void Format_ObjectToStringReturnsNull_AppendsNothing()
        {
            // Arrange
            object value = new NullToString();

            // Act
            var result = Utf8String.Format($"[{value}]");

            // Assert
            Assert.Equal("[]", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - ToString() が null を返す型
        /// </summary>
        private sealed class NullToString
        {
            /// <inheritdoc/>
            public override string? ToString() => null;
        }

        #endregion

        #region 列挙体

        /// <summary>
        /// AppendFormatted(object?) - 列挙体は名前を出力する
        /// </summary>
        [Fact]
        public void Format_Enum_WritesName()
        {
            // Arrange
            SampleKind value = SampleKind.Beta;

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("Beta", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - 列挙体に数値書式を適用する
        /// </summary>
        [Fact]
        public void Format_EnumWithNumericFormat_WritesNumber()
        {
            // Arrange
            SampleKind value = SampleKind.Beta;

            // Act
            var result = Utf8String.Format($"{value:d}");

            // Assert
            Assert.Equal("1", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - 列挙体に左詰めを適用する
        /// </summary>
        [Fact]
        public void Format_EnumLeftAligned_PadsTrailingSpaces()
        {
            // Arrange
            SampleKind value = SampleKind.Alpha;

            // Act
            var result = Utf8String.Format($"{value,-8}");

            // Assert
            Assert.Equal("Alpha   ", result.ToString());
        }

        #endregion

        #region bool

        /// <summary>
        /// AppendFormatted(bool) - true は True を出力する
        /// </summary>
        [Fact]
        public void Format_BoolTrue_WritesTrue()
        {
            // Arrange
            bool value = true;

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("True", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(bool) - false は False を出力する
        /// </summary>
        [Fact]
        public void Format_BoolFalse_WritesFalse()
        {
            // Arrange
            bool value = false;

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("False", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(bool) - 右詰めを適用する
        /// </summary>
        [Fact]
        public void Format_BoolRightAligned_PadsLeadingSpaces()
        {
            // Arrange
            bool value = false;

            // Act
            var result = Utf8String.Format($"{value,8}");

            // Assert
            Assert.Equal("   False", result.ToString());
        }

        #endregion

        #region 文字スパン

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 内容そのままを UTF-8 で出力する
        /// </summary>
        [Fact]
        public void Format_ReadOnlySpanOfChar_WritesContent()
        {
            // Arrange
            ReadOnlySpan<char> value = "span value";

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("span value", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 空のスパンは何も出力しない
        /// </summary>
        [Fact]
        public void Format_EmptyReadOnlySpanOfChar_AppendsNothing()
        {
            // Arrange
            ReadOnlySpan<char> value = default;

            // Act
            var result = Utf8String.Format($"[{value}]");

            // Assert
            Assert.Equal("[]", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 複数バイト文字を正しくエンコードする
        /// </summary>
        [Fact]
        public void Format_ReadOnlySpanOfChar_MultiByte_EncodesAsUtf8()
        {
            // Arrange
            ReadOnlySpan<char> value = "あいう";

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal(9, result.Length);
            Assert.Equal("あいう", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 右詰めを適用する
        /// </summary>
        [Fact]
        public void Format_ReadOnlySpanOfCharRightAligned_PadsLeadingSpaces()
        {
            // Arrange
            ReadOnlySpan<char> value = "abc";

            // Act
            var result = Utf8String.Format($"{value,8}");

            // Assert
            Assert.Equal("     abc", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 左詰めを適用する
        /// </summary>
        [Fact]
        public void Format_ReadOnlySpanOfCharLeftAligned_PadsTrailingSpaces()
        {
            // Arrange
            ReadOnlySpan<char> value = "abc";

            // Act
            var result = Utf8String.Format($"{value,-8}");

            // Assert
            Assert.Equal("abc     ", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - 左詰めは文字数ではなく文字数（サロゲート除外）で計算する
        /// </summary>
        [Fact]
        public void Format_ReadOnlySpanOfCharLeftAlignedMultiByte_PadsByCharCount()
        {
            // Arrange
            ReadOnlySpan<char> value = "あい";

            // Act
            var result = Utf8String.Format($"{value,-4}");

            // Assert
            Assert.Equal("あい  ", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(ReadOnlySpan&lt;char&gt;) - Span&lt;char&gt; も暗黙変換で同じオーバーロードを使う
        /// </summary>
        [Fact]
        public void Format_SpanOfChar_UsesReadOnlySpanOverload()
        {
            // Arrange
            char[] buffer = "mutable".ToCharArray();

            // Act
            var result = Utf8String.Format($"{buffer.AsSpan()}");

            // Assert
            Assert.Equal("mutable", result.ToString());
        }

        #endregion

        #region Null 許容値型

        /// <summary>
        /// AppendFormatted(object?) - 値を持つ Null 許容整数を出力する
        /// </summary>
        [Fact]
        public void Format_NullableIntWithValue_WritesValue()
        {
            // Arrange
            int? value = 42;

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("42", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - 値を持たない Null 許容整数は空になる
        /// </summary>
        [Fact]
        public void Format_NullableIntWithoutValue_AppendsNothing()
        {
            // Arrange
            int? value = null;

            // Act
            var result = Utf8String.Format($"[{value}]");

            // Assert
            Assert.Equal("[]", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - 値を持つ Null 許容整数に書式を適用する
        /// </summary>
        [Fact]
        public void Format_NullableIntWithValueAndFormat_AppliesFormat()
        {
            // Arrange
            int? value = 7;

            // Act
            var result = Utf8String.Format($"{value:D3}");

            // Assert
            Assert.Equal("007", result.ToString());
        }

        /// <summary>
        /// AppendFormatted(object?) - 値を持つ Null 許容 DateTime を出力する
        /// </summary>
        [Fact]
        public void Format_NullableDateTimeWithValue_WritesValue()
        {
            // Arrange
            DateTime? value = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

            // Act
            var result = Utf8String.Format($"{value:yyyy-MM-dd}");

            // Assert
            Assert.Equal("2026-01-02", result.ToString());
        }

        #endregion

        #region 既存オーバーロードの回帰確認

        /// <summary>
        /// 既存の型 - int は IUtf8SpanFormattable のオーバーロードを使い書式を適用する
        /// </summary>
        [Fact]
        public void Format_Int_StillUsesUtf8SpanFormattableOverload()
        {
            // Arrange & Act
            var result = Utf8String.Format($"{1234:D6}");

            // Assert
            Assert.Equal("001234", result.ToString());
        }

        /// <summary>
        /// 既存の型 - string は string? のオーバーロードを使い書式を適用する
        /// </summary>
        [Fact]
        public void Format_String_StillUsesStringOverload()
        {
            // Arrange
            string value = "abc";

            // Act
            var result = Utf8String.Format($"{value,6}");

            // Assert
            Assert.Equal("   abc", result.ToString());
        }

        /// <summary>
        /// 既存の型 - char は IUtf8SpanFormattable のオーバーロードを使う
        /// </summary>
        [Fact]
        public void Format_Char_StillWorks()
        {
            // Arrange
            char value = 'x';

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// 既存の型 - Guid は IUtf8SpanFormattable のオーバーロードを使う
        /// </summary>
        [Fact]
        public void Format_Guid_StillWorks()
        {
            // Arrange
            var value = Guid.Parse("11112222-3333-4444-5555-666677778888");

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("11112222-3333-4444-5555-666677778888", result.ToString());
        }

        /// <summary>
        /// 既存の型 - Utf8StringSpan は IUtf8SpanFormattable のオーバーロードを使う
        /// </summary>
        [Fact]
        public void Format_Utf8StringSpan_StillWorks()
        {
            // Arrange
            Utf8StringSpan value = "span"u8;

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("span", result.ToString());
        }

        /// <summary>
        /// 既存の型 - Utf8StringMemory は IUtf8SpanFormattable のオーバーロードを使う
        /// </summary>
        [Fact]
        public void Format_Utf8StringMemory_StillWorks()
        {
            // Arrange
            Utf8StringMemory value = Utf8String.Convert("memory");

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("memory", result.ToString());
        }

        /// <summary>
        /// 既存の型 - Utf8StringSequence は IUtf8SpanFormattable のオーバーロードを使う
        /// </summary>
        [Fact]
        public void Format_Utf8StringSequence_StillWorks()
        {
            // Arrange
            Utf8StringSequence value = new Utf8StringSequence(new byte[] { (byte)'s', (byte)'e', (byte)'q' });

            // Act
            var result = Utf8String.Format($"{value}");

            // Assert
            Assert.Equal("seq", result.ToString());
        }

        /// <summary>
        /// 既存の型 - 複合書式で新しい型と既存の型を混在させる
        /// </summary>
        [Fact]
        public void Format_MixedNewAndExistingTypes_AllRender()
        {
            // Arrange
            object boxed = 10;
            bool flag = true;
            ReadOnlySpan<char> text = "ok";
            SampleKind kind = SampleKind.Alpha;
            int? count = 3;

            // Act
            var result = Utf8String.Format($"{boxed}|{flag}|{text}|{kind}|{count}|{255:X}");

            // Assert
            Assert.Equal("10|True|ok|Alpha|3|FF", result.ToString());
        }

        #endregion

        #region カルチャ

        /// <summary>
        /// AppendFormatted(object?) - 書式プロバイダーは null（カルチャ依存）で渡される
        /// </summary>
        [Fact]
        public void Format_ObjectFormattable_UsesNullFormatProvider()
        {
            // Arrange
            object value = 1234.5;
            string expected = string.Format(CultureInfo.CurrentCulture, "{0:0.00}", value);

            // Act
            var result = Utf8String.Format($"{value:0.00}");

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        #endregion
    }
}
