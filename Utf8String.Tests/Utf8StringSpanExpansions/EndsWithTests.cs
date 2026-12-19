// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringExpansions.EndsWith メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_EndsWithTests
    {
        #region bool EndsWith(this Utf8StringSpan self, byte value)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_IntByte_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input.AsSpan());
            byte value = (byte)'a';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾バイトが一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_IntByte_LastByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input.AsSpan());
            byte value = (byte)'c';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾バイトが一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_IntByte_LastByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input.AsSpan());
            byte value = (byte)'x';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_IntByte_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input.AsSpan());
            byte value = (byte)'a';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_IntByte_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input.AsSpan());
            byte value = (byte)'b';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：0 を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_IntByte_ValueZero_MatchesWhenLastByteIsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 0 };
            var span = new Utf8StringSpan(input.AsSpan());
            byte value = 0;

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：255 を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_IntByte_ValueMaxByte_MatchesWhenLastByteIs255()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var span = new Utf8StringSpan(input.AsSpan());
            byte value = 255;

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan self, char value)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input.AsSpan());
            char value = 'a';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_LastCharMatchesAscii_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input.AsSpan());
            char value = 'c';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_LastCharNotMatchesAscii_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input.AsSpan());
            char value = 'x';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_LastCharMatchesMultiByte_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input.AsSpan());
            char value = 'お';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一文字で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_SingleCharMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var span = new Utf8StringSpan(input.AsSpan());
            char value = 'a';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一文字で一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_SingleCharNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var span = new Utf8StringSpan(input.AsSpan());
            char value = 'b';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：NULL 文字を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_ValueNullChar_MatchesWhenLastCharIsNull()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 0 };
            var span = new Utf8StringSpan(input.AsSpan());
            char value = '\0';

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最大 Unicode 文字を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Char_ValueMaxUnicode_MatchesWhenLastCharIsMax()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', char.MaxValue });
            var span = new Utf8StringSpan(input.AsSpan());
            char value = char.MaxValue;

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan self, Rune value)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune('a');

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_LastRuneMatchesAscii_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune('c');

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_LastRuneNotMatchesAscii_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune('x');

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_LastRuneMatchesMultiByte_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune('お');

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一 Rune で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_SingleRuneMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune('a');

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一 Rune で一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_SingleRuneNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune('b');

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最小 Rune を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_ValueMinRune_MatchesWhenLastRuneIsMin()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', '\0' });
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune('\0');

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最大 Rune を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Rune_ValueMaxRune_MatchesWhenLastRuneIsMax()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', char.MaxValue });
            var span = new Utf8StringSpan(input.AsSpan());
            var value = new Rune(char.MaxValue);

            // Act
            var result = span.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_EmptySource_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input.AsSpan());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_EndMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_EndNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 完全一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_FullyMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 多バイト文字で末尾が一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_MultiByteEndMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("えお"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // 'えお' は 6 バイト（3 バイト×2）
        }

        /// <summary>
        /// EndsWith - 大文字小文字を無視して一致する場合（InvariantCulture）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_IgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 大文字小文字を無視して一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_IgnoreCaseNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("XYZ"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あİbcİ"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = source.EndsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result); // 末尾の 'İ' に一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 境界値：1 バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(new byte[] { (byte)'c' });
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_SourceSingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringMemory(new byte[] { (byte)'c' });
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_CompareInfo_CompareOptions_SourceSingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringMemory(new byte[] { (byte)'d' });
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_EmptySource_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input.AsSpan());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_EndMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("def"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_EndNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 完全一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_FullyMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 多バイト文字で末尾が一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_MultiByteEndMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("えお"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // 'えお' は 6 バイト（3 バイト×2）
        }

        /// <summary>
        /// EndsWith - 大文字小文字を無視して一致する場合（InvariantCulture）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_IgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("DEF"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 大文字小文字を無視して一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_IgnoreCaseNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("XYZ"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あİbcİ"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                int matchLength;
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = source.EndsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result); // 末尾の 'İ' に一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 境界値：1 バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(new byte[] { (byte)'c' });
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_SourceSingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSequence(new byte[] { (byte)'c' });
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_CompareInfo_CompareOptions_SourceSingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSequence(new byte[] { (byte)'d' });
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_EmptySource_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input.AsSpan());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc").AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_EndMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("def").AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_EndNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz").AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 完全一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_FullyMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc").AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Array.Empty<byte>().AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 多バイト文字で末尾が一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_MultiByteEndMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あいうえお"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("えお").AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // 'えお' は 6 バイト（3 バイト×2）
        }

        /// <summary>
        /// EndsWith - 大文字小文字を無視して一致する場合（InvariantCulture）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_IgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("DEF").AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 大文字小文字を無視して一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_IgnoreCaseNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("XYZ").AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あİbcİ"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("i").AsSpan());
                int matchLength;
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = source.EndsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result); // 末尾の 'İ' に一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 境界値：1 バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(new byte[] { (byte)'c' }.AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_SourceSingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSpan(new byte[] { (byte)'c' }.AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_CompareInfo_CompareOptions_SourceSingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSpan(new byte[] { (byte)'d' }.AsSpan());
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_EmptySource_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input.AsSpan());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_EndMatches_Ordinal_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("def"));
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_EndNotMatches_Ordinal_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致する場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_EndMatchesOrdinalIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("DEF"));
            int matchLength;
            var comparisonType = StringComparison.OrdinalIgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致しない場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_EndNotMatchesOrdinalIgnoreCase_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var comparisonType = StringComparison.OrdinalIgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcİdefİ"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.EndsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result); // 末尾の 'İ' に一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 境界値：1 バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(new byte[] { (byte)'c' });
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_SourceSingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringMemory(new byte[] { (byte)'c' });
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringMemory_OutInt_StringComparison_SourceSingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringMemory(new byte[] { (byte)'d' });
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_EmptySource_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input.AsSpan());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_EndMatches_Ordinal_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("def"));
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_EndNotMatches_Ordinal_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致する場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_EndMatchesOrdinalIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("DEF"));
            int matchLength;
            var comparisonType = StringComparison.OrdinalIgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致しない場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_EndNotMatchesOrdinalIgnoreCase_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var comparisonType = StringComparison.OrdinalIgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcİdefİ"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.EndsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result); // 末尾の 'İ' に一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 境界値：1 バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(new byte[] { (byte)'c' });
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_SourceSingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSequence(new byte[] { (byte)'c' });
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSequence_OutInt_StringComparison_SourceSingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSequence(new byte[] { (byte)'d' });
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSpan source, in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// EndsWith - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_EmptySource_ReturnsFalse()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var source = new Utf8StringSpan(input.AsSpan());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc").AsSpan());
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_EndMatches_Ordinal_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("def").AsSpan());
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_EndNotMatches_Ordinal_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz").AsSpan());
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致する場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_EndMatchesOrdinalIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("DEF").AsSpan());
            int matchLength;
            var comparisonType = StringComparison.OrdinalIgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致しない場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_EndNotMatchesOrdinalIgnoreCase_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz").AsSpan());
            int matchLength;
            var comparisonType = StringComparison.OrdinalIgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcİdefİ"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("i").AsSpan());
                int matchLength;

                // Act
                var result = source.EndsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result); // 末尾の 'İ' に一致
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 境界値：1 バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(new byte[] { (byte)'c' }.AsSpan());
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_SourceSingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSpan(new byte[] { (byte)'c' }.AsSpan());
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：ソースが 1 バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSpan_Utf8StringSpan_OutInt_StringComparison_SourceSingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSpan(new byte[] { (byte)'c' });
            var value = new Utf8StringSpan(new byte[] { (byte)'d' }.AsSpan());
            int matchLength;
            var comparisonType = StringComparison.Ordinal;

            // Act
            var result = source.EndsWith(in value, out matchLength, comparisonType);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

    }
}
