using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.Split メソッドの単体テスト
    /// </summary>
    public class SplitTests
    {
        #region Split_Utf8StringSequence_ByteSeparator テスト

        /// <summary>
        /// Split (byte separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 複数の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana,cherry,date");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("apple", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("banana", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("cherry", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("date", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 先頭に区切り文字を含む文字列を指定した場合（空エントリ削除）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_LeadingSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 末尾に区切り文字を含む文字列を指定した場合（空エントリ削除）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_TrailingSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world,");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 連続する区切り文字を含む文字列を指定した場合（空エントリ削除）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_ConsecutiveSeparators_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,,banana,,,cherry");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("apple", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("banana", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("cherry", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 空エントリを保持する場合、連続する区切り文字から空文字列を返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_ConsecutiveSeparators_KeepEmptyEntries_ReturnsEmptyStrings()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,,banana");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.None);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("apple", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("banana", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 先頭と末尾の空白文字をトリムする場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_WithSpaces_TrimEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 空白のみを含むエントリをトリム後に削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_OnlySpaces_TrimAndRemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,   ,world");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 境界値：単一文字の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 境界値：単一の区切り文字のみを指定した場合（空エントリ削除）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_OnlySeparator_RemoveEmptyEntries_ReturnsEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 境界値：単一の区切り文字のみを指定した場合（空エントリ保持）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_OnlySeparator_KeepEmptyEntries_ReturnsTwoEmptyStrings()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.None);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator) - 日本語文字列を正しく分割できるか
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_ByteSeparator_JapaneseString_ReturnsCorrectElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいう,えおか,きくけこ");
            var sequence = new Utf8StringSequence(input);
            byte separator = (byte)',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("あいう", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("えおか", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("きくけこ", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Split_Utf8StringMemory_ByteSeparator テスト

        /// <summary>
        /// Split (byte separator, Utf8StringMemory) - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_ByteSeparator_EmptyMemory_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte separator = (byte)',';

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator, Utf8StringMemory) - 区切り文字のないメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_ByteSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            byte separator = (byte)',';

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator, Utf8StringMemory) - 複数の区切り文字を含むメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_ByteSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("one,two,three,four");
            var memory = new Utf8StringMemory(input);
            byte separator = (byte)',';

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("one", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("two", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("three", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("four", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator, Utf8StringMemory) - 空エントリを削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_ByteSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a,,b,,,c");
            var memory = new Utf8StringMemory(input);
            byte separator = (byte)',';

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("b", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("c", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator, Utf8StringMemory) - トリムと空エントリ削除を組み合わせる
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_ByteSeparator_TrimAndRemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  a  ,  ,  b  ");
            var memory = new Utf8StringMemory(input);
            byte separator = (byte)',';

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("b", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator, Utf8StringMemory) - 境界値：空文字列のみ
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_ByteSeparator_EmptyString_ReturnsEmpty()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            byte separator = (byte)',';

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (byte separator, Utf8StringMemory) - 境界値：先頭と末尾に区切り文字
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_ByteSeparator_LeadingAndTrailingSeparators()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world,");
            var memory = new Utf8StringMemory(input);
            byte separator = (byte)',';

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Split_Utf8StringSequence_CharSeparator テスト

        /// <summary>
        /// Split (char separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - 複数の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a,b,c,d,e");
            var sequence = new Utf8StringSequence(input);
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("b", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("c", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("d", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("e", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - 空エントリを削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("x,,y,,,z");
            var sequence = new Utf8StringSequence(input);
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("x", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("y", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("z", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - トリム機能を適用する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_TrimEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  foo  ,  bar  ");
            var sequence = new Utf8StringSequence(input);
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("foo", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("bar", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - 境界値：単一文字
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("z");
            var sequence = new Utf8StringSequence(input);
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("z", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - 境界値：単一の区切り文字のみ（空エントリ削除）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_OnlySeparator_RemoveEmptyEntries_ReturnsEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            char separator = ',';

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator) - 多バイト文字（日本語）の区切り文字を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_CharSeparator_MultiByteCharacterSeparator()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("あいう・えおか・きくけこ");
            var sequence = new Utf8StringSequence(input);
            char separator = '・';

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("あいう", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("えおか", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("きくけこ", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Split_Utf8StringMemory_CharSeparator テスト

        /// <summary>
        /// Split (char separator, Utf8StringMemory) - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_CharSeparator_EmptyMemory_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            char separator = ',';

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator, Utf8StringMemory) - 区切り文字のないメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_CharSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var memory = new Utf8StringMemory(input);
            char separator = ',';

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("test", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator, Utf8StringMemory) - 複数の区切り文字を含むメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_CharSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("alpha,beta,gamma,delta");
            var memory = new Utf8StringMemory(input);
            char separator = ',';

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("alpha", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("beta", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("gamma", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("delta", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator, Utf8StringMemory) - 空エントリを削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_CharSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("p,,q,,,r");
            var memory = new Utf8StringMemory(input);
            char separator = ',';

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("p", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("q", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("r", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator, Utf8StringMemory) - トリムと空エントリ削除を組み合わせる
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_CharSeparator_TrimAndRemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  x  ,  ,  y  ");
            var memory = new Utf8StringMemory(input);
            char separator = ',';

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("x", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("y", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (char separator, Utf8StringMemory) - 境界値：先頭と末尾に区切り文字
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_CharSeparator_LeadingAndTrailingSeparators()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",start,middle,end,");
            var memory = new Utf8StringMemory(input);
            char separator = ',';

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("start", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("middle", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("end", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Split_Utf8StringSequence_RuneSeparator テスト

        /// <summary>
        /// Split (Rune separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - 複数の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("1,2,3,4,5");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("1", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("2", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("3", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("4", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("5", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - 空エントリを削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("m,,n,,,o");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("m", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("n", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("o", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - トリム機能を適用する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_TrimEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  aaa  ,  bbb  ");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("aaa", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("bbb", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - 境界値：単一文字
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("k");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("k", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - 境界値：単一の区切り文字のみ（空エントリ削除）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_OnlySeparator_RemoveEmptyEntries_ReturnsEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator) - 多バイト文字（絵文字）の区切り文字を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_RuneSeparator_EmptySeparator()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("first|second|third");
            var sequence = new Utf8StringSequence(input);
            Rune separator = new Rune('|');

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("first", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("second", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("third", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Split_Utf8StringMemory_RuneSeparator テスト

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_RuneSeparator_EmptyMemory_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            Rune separator = new Rune(',');

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 区切り文字のないメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_RuneSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("memory");
            var memory = new Utf8StringMemory(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("memory", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 複数の区切り文字を含むメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_RuneSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("red,green,blue,yellow");
            var memory = new Utf8StringMemory(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("red", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("green", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("blue", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("yellow", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 空エントリを削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_RuneSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("u,,v,,,w");
            var memory = new Utf8StringMemory(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("u", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("v", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("w", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - トリムと空エントリ削除を組み合わせる
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_RuneSeparator_TrimAndRemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  p  ,  ,  q  ");
            var memory = new Utf8StringMemory(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("p", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("q", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 境界値：先頭と末尾に区切り文字
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_RuneSeparator_LeadingAndTrailingSeparators()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",one,two,three,");
            var memory = new Utf8StringMemory(input);
            Rune separator = new Rune(',');

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("one", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("two", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("three", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Utf8StringStringSplitEnumerator Split(this Utf8StringSequence source, Utf8StringMemory separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split (String separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello.,world");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - 複数の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("1.,2.,3.,4.,5");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("1", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("2", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("3", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("4", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("5", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - 空エントリを削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("m.,n.,o");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("m", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("n", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("o", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - トリム機能を適用する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_TrimEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  aaa  .,  bbb  ");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("aaa", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("bbb", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - 境界値：単一文字
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("k");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("k", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - 境界値：単一の区切り文字のみ（空エントリ削除）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_OnlySeparator_RemoveEmptyEntries_ReturnsEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(".,");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(".,"));

            // Act
            var enumerator = sequence.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (String separator) - 多バイト文字（絵文字）の区切り文字を指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequence_StringSeparator_EmptySeparator()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("first😄second😄third");
            var sequence = new Utf8StringSequence(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes("😄"));

            // Act
            var enumerator = sequence.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("first", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("second", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("third", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Utf8StringStringSplitEnumerator Split(this Utf8StringMemory source, Utf8StringMemory separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_StringSeparator_EmptyMemory_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 区切り文字のないメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_StringSeparator_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("memory");
            var memory = new Utf8StringMemory(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("memory", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 複数の区切り文字を含むメモリを指定した場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_StringSeparator_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("red,green,blue,yellow");
            var memory = new Utf8StringMemory(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var enumerator = memory.Split(separator);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("red", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("green", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("blue", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("yellow", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 空エントリを削除する場合
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_StringSeparator_RemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("u,,v,,,w");
            var memory = new Utf8StringMemory(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("u", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("v", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("w", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - トリムと空エントリ削除を組み合わせる
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_StringSeparator_TrimAndRemoveEmptyEntries()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  p  ,  ,  q  ");
            var memory = new Utf8StringMemory(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("p", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("q", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// Split (Rune separator, Utf8StringMemory) - 境界値：先頭と末尾に区切り文字
        /// </summary>
        [Fact]
        public void Split_Utf8StringMemory_StringSeparator_LeadingAndTrailingSeparators()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",one,two,three,");
            var memory = new Utf8StringMemory(input);
            Utf8StringMemory separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var enumerator = memory.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("one", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("two", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("three", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion


    }
}
