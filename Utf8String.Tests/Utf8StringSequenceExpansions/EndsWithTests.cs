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
    public class Utf8StringSequenceExpansions_EndsWithTests
    {
        #region bool EndsWith(this Utf8StringSequence self, byte value)

        /// <summary>
        /// EndsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_IntByte_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾バイトが一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_IntByte_LastByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'c';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾バイトが一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_IntByte_LastByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'x';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_IntByte_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'a';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_IntByte_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'b';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：0 を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_IntByte_ValueZero_MatchesWhenLastByteIsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 0 };
            var sequence = new Utf8StringSequence(input);
            byte value = 0;

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：255 を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_IntByte_ValueMaxByte_MatchesWhenLastByteIs255()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var sequence = new Utf8StringSequence(input);
            byte value = 255;

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSequence self, char value)

        /// <summary>
        /// EndsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_LastCharMatchesAscii_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'c';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_LastCharNotMatchesAscii_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'x';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_LastCharMatchesMultiByte_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            char value = 'お';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一文字で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_SingleCharMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            char value = 'a';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一文字で一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_SingleCharNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            char value = 'b';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：NULL 文字を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_ValueNullChar_MatchesWhenLastCharIsNull()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 0 };
            var sequence = new Utf8StringSequence(input);
            char value = '\0';

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最大 Unicode 文字を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Char_ValueMaxUnicode_MatchesWhenLastCharIsMax()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', char.MaxValue });
            var sequence = new Utf8StringSequence(input);
            char value = char.MaxValue;

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSequence self, Rune value)

        /// <summary>
        /// EndsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_LastRuneMatchesAscii_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('c');

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_LastRuneNotMatchesAscii_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('x');

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_LastRuneMatchesMultiByte_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('お');

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一 Rune で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_SingleRuneMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('a');

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一 Rune で一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_SingleRuneNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('b');

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最小 Rune を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_ValueMinRune_MatchesWhenLastRuneIsMin()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', '\0' });
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('\0');

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最大 Rune を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Rune_ValueMaxRune_MatchesWhenLastRuneIsMax()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', char.MaxValue });
            var sequence = new Utf8StringSequence(input);
            var value = new Rune(char.MaxValue);

            // Act
            var result = sequence.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool EndsWith(this Utf8StringSequence source, in Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// EndsWith - 空のソースと空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_EmptySourceAndEmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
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
        /// EndsWith - 末尾が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesAscii_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesNotMatchesAscii_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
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
        /// EndsWith - 末尾が一致する場合（多バイト文字：日本語）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesMultiByteJapanese_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("世界"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // '世界' は 6 バイト（各文字 3 バイト）
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合（大文字小文字無視：InvariantCultureIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesIgnoreCase_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO WORLD"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("helloİ"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = source.EndsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result);
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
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
        /// EndsWith - ソースが値より短い場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_SourceShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hi"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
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
        /// EndsWith - ソースと値が完全に一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_SourceEqualsValue_ReturnsTrueWithFullMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_SingleByteMatches_ReturnsTrueWithMatchLengthOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringMemory(new byte[] { (byte)'o' });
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
        /// EndsWith - 境界値：単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_SingleByteNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringMemory(new byte[] { (byte)'x' });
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
        /// EndsWith - 境界値：ソースが空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_CompareInfo_CompareOptions_EmptySource_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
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

        #region bool EndsWith(this Utf8StringSequence source, in Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// EndsWith - 空のソースと空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_EmptySourceAndEmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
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
        /// EndsWith - 末尾が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesAscii_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesNotMatchesAscii_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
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
        /// EndsWith - 末尾が一致する場合（多バイト文字：日本語）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesMultiByteJapanese_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // '世界' は 6 バイト（各文字 3 バイト）
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合（大文字小文字無視：InvariantCultureIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesIgnoreCase_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO WORLD"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("helloİ"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                int matchLength;
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = source.EndsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result);
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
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
        /// EndsWith - ソースが値より短い場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_SourceShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hi"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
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
        /// EndsWith - ソースと値が完全に一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_SourceEqualsValue_ReturnsTrueWithFullMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_SingleByteMatches_ReturnsTrueWithMatchLengthOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSequence(new byte[] { (byte)'o' });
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
        /// EndsWith - 境界値：単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_SingleByteNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSequence(new byte[] { (byte)'x' });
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
        /// EndsWith - 境界値：ソースが空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_CompareInfo_CompareOptions_EmptySource_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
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

        #region bool EndsWith(this Utf8StringSequence source, in Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// EndsWith - 空のソースと空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_EmptySourceAndEmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSpan(Array.Empty<byte>());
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
        /// EndsWith - 末尾が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesAscii_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesNotMatchesAscii_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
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
        /// EndsWith - 末尾が一致する場合（多バイト文字：日本語）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesMultiByteJapanese_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは世界"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(6, matchLength); // '世界' は 6 バイト（各文字 3 バイト）
        }

        /// <summary>
        /// EndsWith - 末尾が一致する場合（大文字小文字無視：InvariantCultureIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_LastBytesMatchesIgnoreCase_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO WORLD"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("helloİ"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                int matchLength;
                var compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                var options = CompareOptions.IgnoreCase;

                // Act
                var result = source.EndsWith(in value, out matchLength, compareInfo, options);

                // Assert
                Assert.True(result);
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 空の値を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(Array.Empty<byte>());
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
        /// EndsWith - ソースが値より短い場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_SourceShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hi"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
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
        /// EndsWith - ソースと値が完全に一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_SourceEqualsValue_ReturnsTrueWithFullMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var result = source.EndsWith(in value, out matchLength, compareInfo, options);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_SingleByteMatches_ReturnsTrueWithMatchLengthOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(new byte[] { (byte)'o' });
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
        /// EndsWith - 境界値：単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_SingleByteNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(new byte[] { (byte)'x' });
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
        /// EndsWith - 境界値：ソースが空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_CompareInfo_CompareOptions_EmptySource_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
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

        #region bool EndsWith(in this Utf8StringSequence source, in Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// EndsWith - 末尾が一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_Ordinal_LastBytesMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_Ordinal_LastBytesNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致する場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_OrdinalIgnoreCase_LastBytesMatchesIgnoreCase_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello WORLD"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致しない場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_OrdinalIgnoreCase_LastBytesNotMatchesIgnoreCase_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello İworld"));
                var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("iworld"));
                int matchLength;

                // Act
                var result = source.EndsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result);
                Assert.Equal(7, matchLength); // 'İworld' は 7 バイト（'İ'=2 バイト + 'world'=5 バイト）
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 値が空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースが値より短い場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_SourceShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hi"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースと値が等しい場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_SourceEqualsValue_ReturnsTrueWithFullMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_SingleByteMatches_ReturnsTrueWithMatchLengthOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringMemory(new byte[] { (byte)'o' });
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_SingleByteNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringMemory(new byte[] { (byte)'x' });
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースが空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringMemory_OutIntMatchLength_StringComparison_EmptySource_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region bool EndsWith(in this Utf8StringSequence source, in Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// EndsWith - 末尾が一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_Ordinal_LastBytesMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_Ordinal_LastBytesNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致する場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_OrdinalIgnoreCase_LastBytesMatchesIgnoreCase_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello WORLD"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致しない場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_OrdinalIgnoreCase_LastBytesNotMatchesIgnoreCase_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello İworld"));
                var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("iworld"));
                int matchLength;

                // Act
                var result = source.EndsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result);
                Assert.Equal(7, matchLength); // 'İworld' は 7 バイト（'İ'=2 バイト + 'world'=5 バイト）
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 値が空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースが値より短い場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_SourceShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hi"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースと値が等しい場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_SourceEqualsValue_ReturnsTrueWithFullMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_SingleByteMatches_ReturnsTrueWithMatchLengthOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSequence(new byte[] { (byte)'o' });
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_SingleByteNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSequence(new byte[] { (byte)'x' });
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースが空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSequence_OutIntMatchLength_StringComparison_EmptySource_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

        #region bool EndsWith(in this Utf8StringSequence source, in Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// EndsWith - 末尾が一致する場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_Ordinal_LastBytesMatches_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が一致しない場合（Ordinal）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_Ordinal_LastBytesNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致する場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_OrdinalIgnoreCase_LastBytesMatchesIgnoreCase_ReturnsTrueWithCorrectMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello WORLD"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("world"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 末尾が大文字小文字を無視して一致しない場合（OrdinalIgnoreCase）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_OrdinalIgnoreCase_LastBytesNotMatchesIgnoreCase_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello world"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello İworld"));
                var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("iworld"));
                int matchLength;

                // Act
                var result = source.EndsWith(in value, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.True(result);
                Assert.Equal(7, matchLength); // 'İworld' は 7 バイト（'İ'=2 バイト + 'world'=5 バイト）
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// EndsWith - 値が空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_EmptyValue_ReturnsTrueWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースが値より短い場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_SourceShorterThanValue_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hi"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースと値が等しい場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_SourceEqualsValue_ReturnsTrueWithFullMatchLength()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_SingleByteMatches_ReturnsTrueWithMatchLengthOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(new byte[] { (byte)'o' });
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
            Assert.Equal(1, matchLength);
        }

        /// <summary>
        /// EndsWith - 境界値：単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_SingleByteNotMatches_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            var value = new Utf8StringSpan(new byte[] { (byte)'x' });
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// EndsWith - ソースが空の場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringSequence_Utf8StringSpan_OutIntMatchLength_StringComparison_EmptySource_ReturnsFalseWithMatchLengthZero()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = source.EndsWith(in value, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
            Assert.Equal(0, matchLength);
        }

        #endregion

    }
}
