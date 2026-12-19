// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.Split メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_SplitTests
    {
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
