// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.StartsWith メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_StartsWithTests
    {
        #region bool StartsWith(this Utf8StringSpan self, byte value)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_IntByte_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 先頭バイトが一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_IntByte_FirstByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 先頭バイトが一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_IntByte_FirstByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'x';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_IntByte_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_IntByte_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'b';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSpan self, char value)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Char_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            char value = 'a';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Char_AsciiCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            char value = 'a';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Char_AsciiCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            char value = 'x';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Char_JapaneseCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input);
            char value = 'あ';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Char_JapaneseCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input);
            char value = 'か';

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSpan self, Rune value)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Rune_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var value = new Rune('a');

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字 (Rune) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Rune_AsciiCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var value = new Rune('a');

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字 (Rune) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Rune_AsciiCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var value = new Rune('x');

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Rune_JapaneseCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input);
            var value = new Rune('あ');

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Rune_JapaneseCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input);
            var value = new Rune('か');

            // Act
            var result = span.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSpan self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSpan self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSpan self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で完全一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OrdinalExactMatches_ReturnsTrue()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = span.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(in this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_EmptySpan_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Array.Empty<byte>());
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_OrdinalMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_OrdinalNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_CurrentCultureIgnoreCaseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_CurrentCultureNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 日本語文字で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_JapaneseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("あい"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // 'あい' は 6 バイト (3 バイト×2)
        }

        /// <summary>
        /// StartsWith - 日本語文字で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_JapaneseNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("かき"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("İabc"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.IgnoreCase;
                int matchLength;

                // Act
                var result = span.StartsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result); // 'İ' は 'i' と大文字小文字無視で一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// StartsWith - 部分一致の場合、一致したバイト数を正しく返す
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_PartialMatch_ReturnsCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefghij"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - スパンが値より短い場合、false を返し matchLength は 0
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_SpanShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefghij"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 完全一致の場合、true を返し matchLength は値の全长
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_CompareInfo_CompareOptions_ExactMatch_ReturnsTrueWithFullLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region bool StartsWith(in this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_EmptySpan_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Array.Empty<byte>());
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_OrdinalMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_OrdinalNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_CurrentCultureIgnoreCaseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_CurrentCultureNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 日本語文字で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_JapaneseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("あい"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // 'あい' は 6 バイト (3 バイト×2)
        }

        /// <summary>
        /// StartsWith - 日本語文字で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_JapaneseNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("かき"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("İabc"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.IgnoreCase;
                int matchLength;

                // Act
                var result = span.StartsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result); // 'İ' は 'i' と大文字小文字無視で一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// StartsWith - 部分一致の場合、一致したバイト数を正しく返す
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_PartialMatch_ReturnsCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdefghij"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - スパンが値より短い場合、false を返し matchLength は 0
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_SpanShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdefghij"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 完全一致の場合、true を返し matchLength は値の全长
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_CompareInfo_CompareOptions_ExactMatch_ReturnsTrueWithFullLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region bool StartsWith(in this Utf8StringSpan source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_EmptySpan_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Array.Empty<byte>());
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_OrdinalMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_OrdinalNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_CurrentCultureIgnoreCaseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_CurrentCultureNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 日本語文字で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_JapaneseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("あい"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // 'あい' は 6 バイト (3 バイト×2)
        }

        /// <summary>
        /// StartsWith - 日本語文字で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_JapaneseNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("かき"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("İabc"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.IgnoreCase;
                int matchLength;

                // Act
                var result = span.StartsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result); // 'İ' は 'i' と大文字小文字無視で一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// StartsWith - 部分一致の場合、一致したバイト数を正しく返す
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_PartialMatch_ReturnsCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdefghij"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - スパンが値より短い場合、false を返し matchLength は 0
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_SpanShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdefghij"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 完全一致の場合、true を返し matchLength は値の全长
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_CompareInfo_CompareOptions_ExactMatch_ReturnsTrueWithFullLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions options = CompareOptions.Ordinal;
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region bool StartsWith(in this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_EmptySpan_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_OrdinalMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_OrdinalNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_CurrentCultureIgnoreCaseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_CurrentCultureNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("XYZ"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 日本語で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_JapaneseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.True(result);
            Assert.Equal(15, matchLength); // "こんにちは" は 15 バイト (3 バイト × 5 文字)
        }

        /// <summary>
        /// StartsWith - 日本語で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_JapaneseNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("さようなら"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("İabc"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result); // 'İ' は 'i' と一致 (カルチャー依存)
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// StartsWith - 部分一致の場合、正しい matchLength を返す
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_PartialMatch_ReturnsCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcd"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// StartsWith - スパンが値より短い場合、false を返し matchLength は 0
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_SpanShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdefghij"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 完全一致の場合、true を返し matchLength は値の全长
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringMemory_StringComparison_OutMatchLength_ExactMatch_ReturnsTrueWithFullLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region bool StartsWith(in this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_EmptySpan_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_OrdinalMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_OrdinalNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_CurrentCultureIgnoreCaseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_CurrentCultureNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 日本語で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_JapaneseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.True(result);
            Assert.Equal(15, matchLength); // "こんにちは" は 15 バイト (3 バイト × 5 文字)
        }

        /// <summary>
        /// StartsWith - 日本語で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_JapaneseNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("さようなら"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("İabc"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result); // 'İ' は 'i' と一致 (カルチャー依存)
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// StartsWith - 部分一致の場合、正しい matchLength を返す
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_PartialMatch_ReturnsCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcd"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// StartsWith - スパンが値より短い場合、false を返し matchLength は 0
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_SpanShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdefghij"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 完全一致の場合、true を返し matchLength は値の全长
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSequence_StringComparison_OutMatchLength_ExactMatch_ReturnsTrueWithFullLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        #endregion

        #region bool StartsWith(in this Utf8StringSpan source, in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_EmptySpan_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_OrdinalMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_OrdinalNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_CurrentCultureIgnoreCaseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_CurrentCultureNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 日本語で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_JapaneseMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.True(result);
            Assert.Equal(15, matchLength); // "こんにちは" は 15 バイト (3 バイト × 5 文字)
        }

        /// <summary>
        /// StartsWith - 日本語で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_JapaneseNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("さようなら"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCulture);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("İabc"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = span.StartsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result); // 'İ' は 'i' と一致 (カルチャー依存)
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// StartsWith - 部分一致の場合、正しい matchLength を返す
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_PartialMatch_ReturnsCorrectMatchLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcd"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// StartsWith - スパンが値より短い場合、false を返し matchLength は 0
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_SpanShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdefghij"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// StartsWith - 完全一致の場合、true を返し matchLength は値の全长
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSpan_Utf8StringSpan_StringComparison_OutMatchLength_ExactMatch_ReturnsTrueWithFullLength()
        {
            // Arrange
            var span = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.StartsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        #endregion

    }
}
