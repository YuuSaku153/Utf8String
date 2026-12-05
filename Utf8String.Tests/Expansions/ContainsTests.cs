using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.Contains メソッドの単体テスト
    /// </summary>
    public class ContainsTests
    {
        #region bool Contains(this Utf8StringMemory self, byte value)

        /// <summary>
        /// Contains - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_ValueAtStart_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'a';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_ValueInMiddle_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_ValueAtEnd_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'c';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            byte value = (byte)'z';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 0 値を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_ZeroValue_ReturnsCorrectResult()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            byte value = 0;

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 255 値を指定した場合（境界値）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_MaxByteValue_ReturnsCorrectResult()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'b' };
            var memory = new Utf8StringMemory(input);
            byte value = 255;

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSequence self, byte value)

        /// <summary>
        /// Contains - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_ValueAtStart_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'a';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_ValueInMiddle_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'c';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_ValueAtEnd_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'c';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            byte value = (byte)'z';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 0 値を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_ZeroValue_ReturnsCorrectResult()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var sequence = new Utf8StringSequence(input);
            byte value = 0;

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 255 値を指定した場合（境界値）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_MaxByteValue_ReturnsCorrectResult()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'b' };
            var sequence = new Utf8StringSequence(input);
            byte value = 255;

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSpan self, byte value)

        /// <summary>
        /// Contains - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            byte value = (byte)'a';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_ValueAtStart_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_ValueInMiddle_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_ValueAtEnd_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索値が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'z';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 0 値を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_ZeroValue_ReturnsCorrectResult()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var span = new Utf8StringSpan(input);
            byte value = 0;

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 255 値を指定した場合（境界値）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_MaxByteValue_ReturnsCorrectResult()
        {
            // Arrange
            var input = new byte[] { (byte)'a', 255, (byte)'b' };
            var span = new Utf8StringSpan(input);
            byte value = 255;

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringMemory self, char value)

        /// <summary>
        /// Contains - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Char_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Char_AsciiValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'b';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 日本語文字が存在する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Char_JapaneseValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            char value = 'い';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 文字が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Char_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'z';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭のバイトを持つ文字を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Char_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'a';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾のバイトを持つ文字を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Char_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            char value = 'c';

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSequence self, char value)

        /// <summary>
        /// Contains - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Char_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Char_AsciiValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'b';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 日本語文字が存在する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Char_JapaneseValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            char value = 'い';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 文字が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Char_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'z';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭のバイトを持つ文字を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Char_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'a';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾のバイトを持つ文字を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Char_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            char value = 'c';

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSpan self, char value)

        /// <summary>
        /// Contains - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Char_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            char value = 'a';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - ASCII 文字が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Char_AsciiValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            char value = 'b';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 日本語文字が存在する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Char_JapaneseValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input);
            char value = 'い';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 文字が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Char_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            char value = 'z';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭のバイトを持つ文字を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Char_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            char value = 'a';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾のバイトを持つ文字を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Char_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            char value = 'c';

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringMemory self, Rune value)

        /// <summary>
        /// Contains - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Rune_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            Rune value = new Rune('a');

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - ASCII 文字 (Rune) が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Rune_AsciiValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            Rune value = new Rune('b');

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 日本語文字 (Rune) が存在する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Rune_JapaneseValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var memory = new Utf8StringMemory(input);
            Rune value = new Rune('い');

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 文字 (Rune) が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Rune_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            Rune value = new Rune('z');

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 絵文字 (Rune) が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Rune_EmoteValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var memory = new Utf8StringMemory(input);
            Rune value = new Rune(0x1F600); // 😀

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 先頭の文字 (Rune) を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Rune_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            Rune value = new Rune('a');

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾の文字 (Rune) を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Rune_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var memory = new Utf8StringMemory(input);
            Rune value = new Rune('c');

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSequence self, Rune value)

        /// <summary>
        /// Contains - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Rune_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            Rune value = new Rune('a');

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - ASCII 文字 (Rune) が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Rune_AsciiValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            Rune value = new Rune('b');

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 日本語文字 (Rune) が存在する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Rune_JapaneseValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var sequence = new Utf8StringSequence(input);
            Rune value = new Rune('い');

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 文字 (Rune) が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Rune_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            Rune value = new Rune('z');

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 絵文字 (Rune) が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Rune_EmoteValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var sequence = new Utf8StringSequence(input);
            Rune value = new Rune(0x1F600); // 😀

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 先頭の文字 (Rune) を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Rune_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            Rune value = new Rune('a');

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾の文字 (Rune) を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Rune_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var sequence = new Utf8StringSequence(input);
            Rune value = new Rune('c');

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSpan self, Rune value)

        /// <summary>
        /// Contains - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Rune_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            Rune value = new Rune('a');

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - ASCII 文字 (Rune) が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Rune_AsciiValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            Rune value = new Rune('b');

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 日本語文字 (Rune) が存在する場合（多バイト文字）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Rune_JapaneseValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいうえお");
            var span = new Utf8StringSpan(input);
            Rune value = new Rune('い');

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 文字 (Rune) が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Rune_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            Rune value = new Rune('z');

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 絵文字 (Rune) が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Rune_EmoteValue_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var span = new Utf8StringSpan(input);
            Rune value = new Rune(0x1F600); // 😀

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 先頭の文字 (Rune) を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Rune_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            Rune value = new Rune('a');

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾の文字 (Rune) を指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Rune_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            Rune value = new Rune('c');

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringMemory self, Utf8StringSequence value)

        /// <summary>
        /// Contains - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSequence_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSequence_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSequence_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSequence_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSequence_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSequence_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringMemory self, Utf8StringSpan value)

        /// <summary>
        /// Contains - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSpan_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSpan_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSpan_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSpan_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSpan_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringSpan_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringMemory self, Utf8StringMemory value)

        /// <summary>
        /// Contains - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringMemory_EmptyMemory_ReturnsFalse()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var value = new Utf8StringMemory(new byte[] { (byte)'a' });

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringMemory_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringMemory_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringMemory_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringMemory_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringMemory_Utf8StringMemory_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var memory = new Utf8StringMemory(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = memory.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSequence self, Utf8StringMemory value)

        /// <summary>
        /// Contains - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringMemory_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringMemory(new byte[] { (byte)'a' });

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringMemory_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringMemory_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringMemory_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringMemory_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringMemory_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSpan self, Utf8StringMemory value)

        /// <summary>
        /// Contains - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringMemory_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringMemory(new byte[] { (byte)'a' });

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringMemory_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringMemory_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringMemory_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringMemory_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringMemory_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSequence self, Utf8StringSequence value)

        /// <summary>
        /// Contains - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSequence_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSequence_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSequence_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSequence_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSequence_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSequence_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSequence self, Utf8StringSpan value)

        /// <summary>
        /// Contains - 空のシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSpan_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var value = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSpan_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSpan_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSpan_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSpan_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSequence_Utf8StringSpan_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var sequence = new Utf8StringSequence(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = sequence.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSpan self, Utf8StringSequence value)

        /// <summary>
        /// Contains - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSequence_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSequence_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSequence_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSequence_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSequence_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSequence_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool Contains(this Utf8StringSpan self, Utf8StringSpan value)

        /// <summary>
        /// Contains - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSpan_EmptySpan_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var value = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSpan_ValueExists_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 検索文字列が存在しない場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSpan_ValueNotFound_ReturnsFalse()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Contains - 先頭に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSpan_AtStart_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 末尾に検索文字列が存在する場合
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSpan_AtEnd_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Contains - 部分一致の場合（中間に存在）
        /// </summary>
        [Fact]
        public void Contains_Utf8StringSpan_Utf8StringSpan_InMiddle_ReturnsTrue()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World");
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("lo W"));

            // Act
            var result = span.Contains(value);

            // Assert
            Assert.True(result);
        }

        #endregion
    }
}
