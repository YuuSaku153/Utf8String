// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequence の Trim 拡張メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_TrimTests
    {
        private static Utf8StringSequence Sequence(string value) => new Utf8StringSequence(Encoding.UTF8.GetBytes(value));

        private static Utf8StringMemory Memory(string value) => new Utf8StringMemory(Encoding.UTF8.GetBytes(value));

        private static Utf8StringSpan Span(string value) => new Utf8StringSpan(Encoding.UTF8.GetBytes(value));

        #region Trim(this Utf8StringSequence source)

        /// <summary>
        /// Trim() - 先頭と末尾のスペースが同時に除去される
        /// </summary>
        [Fact]
        public void Trim_NoArguments_LeadingAndTrailingSpaces_RemovesBoth()
        {
            // Arrange
            var source = Sequence("  hello  ");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim() - 先頭だけのスペースも除去される
        /// </summary>
        [Fact]
        public void Trim_NoArguments_LeadingSpacesOnly_RemovesLeadingSpaces()
        {
            // Arrange
            var source = Sequence("   hello");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim() - 末尾だけのスペースも除去される
        /// </summary>
        [Fact]
        public void Trim_NoArguments_TrailingSpacesOnly_RemovesTrailingSpaces()
        {
            // Arrange
            var source = Sequence("hello   ");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim() - 空白を含まない文字列はそのまま返る
        /// </summary>
        [Fact]
        public void Trim_NoArguments_NoWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// Trim() - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void Trim_NoArguments_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal(0, result.Length);
            Assert.Equal(string.Empty, result.ToString());
        }

        /// <summary>
        /// Trim() - バイト配列が null のソースは空として扱われる
        /// </summary>
        [Fact]
        public void Trim_NoArguments_NullByteArraySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence((byte[])null!);

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim() - すべて空白のソースは空になる
        /// </summary>
        [Fact]
        public void Trim_NoArguments_WhitespaceOnlySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("     ");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim() - 各種 ASCII 制御空白文字が除去される
        /// </summary>
        [Theory]
        [InlineData("\t")]
        [InlineData("\n")]
        [InlineData("\r")]
        [InlineData("\f")]
        [InlineData("\v")]
        [InlineData(" ")]
        public void Trim_NoArguments_AsciiControlWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Sequence(whitespace + "hello" + whitespace);

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim() - Unicode の空白文字も除去される
        /// </summary>
        [Theory]
        [InlineData("\u00A0")] // NO-BREAK SPACE
        [InlineData("\u1680")] // OGHAM SPACE MARK
        [InlineData("\u2000")] // EN QUAD
        [InlineData("\u2028")] // LINE SEPARATOR
        [InlineData("\u3000")] // IDEOGRAPHIC SPACE
        public void Trim_NoArguments_UnicodeWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Sequence(whitespace + "hello" + whitespace);

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim() - 内部の空白は除去されない
        /// </summary>
        [Fact]
        public void Trim_NoArguments_InteriorWhitespace_PreservesIt()
        {
            // Arrange
            var source = Sequence("  a b  c  ");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("a b  c", result.ToString());
        }

        /// <summary>
        /// Trim() - マルチバイト文字の内容は保持される
        /// </summary>
        [Fact]
        public void Trim_NoArguments_MultiByteCharacters_PreservesThem()
        {
            // Arrange
            var source = Sequence("  あいう  ");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("あいう", result.ToString());
            Assert.Equal(Encoding.UTF8.GetByteCount("あいう"), result.Length);
        }

        /// <summary>
        /// Trim() - 境界値: 空白 1 文字のソースは空になる
        /// </summary>
        [Fact]
        public void Trim_NoArguments_SingleWhitespaceCharacter_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(" ");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim() - 境界値: 空白でない 1 文字のソースはそのまま返る
        /// </summary>
        [Fact]
        public void Trim_NoArguments_SingleNonWhitespaceCharacter_ReturnsSameCharacter()
        {
            // Arrange
            var source = Sequence("a");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal("a", result.ToString());
            Assert.Equal(1, result.Length);
        }

        /// <summary>
        /// Trim() - 空白でない Unicode 文字 (ZERO WIDTH SPACE / BOM) は除去されない
        /// </summary>
        [Theory]
        [InlineData("\u200B")] // ZERO WIDTH SPACE は char.IsWhiteSpace == false
        [InlineData("\uFEFF")] // ZERO WIDTH NO-BREAK SPACE は char.IsWhiteSpace == false
        public void Trim_NoArguments_NonWhitespaceUnicodeCharacter_PreservesIt(string character)
        {
            // Arrange
            var source = Sequence(" " + character + " ");

            // Act
            var result = source.Trim();

            // Assert
            Assert.Equal(character, result.ToString());
        }

        #endregion

        #region Trim(this Utf8StringSequence source, scoped in Utf8StringMemory trimString)

        /// <summary>
        /// Trim(Utf8StringMemory) - 先頭と末尾の一致する文字列が除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_LeadingAndTrailingMatch_RemovesBoth()
        {
            // Arrange
            var source = Sequence("XXhelloXX");
            var trimString = Memory("XX");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 先頭に繰り返し出現しても全て除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_RepeatedLeadingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("XXXXhello");
            var trimString = Memory("XX");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 末尾に繰り返し出現しても全て除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_RepeatedTrailingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("helloXXXX");
            var trimString = Memory("XX");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Memory("XX");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 空の削除文字列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Memory(string.Empty);

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var trimString = Memory("XX");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 境界値: 削除文字列がソースより長い場合、元の内容が返る
        /// </summary>
        /// <remarks>
        /// TrimStart / TrimEnd の Utf8StringSequence 版と同じく、削除対象は「文字列」でありバイトの集合ではない。
        /// ソースが削除文字列より短い場合は比較自体が行われないため、部分一致があっても除去されない。
        /// </remarks>
        [Fact]
        public void Trim_Utf8StringMemory_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("ab");
            var trimString = Memory("abcd");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - ソース全体が一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("XX");
            var trimString = Memory("XX");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 内部の出現は除去されない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("XXaXXbXX");
            var trimString = Memory("XX");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("aXXb", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_MultiByteTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("あhelloあ");
            var trimString = Memory("あ");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 境界値: 同長さだが内容が異なる場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_EqualLengthButDifferentContent_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("abc");
            var trimString = Memory("abd");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 境界値: 削除文字列の長さで割り切れない端数が残る場合、端数は保持される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_OddRemainderAtEnds_KeepsRemainder()
        {
            // Arrange
            var source = Sequence("aaa");
            var trimString = Memory("aa");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("a", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 削除文字列の部分バイトだけ一致する場合、文字列として一致しないため除去されない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_PartialByteMatchOfTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("aXb");
            var trimString = Memory("ab");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("aXb", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMemory) - 空白文字を削除文字列として指定できる
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMemory_SpaceTrimString_RemovesSpaces()
        {
            // Arrange
            var source = Sequence("  hi  ");
            var trimString = Memory(" ");

            // Act
            var result = source.Trim(in trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        #endregion

        #region Trim(this Utf8StringSequence source, scoped Utf8StringSpan trimString)

        /// <summary>
        /// Trim(Utf8StringSpan) - 先頭と末尾の一致する文字列が除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_LeadingAndTrailingMatch_RemovesBoth()
        {
            // Arrange
            var source = Sequence("XXhelloXX");
            var trimString = Span("XX");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 先頭に繰り返し出現しても全て除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_RepeatedLeadingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("XXXXhello");
            var trimString = Span("XX");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 末尾に繰り返し出現しても全て除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_RepeatedTrailingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("helloXXXX");
            var trimString = Span("XX");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Span("XX");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 空の削除文字列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Span(string.Empty);

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var trimString = Span("XX");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 境界値: 削除文字列がソースより長い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("ab");
            var trimString = Span("abcd");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - ソース全体が一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("XX");
            var trimString = Span("XX");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 内部の出現は除去されない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("XXaXXbXX");
            var trimString = Span("XX");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("aXXb", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_MultiByteTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("あhelloあ");
            var trimString = Span("あ");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 境界値: 同長さだが内容が異なる場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_EqualLengthButDifferentContent_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("abc");
            var trimString = Span("abd");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 境界値: 割り切れない端数が残る場合、端数は残る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_OddRemainderAtBothEnds_KeepsRemainder()
        {
            // Arrange
            var source = Sequence("aaa");
            var trimString = Span("aa");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("a", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 境界値: 削除文字列が 1 バイトの場合、先頭と末尾の一致するバイトが除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_SingleByteTrimString_RemovesMatchingEnds()
        {
            // Arrange
            var source = Sequence("--a-");
            var trimString = Span("-");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("a", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - ReadOnlySpan<byte> 版と異なり、削除文字列の部分バイトだけでは除去されない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_PartialByteMatchOfTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("aXb");
            var trimString = Span("ab");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("aXb", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringSpan) - 空白文字を削除文字列として指定できる
        /// </summary>
        [Fact]
        public void Trim_Utf8StringSpan_SpaceTrimString_RemovesSpaces()
        {
            // Arrange
            var source = Sequence("  hi  ");
            var trimString = Span(" ");

            // Act
            var result = source.Trim(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        #endregion

        #region Trim(this Utf8StringSequence source, scoped ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 先頭と末尾の一致するバイトが除去される
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_LeadingAndTrailingMatch_RemovesBoth()
        {
            // Arrange
            var source = Sequence("XXhelloXX");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 複数のバイト値からなる集合を一度に指定できる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_MultipleByteSet_RemovesAllMatchingEndBytes()
        {
            // Arrange
            var source = Sequence("-_.hi-_.");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'-', (byte)'_', (byte)'.' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 空のバイト集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_EmptyTrimBytes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<byte> trimBytes = ReadOnlySpan<byte>.Empty;

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - ソースの全バイトが集合に一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_AllBytesInSet_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("XXXX");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 内部の一致バイトは除去されない
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_InteriorMatchingBytes_PreservesThem()
        {
            // Arrange
            var source = Sequence("XaXbX");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal("aXb", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 削除は文字単位ではなくバイト単位で行われる (マルチバイト文字の途中でも除去される)
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_MultiByteCharacterPartialByte_RemovesThatByte()
        {
            // Arrange
            // "あ" は E3 81 82。先頭バイト E3 のみを集合に含める。
            var source = Sequence("あiあ");
            ReadOnlySpan<byte> trimBytes = new byte[] { 0xE3 };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal(6, result.Length);
            Assert.Equal(new byte[] { 0x81, 0x82, (byte)'i', 0xE3, 0x81, 0x82 }, result.ToArray());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 境界値: 削除バイト集合が 1 バイトで、ソースも 1 バイトの場合
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_SingleByteSourceInSet_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("a");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'a' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 境界値: 削除バイト集合が 1 バイトで、ソースが 1 バイトでない場合
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_SingleByteSourceNotInSet_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("b");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'a' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal("b", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;byte&gt;) - 空白バイトを削除対象にできる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfByte_SpaceBytes_RemovesSpaces()
        {
            // Arrange
            var source = Sequence("   hi   ");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)' ' };

            // Act
            var result = source.Trim(trimBytes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        #endregion

        #region Trim(this Utf8StringSequence source, params scoped ReadOnlySpan<char> trimChars)

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 先頭と末尾の一致する文字が除去される
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_LeadingAndTrailingMatch_RemovesBoth()
        {
            // Arrange
            var source = Sequence("##hi##");
            ReadOnlySpan<char> trimChars = new[] { '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 複数の削除文字を一度に指定できる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_MultipleCharacters_RemovesAllMatchingEndCharacters()
        {
            // Arrange
            var source = Sequence("-_.hi-_.");
            ReadOnlySpan<char> trimChars = new[] { '-', '_', '.' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - マルチバイト文字も削除対象にできる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_MultiByteCharacter_RemovesIt()
        {
            // Arrange
            var source = Sequence("あhiあ");
            ReadOnlySpan<char> trimChars = new[] { 'あ' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - ASCII とマルチバイト文字を混在させて指定できる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_MixedAsciiAndMultiByteCharacters_RemovesBoth()
        {
            // Arrange
            var source = Sequence("#あhiあ#");
            ReadOnlySpan<char> trimChars = new[] { '#', 'あ' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 空白とタブを削除対象にできる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_SpaceAndTabCharacters_RemovesThem()
        {
            // Arrange
            var source = Sequence(" \t hi \t ");
            ReadOnlySpan<char> trimChars = new[] { ' ', '\t' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<char> trimChars = new[] { '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 内部の一致文字は除去されない
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("#a#b#");
            ReadOnlySpan<char> trimChars = new[] { '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("a#b", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - ソース全体が一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_AllCharactersMatch_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("###");
            ReadOnlySpan<char> trimChars = new[] { '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 空の削除文字集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_EmptyTrimChars_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<char> trimChars = Array.Empty<char>();

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<char> trimChars = new[] { '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 境界値: 削除文字が重複して指定されても結果は同じ
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_DuplicateTrimChars_RemovesCharacters()
        {
            // Arrange
            var source = Sequence("##hi##");
            ReadOnlySpan<char> trimChars = new[] { '#', '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 境界値: 1 文字のソースが削除文字に一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_SingleCharacterSourceInSet_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("#");
            ReadOnlySpan<char> trimChars = new[] { '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - サロゲートペアの文字は削除対象として扱えない (1 文字ずつ UTF-8 に変換するため)
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_SupplementaryCharacterInSource_PreservesIt()
        {
            // Arrange
            var source = Sequence("😀hi😀");
            ReadOnlySpan<char> trimChars = new[] { '#' };

            // Act
            var result = source.Trim(trimChars);

            // Assert
            Assert.Equal("😀hi😀", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 異常系: サロゲートペアの先行文字だけを指定すると EncoderFallbackException がスローされる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_LoneHighSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => Sequence("hello").Trim(new[] { '\uD800' }));
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;char&gt;) - 異常系: サロゲートペアの後続文字だけを指定すると EncoderFallbackException がスローされる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfChar_LoneLowSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => Sequence("hello").Trim(new[] { '\uDC00' }));
        }

        #endregion

        #region Trim(this Utf8StringSequence source, params scoped ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 先頭と末尾の一致するルーンが除去される
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_LeadingAndTrailingMatch_RemovesBoth()
        {
            // Arrange
            var source = Sequence("##hi##");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 複数の削除ルーンを一度に指定できる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_MultipleRunes_RemovesAllMatchingEndRunes()
        {
            // Arrange
            var source = Sequence("-_.hi-_.");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('-'), new Rune('_'), new Rune('.') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 3 バイトの BMP ルーンを削除対象にできる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_ThreeByteBmpRune_RemovesIt()
        {
            // Arrange
            var source = Sequence("あhiあ");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('あ') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 4 バイトの補助文字ルーン (サロゲートペア相当) を削除対象にできる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_SupplementaryRune_RemovesIt()
        {
            // Arrange
            var source = Sequence("😀hi😀");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
            Assert.Equal(Encoding.UTF8.GetByteCount("hi"), result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - ASCII と補助文字のルーンを混在させて指定できる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_MixedAsciiAndSupplementaryRunes_RemovesBoth()
        {
            // Arrange
            var source = Sequence("#😀hi😀#");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#'), new Rune(0x1F600) };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 内部の一致ルーンは除去されない
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("#a#b#");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("a#b", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - ソース全体が一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_AllRunesMatch_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("###");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 空の削除ルーン集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_EmptyTrimRunes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Rune> trimRunes = Array.Empty<Rune>();

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 境界値: 1 文字のソースが削除ルーンに一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_SingleRuneSourceInSet_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("😀");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 境界値: 削除ルーンより短いソースはそのまま返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_SourceShorterThanRune_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("h");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('あ') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("h", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Rune&gt;) - 空白のルーンを削除対象にできる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfRune_WhitespaceRunes_RemovesThem()
        {
            // Arrange
            var source = Sequence(" \t hi \t ");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(' '), new Rune('\t') };

            // Act
            var result = source.Trim(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        #endregion

        #region Trim(this Utf8StringSequence source, scoped in Utf8StringMultiSpan trimStrings)

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 複数の削除文字列のいずれもが先頭と末尾から除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_TwoTrimStrings_RemovesAllMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 3 個の削除文字列を指定できる
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_ThreeTrimStrings_RemovesAllMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("ab-_hi_-ab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("-"), Memory("_"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 部分関係にある削除文字列が複数ある場合、最も長いものが優先して除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_OverlappingTrimStrings_PrefersLongestMatch()
        {
            // Arrange
            var source = Sequence("abcXabc");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("abc"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("X", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 繰り返し出現しても全て除去される
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_RepeatedOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("ababXabab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("X", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_MultiByteTrimStrings_RemovesThem()
        {
            // Arrange
            var source = Sequence("あいhiいいあ");
            var trimStrings = new Utf8StringMultiSpan(Memory("あ"), Memory("い"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 内部の出現は除去されない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("abXabYab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("XabY", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - ソース全体が一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("abab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 境界値: 削除文字列を 1 個も保持しないコンテナでは元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_DefaultContainer_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimStrings = default(Utf8StringMultiSpan);

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 境界値: 255 バイトの削除文字列を指定できる
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_MaximumLengthTrimString_RemovesIt()
        {
            // Arrange
            var trimValue = new string('a', 255);
            var source = Sequence(trimValue);
            var trimStrings = new Utf8StringMultiSpan(Memory(trimValue));

            // Act
            var result = source.Trim(in trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 異常系: 空の削除文字列を含むコンテナは構築できない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_EmptyTrimString_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(Memory(string.Empty), Memory("ab")));
        }

        /// <summary>
        /// Trim(Utf8StringMultiSpan) - 異常系: 255 バイトを超える削除文字列を含むコンテナは構築できない
        /// </summary>
        [Fact]
        public void Trim_Utf8StringMultiSpan_TrimStringLongerThan255Bytes_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(Memory(new string('a', 256))));
        }

        #endregion

        #region Trim(this Utf8StringSequence source, scoped params ReadOnlySpan<Utf8StringMemory> trimStrings)

        // 各削除文字列は部分文字列としてまとめて比較され、同じ位置では長い方が優先される。
        // Utf8SearchValues と違い、このオーバーロードは長さ 0 の要素を拒否しない。TrimStart / TrimEnd が
        // マッチ長 1 以上のみを削除対象とするため、空の削除文字列は何も消費せず結果に影響しない。
        // (マッチ長 0 を許すと空の削除文字列が常に一致して無限ループになるため、以下のタイムアウト付きテストで回帰を防ぐ。)
        // Timeout を付けたテストは xUnit1069 に従い、async Task で TestContext.Current.CancellationToken を
        // 参照する必要がある。末尾の await Task.Delay(0, ...) はそのためのものなので削除しないこと。

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 複数の削除文字列を指定した場合、前後の一致を全て削除する
        /// </summary>
        [Theory]
        [InlineData("ab--hi--ab", new[] { "ab", "--" }, "hi")]
        [InlineData("ababhiabab", new[] { "ab" }, "hi")]
        [InlineData("ababXabab", new[] { "ab" }, "X")]
        [InlineData("--abhiab--", new[] { "-", "--" }, "abhiab")]
        [InlineData("ab-_hi_-ab", new[] { "ab", "-", "_" }, "hi")]
        [InlineData("  hi  ", new[] { " " }, "hi")]
        [InlineData("😀hi😀😀", new[] { "😀" }, "hi")]
        [InlineData("あいhiいいあ", new[] { "あ", "い" }, "hi")]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_MatchingTrimStrings_RemovesAllLeadingAndTrailingOccurrences(string sourceText, string[] trimTexts, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(trimTexts);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 先頭にも末尾にも一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_NoTrimStringMatches_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - ソース全体が削除文字列で構成される場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_SourceComposedOnlyOfTrimStrings_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("ab--ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal("", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 削除文字列を一つも指定しない場合、空白を含め元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_NoTrimValuesSupplied_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Sequence("  hello  ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 中央にある削除文字列は保持される
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("abXabYab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("XabY", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - ソースが全ての削除文字列より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_SourceShorterThanTrimStrings_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Sequence("a");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("a", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 削除文字列がソースと完全に一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_TrimStringEqualsSource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチバイトの削除文字列を除去しても UTF-8 の境界が壊れない
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_MultiByteTrimString_KeepsValidUtf8()
        {
            // Arrange
            var source = Sequence("あいhi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["あ"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("いhi", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("いhi"), result.ToArray());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - サロゲートペアの削除文字列がソースと一致する場合、空になる
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_SupplementaryTrimStringEqualsSource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("😀");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["😀"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 先頭の削除文字列を除去した結果は元のデータ上のスライスである
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_LeadingTrimStringRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("abhello");
            var source = new Utf8StringSequence(bytes);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 長い削除文字列が優先されるため "-" より "--" が先に削除される
        /// </summary>
        [Fact]
        public void Trim_ReadOnlySpanOfUtf8StringMemory_LongestTrimStringWins_RemovesLongestFirst()
        {
            // Arrange
            var source = Sequence("----hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["-", "--"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列だけを指定した場合、何も消費されず元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task Trim_ReadOnlySpanOfUtf8StringMemory_OnlyEmptyTrimString_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列を複数指定した場合も元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task Trim_ReadOnlySpanOfUtf8StringMemory_MultipleEmptyTrimStrings_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, string.Empty, string.Empty]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列が混在しても有効な削除文字列は通常どおり削除される
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task Trim_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithMatchingTrimString_RemovesMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("abhiab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, "ab"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列が混在しても最長一致の優先順位は変わらない
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task Trim_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringDoesNotAffectLongestMatch_RemovesLongestFirst()
        {
            // Arrange
            var source = Sequence("--abhiab--");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, "-", "--"]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("abhiab", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列では空白も削除されない
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task Trim_ReadOnlySpanOfUtf8StringMemory_OnlyEmptyTrimStringWithWhitespaceSource_KeepsWhitespace()
        {
            // Arrange
            var source = Sequence("   ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.Equal("   ", result.ToString());
            Assert.Equal(3, result.Length);

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// Trim(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空のソースに空の削除文字列を指定した場合、空が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task Trim_ReadOnlySpanOfUtf8StringMemory_EmptySourceWithEmptyTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.Trim(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        private static Utf8StringMemory[] CreateMemories(string[] values)
        {
            var memories = new Utf8StringMemory[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                memories[i] = Memory(values[i]);
            }

            return memories;
        }

        #endregion

        #region Trim(this Utf8StringSequence source, Utf8SearchValues trimValues)

        /// <summary>
        /// Trim(Utf8SearchValues) - 検索値に一致する先頭と末尾の文字を全て削除する
        /// </summary>
        [Theory]
        [InlineData("##hi##", "#", "hi")]
        [InlineData("  hi  ", " ", "hi")]
        [InlineData("abcXcba", "abc", "X")]
        [InlineData("ababXabab", "ab", "X")]
        [InlineData("hello", "#", "hello")]
        [InlineData("", "#", "")]
        [InlineData("###", "#", "")]
        [InlineData("a#b", "#", "a#b")]
        [InlineData("\t\n hi \n\t", "\t\n ", "hi")]
        public void Trim_Utf8SearchValues_CharSearchValues_RemovesAllLeadingAndTrailingMatches(string sourceText, string searchValueTexts, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimValues = new Utf8SearchValues(searchValueTexts.ToCharArray());

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - マルチバイトの文字を検索値にした場合も文字単位で削除される
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_MultiByteCharSearchValues_RemovesThem()
        {
            // Arrange
            var source = Sequence("あいhiいいあ");
            ReadOnlySpan<char> values = new[] { 'あ', 'い' };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hi"), result.ToArray());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - サロゲートペアのルーンを検索値にできる
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_SupplementaryRuneSearchValues_RemovesThem()
        {
            // Arrange
            var source = Sequence("😀hi😀");
            ReadOnlySpan<Rune> values = new[] { new Rune(0x1F600) };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 文字列単位の検索値を複数指定すると前後の一致を全て削除する
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_MultipleUtf8StringMemorySearchValues_RemovesAllOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - IEnumerable で検索値を渡した場合も前後の一致を全て削除する
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_EnumerableUtf8StringMemorySearchValues_RemovesAllOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            IEnumerable<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 長い検索値が優先されるため "-" より "--" が先に削除される
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_LongestSearchValueWins_RemovesLongestFirst()
        {
            // Arrange
            var source = Sequence("----hi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["-", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - Utf8StringMultiSpan から作った検索値を削除できる
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_FromUtf8StringMultiSpan_RemovesAllOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            var multiSpan = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));
            var trimValues = new Utf8SearchValues(in multiSpan);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 境界値: ソースが検索値より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_SourceShorterThanSearchValue_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["abcd"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 削除結果は元のデータ上のスライスになる
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_LeadingMatchesRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("##hello");
            var source = new Utf8StringSequence(bytes);
            ReadOnlySpan<char> values = new[] { '#' };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 異常系: ソースが空でない場合に null を指定すると NullReferenceException となる
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_NullTrimValues_ThrowsNullReferenceException()
        {
            // Arrange
            Utf8SearchValues trimValues = null!;

            // Act & Assert
            Assert.Throws<NullReferenceException>(() => Sequence("hello").Trim(trimValues));
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 境界値: ソースが空なら検索値が null でも例外なく空が返る (先に長さで打ち切られるため)
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_NullTrimValuesWithEmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("");
            Utf8SearchValues trimValues = null!;

            // Act
            var result = source.Trim(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 異常系: 空の検索値セットは Utf8SearchValues を構築できない
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_EmptyCharSearchValues_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<char>()));
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 異常系: 長さ 0 の検索値を含むセットは Utf8SearchValues を構築できない
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_EmptyUtf8StringMemorySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new[] { Memory(string.Empty) }));
        }

        /// <summary>
        /// Trim(Utf8SearchValues) - 異常系: 単独サロゲートは UTF-8 に変換できない
        /// </summary>
        [Fact]
        public void Trim_Utf8SearchValues_LoneSurrogateChar_ThrowsEncoderFallbackException()
        {
            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => new Utf8SearchValues(new[] { '\uD800' }));
        }

        #endregion
    }
}
