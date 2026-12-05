using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.EndsWith メソッドの単体テスト
    /// </summary>
    public class EndsWithTests
    {
        #region bool EndsWith(this Utf8StringMemory self, byte value)

        /// <summary>
        /// EndsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_IntByte_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾バイトが一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_IntByte_LastByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾バイトが一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_IntByte_LastByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'x';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 単一バイトで一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_IntByte_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一バイトで一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_IntByte_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'b';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：0 を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_IntByte_ValueZero_MatchesWhenLastByteIsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 0 };
            var memory = new Utf8StringMemory(input);
            byte value = 0;

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：255 を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_IntByte_ValueMaxByte_MatchesWhenLastByteIs255()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        #endregion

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

        #region bool EndsWith(this Utf8StringMemory self, char value)

        /// <summary>
        /// EndsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_LastCharMatchesAscii_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'c';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_LastCharNotMatchesAscii_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'x';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾文字が一致する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_LastCharMatchesMultiByte_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            char value = 'お';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一文字で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_SingleCharMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一文字で一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_SingleCharNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            char value = 'b';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：NULL 文字を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_ValueNullChar_MatchesWhenLastCharIsNull()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 0 };
            var memory = new Utf8StringMemory(input);
            char value = '\0';

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最大 Unicode 文字を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Char_ValueMaxUnicode_MatchesWhenLastCharIsMax()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', char.MaxValue });
            var memory = new Utf8StringMemory(input);
            char value = char.MaxValue;

            // Act
            var result = memory.EndsWith(value);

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

        #region bool EndsWith(this Utf8StringMemory self, Rune value)

        /// <summary>
        /// EndsWith - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Rune('a');

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致する場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_LastRuneMatchesAscii_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('c');

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致しない場合（ASCII）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_LastRuneNotMatchesAscii_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('x');

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 末尾 Rune が一致する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_LastRuneMatchesMultiByte_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('お');

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一 Rune で一致する場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_SingleRuneMatches_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('a');

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 単一 Rune で一致しない場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_SingleRuneNotMatches_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            var value = new Rune('b');

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最小 Rune を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_ValueMinRune_MatchesWhenLastRuneIsMin()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', '\0' });
            var memory = new Utf8StringMemory(input);
            var value = new Rune(0);

            // Act
            var result = memory.EndsWith(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// EndsWith - 境界値：最大 Rune を指定した場合
        /// </summary>
        [Fact]
        public void EndsWith_Utf8StringMemory_Rune_ValueMaxRune_MatchesWhenLastRuneIsMax()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(new char[] { 'a', 'b', char.MaxValue });
            var memory = new Utf8StringMemory(input);
            var value = new Rune(char.MaxValue);

            // Act
            var result = memory.EndsWith(value);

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
    }
}
