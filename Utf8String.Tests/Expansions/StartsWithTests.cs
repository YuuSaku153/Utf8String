using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.StartsWith メソッドの単体テスト
    /// </summary>
    public class StartsWithTests
    {
        #region bool StartsWith(this Utf8StringMemory self, byte value)

        /// <summary>
        /// StartsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_IntByte_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 先頭バイトが一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_IntByte_FirstByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 先頭バイトが一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_IntByte_FirstByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'x';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_IntByte_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_IntByte_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 境界値 0 を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_IntByte_ZeroValue_MatchesIfFirstByteIsZero()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            byte value = 0;

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 境界値 255 を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_IntByte_MaxByteValue_MatchesIfFirstByteIs255()
        {
            // Arrange
            var input = new byte[] { 255, (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSequence self, byte value)

        /// <summary>
        /// StartsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_IntByte_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 先頭バイトが一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_IntByte_FirstByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'a';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 先頭バイトが一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_IntByte_FirstByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'x';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_IntByte_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'a';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_IntByte_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'b';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        #endregion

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

        #region bool StartsWith(this Utf8StringMemory self, char value)

        /// <summary>
        /// StartsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Char_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Char_AsciiCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Char_AsciiCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'x';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Char_JapaneseCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            char value = 'あ';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Char_JapaneseCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            char value = 'か';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 境界値：最小 Unicode 文字 (U+0000) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Char_MinUnicodeCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { 0 };
            var memory = new Utf8StringMemory(input);
            char value = '\0';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 境界値：最大 ASCII 文字で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Char_MaxAsciiCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("\x7F");
            var memory = new Utf8StringMemory(input);
            char value = '\x7F';

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSequence self, char value)

        /// <summary>
        /// StartsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Char_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Char_AsciiCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'a';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Char_AsciiCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'x';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Char_JapaneseCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            char value = 'あ';

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Char_JapaneseCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            char value = 'か';

            // Act
            var result = sequence.StartsWith(value);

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

        #region bool StartsWith(this Utf8StringMemory self, Rune value)

        /// <summary>
        /// StartsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Rune_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字 (Rune) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Rune_AsciiCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字 (Rune) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Rune_AsciiCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('x');

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Rune_JapaneseCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('あ');

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Rune_JapaneseCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('か');

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 境界値：最大 Unicode 文字 (U+10FFFF) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Rune_MaxUnicodeCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("\U0010FFFF"); // U+10FFFF
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0x10FFFF);

            // Act
            var result = memory.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSequence self, Rune value)

        /// <summary>
        /// StartsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Rune_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字 (Rune) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Rune_AsciiCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('a');

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - ASCII 文字 (Rune) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Rune_AsciiCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('x');

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Rune_JapaneseCharacterMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('あ');

            // Act
            var result = sequence.StartsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - 多バイト文字 (日本語) で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Rune_JapaneseCharacterNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            var value = new Rune('か');

            // Act
            var result = sequence.StartsWith(value);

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

        #region bool StartsWith(this Utf8StringMemory self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で部分一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_OrdinalPartialMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_CurrentCultureIgnoreCaseNotMatches_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - InvariantCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSequence_StringComparison_InvariantCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringMemory self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSpan_StringComparison_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSpan_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSpan_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSpan_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringSpan_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringMemory self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringMemory_StringComparison_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringMemory_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringMemory_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringMemory_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringMemory_Utf8StringMemory_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = memory.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSequence self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringMemory_StringComparison_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringMemory_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringMemory_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringMemory_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringMemory_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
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

        #region bool StartsWith(this Utf8StringSequence self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSequence_StringComparison_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSequence_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSequence_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSequence_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSequence_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で完全一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSequence_StringComparison_OrdinalExactMatches_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool StartsWith(this Utf8StringSequence self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// StartsWith - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSpan_StringComparison_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - 空の比較値を指定した場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSpan_StringComparison_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var value = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSpan_StringComparison_OrdinalMatches_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// StartsWith - Ordinal 比較で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSpan_StringComparison_OrdinalNotMatches_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// StartsWith - CurrentCulture 比較で大文字小文字を無視して一致する場合
        /// </summary>
        [Fact]
        public void StartsWith_Utf8StringSequence_Utf8StringSpan_StringComparison_CurrentCultureIgnoreCaseMatches_ReturnsTrue()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("ABCDEF"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = sequence.StartsWith(value, StringComparison.CurrentCultureIgnoreCase);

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
    }
}
