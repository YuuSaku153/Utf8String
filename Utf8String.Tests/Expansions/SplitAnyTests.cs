using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.SplitAny メソッドの単体テスト
    /// </summary>
    public class SplitAnyTests
    {
        #region SplitAny_Utf8StringSequence_ReadOnlyMemoryByte テスト

        /// <summary>
        /// SplitAny (byte separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 複数の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana,cherry,date");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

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
        /// SplitAny (byte separator) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',', (byte)';', (byte)'|' });

            // Act
            var enumerator = sequence.SplitAny(separators);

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
        /// SplitAny (byte separator) - 先頭に区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_SeparatorAtStart_ReturnsEmptyFirstElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 末尾に区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_SeparatorAtEnd_ReturnsEmptyLastElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world,");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 連続する区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_ConsecutiveSeparators_ReturnsEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - StringSplitOptions.RemoveEmptyEntries を指定した場合、空のエントリを除外する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - StringSplitOptions.RemoveEmptyEntries で先頭の空エントリを除外する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_RemoveEmptyEntries_AtStart_RemovesLeadingEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - StringSplitOptions.RemoveEmptyEntries で末尾の空エントリを除外する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_RemoveEmptyEntries_AtEnd_RemovesTrailingEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world,");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - StringSplitOptions.TrimEntries を指定した場合、各エントリの前後の空白を削除する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_TrimEntries_TrimsWhitespace()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - StringSplitOptions.RemoveEmptyEntries と TrimEntries を併用する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_RemoveEmptyEntriesAndTrimEntries_BothApplied()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 境界値：区切り文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_OnlySeparator_ReturnsEmptyElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 境界値：複数の区切り文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_OnlySeparators_ReturnsMultipleEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",,,");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - 境界値：RemoveEmptyEntries で複数の区切り文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_RemoveEmptyEntries_OnlySeparators_ReturnsEmptyEnumerator()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",,,");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator) - IEnumerable として反復処理できる
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlyMemoryByte_AsIEnumerable_IteratesSuccessfully()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana,cherry");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act & Assert
            var enumerator = sequence.SplitAny(separators);
            var count = 0;
            foreach (var item in enumerator)
            {
                count++;
            }
            Assert.Equal(3, count);
        }

        #endregion

        #region SplitAny_Utf8StringMemory_ReadOnlyMemoryByte テスト

        /// <summary>
        /// SplitAny (byte separator, Utf8StringMemory) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator, Utf8StringMemory) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator, Utf8StringMemory) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator, Utf8StringMemory) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',', (byte)';', (byte)'|' });

            // Act
            var enumerator = memory.SplitAny(separators);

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
        /// SplitAny (byte separator, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator, Utf8StringMemory) - StringSplitOptions.TrimEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_TrimEntries_TrimsWhitespace()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator, Utf8StringMemory) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (byte separator, Utf8StringMemory) - 境界値：区切り文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlyMemoryByte_OnlySeparator_ReturnsEmptyElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlyMemory<byte>(new byte[] { (byte)',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region SplitAny_Utf8StringSequence_ReadOnlySpanChar テスト

        /// <summary>
        /// SplitAny (char separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',', ';', '|' });

            // Act
            var enumerator = sequence.SplitAny(separators);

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
        /// SplitAny (char separator) - Unicode 文字を区切り文字として指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_UnicodeSeparator_SplitsByUnicode()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello，world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { '，' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator) - StringSplitOptions.TrimEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_TrimEntries_TrimsWhitespace()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator) - 境界値：区切り文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanChar_OnlySeparator_ReturnsEmptyElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region SplitAny_Utf8StringMemory_ReadOnlySpanChar テスト

        /// <summary>
        /// SplitAny (char separator, Utf8StringMemory) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanChar_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator, Utf8StringMemory) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanChar_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator, Utf8StringMemory) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanChar_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator, Utf8StringMemory) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanChar_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',', ';', '|' });

            // Act
            var enumerator = memory.SplitAny(separators);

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
        /// SplitAny (char separator, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanChar_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (char separator, Utf8StringMemory) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanChar_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<char>(new char[] { ',' });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region SplitAny_Utf8StringSequence_ReadOnlySpanRune テスト

        /// <summary>
        /// SplitAny (Rune separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(','), new Rune(';'), new Rune('|') });

            // Act
            var enumerator = sequence.SplitAny(separators);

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
        /// SplitAny (Rune separator) - Unicode 文字を区切り文字として指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_UnicodeSeparator_SplitsByUnicode()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello，world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune('，') });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - StringSplitOptions.TrimEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_TrimEntries_TrimsWhitespace()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 境界値：区切り文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanRune_OnlySeparator_ReturnsEmptyElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region SplitAny_Utf8StringMemory_ReadOnlySpanRune テスト

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanRune_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanRune_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanRune_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanRune_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(','), new Rune(';'), new Rune('|') });

            // Act
            var enumerator = memory.SplitAny(separators);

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
        /// SplitAny (Rune separator, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanRune_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanRune_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Rune>(new Rune[] { new Rune(',') });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region Utf8StringStringsSplitEnumerator SplitAny(this Utf8StringSequence source, ReadOnlySpan<Utf8StringMemory> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny (Rune separator) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")), new Utf8StringMemory(Encoding.UTF8.GetBytes(";")), new Utf8StringMemory(Encoding.UTF8.GetBytes("|")) });

            // Act
            var enumerator = sequence.SplitAny(separators);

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
        /// SplitAny (Rune separator) - Unicode 文字を区切り文字として指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_UnicodeSeparator_SplitsByUnicode()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello，world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes("，")) });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - StringSplitOptions.TrimEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_TrimEntries_TrimsWhitespace()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator) - 境界値：区切り文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_ReadOnlySpanString_OnlySeparator_ReturnsEmptyElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",");
            var sequence = new Utf8StringSequence(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region SplitAny_Utf8StringMemory_ReadOnlySpanRune テスト

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanString_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanString_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanString_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 複数の区切り文字のセットを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanString_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")), new Utf8StringMemory(Encoding.UTF8.GetBytes(";")), new Utf8StringMemory(Encoding.UTF8.GetBytes("|")) });

            // Act
            var enumerator = memory.SplitAny(separators);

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
        /// SplitAny (Rune separator, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanString_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Rune separator, Utf8StringMemory) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_ReadOnlySpanString_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            var separators = new ReadOnlySpan<Utf8StringMemory>(new Utf8StringMemory[] { new Utf8StringMemory(Encoding.UTF8.GetBytes(",")) });

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region SplitAny_Utf8StringSequence_Utf8SearchValues テスト

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 複数の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana,cherry,date");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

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
        /// SplitAny (Utf8SearchValues) - 複数の区切り文字タイプを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([
                new Utf8StringMemory([ (byte)',' ]),
                new Utf8StringMemory([ (byte)';' ]),
                new Utf8StringMemory([ (byte)'|' ])
            ]);

            // Act
            var enumerator = sequence.SplitAny(separators);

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
        /// SplitAny (Utf8SearchValues) - 先頭に区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_SeparatorAtStart_ReturnsEmptyFirstElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 末尾に区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_SeparatorAtEnd_ReturnsEmptyLastElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world,");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 連続する区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_ConsecutiveSeparators_ReturnsEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - StringSplitOptions.RemoveEmptyEntries で先頭の空エントリを除外する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_RemoveEmptyEntries_AtStart_RemovesLeadingEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - StringSplitOptions.RemoveEmptyEntries で末尾の空エントリを除外する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_RemoveEmptyEntries_AtEnd_RemovesTrailingEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world,");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - StringSplitOptions.TrimEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_TrimEntries_TrimsWhitespace()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - StringSplitOptions.RemoveEmptyEntries と TrimEntries を併用する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_RemoveEmptyEntriesAndTrimEntries_BothApplied()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  ,  world  ");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 多バイト文字（UTF-8）を含む文字列を分割する場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_MultibyteUtf8Chars_ReturnsCorrectElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは，世界，こんにちは");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory(Encoding.UTF8.GetBytes("，"))]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("こんにちは", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("世界", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("こんにちは", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequence_Utf8SearchValues_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var sequence = new Utf8StringSequence(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = sequence.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion

        #region SplitAny_Utf8StringMemory_Utf8SearchValues テスト

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 空の文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_EmptyString_ReturnsEmptyEnumerator()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 区切り文字のない文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_NoSeparator_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 単一の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_SingleSeparator_ReturnsTwoElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 複数の区切り文字を含む文字列を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_MultipleSeparators_ReturnsMultipleElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana,cherry,date");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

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
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 複数の区切り文字タイプを指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_MultipleSeparatorTypes_ReturnsSplitByAny()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("apple,banana;cherry|date");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([
                new Utf8StringMemory([ (byte)',' ]),
                new Utf8StringMemory([ (byte)';' ]),
                new Utf8StringMemory([ (byte)'|' ])
            ]);

            // Act
            var enumerator = memory.SplitAny(separators);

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
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 先頭に区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_SeparatorAtStart_ReturnsEmptyFirstElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 末尾に区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_SeparatorAtEnd_ReturnsEmptyLastElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world,");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 連続する区切り文字がある場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_ConsecutiveSeparators_ReturnsEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_RemoveEmptyEntries_RemovesEmptyElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,,world");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries で先頭の空エントリを除外する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_RemoveEmptyEntries_AtStart_RemovesLeadingEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes(",hello,world");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries で末尾の空エントリを除外する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_RemoveEmptyEntries_AtEnd_RemovesTrailingEmpty()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello,world,");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - StringSplitOptions.TrimEntries を指定した場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_TrimEntries_TrimsWhitespace()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  world  ");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - StringSplitOptions.RemoveEmptyEntries と TrimEntries を併用する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_RemoveEmptyEntriesAndTrimEntries_BothApplied()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("  hello  ,  ,  world  ");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("hello", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("world", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 多バイト文字（UTF-8）を含む文字列を分割する場合
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_MultibyteUtf8Chars_ReturnsCorrectElements()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは，世界，こんにちは");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory(Encoding.UTF8.GetBytes("，"))]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("こんにちは", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("世界", enumerator.Current.ToString());
            Assert.True(enumerator.MoveNext());
            Assert.Equal("こんにちは", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        /// <summary>
        /// SplitAny (Utf8SearchValues, Utf8StringMemory) - 境界値：単一の文字のみ
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemory_Utf8SearchValues_SingleCharacter_ReturnsSingleElement()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("a");
            var memory = new Utf8StringMemory(input);
            var separators = new Utf8SearchValues([new Utf8StringMemory([ (byte)',' ])]);

            // Act
            var enumerator = memory.SplitAny(separators);

            // Assert
            Assert.True(enumerator.MoveNext());
            Assert.Equal("a", enumerator.Current.ToString());
            Assert.False(enumerator.MoveNext());
        }

        #endregion


    }
}
