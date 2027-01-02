// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// <see cref="Utf8StringMemory"/> の TrimStart 拡張メソッド (Utf8String/Utf8StringMemoryExpansions/TrimStart.cs) の単体テスト。
    /// TrimStart は先頭側の一致のみを削除し、末尾側の一致はそのまま保持する点に注目して検証する。
    /// </summary>
    public class Utf8StringMemoryExpansions_TrimStartTests
    {
        private static Utf8StringMemory Memory(string value) => new Utf8StringMemory(Encoding.UTF8.GetBytes(value));

        private static Utf8StringSpan Span(string value) => new Utf8StringSpan(Encoding.UTF8.GetBytes(value));

        private static Utf8StringMemory[] CreateMemories(string[] values)
        {
            var memories = new Utf8StringMemory[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                memories[i] = Memory(values[i]);
            }

            return memories;
        }

        #region TrimStart(this Utf8StringMemory source)

        /// <summary>
        /// TrimStart() - 正常系: 先頭の空白のみ削除され、末尾の空白はそのまま残る
        /// </summary>
        [Theory]
        [InlineData("  hello  ", "hello  ")]
        [InlineData(" \t\n hello ", "hello ")]
        [InlineData("   x", "x")]
        [InlineData(" hello", "hello")]
        public void TrimStart_NoArguments_LeadingWhitespaceRemovedTrailingPreserved(string sourceText, string expectedText)
        {
            // Arrange
            var source = Memory(sourceText);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart() - 正常系: ASCII の制御文字による空白 (\t \n \v \f \r) が削除される
        /// </summary>
        [Theory]
        [InlineData("\t")]
        [InlineData("\n")]
        [InlineData("\v")]
        [InlineData("\f")]
        [InlineData("\r")]
        public void TrimStart_NoArguments_AsciiControlWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Memory(whitespace + "x");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 正常系: Unicode の空白文字 (U+0085, U+00A0, U+1680, U+2000, U+2009, U+2028, U+2029, U+205F, U+3000) が削除される
        /// </summary>
        [Theory]
        [InlineData("\u0085")]
        [InlineData("\u00A0")]
        [InlineData("\u1680")]
        [InlineData("\u2000")]
        [InlineData("\u2009")]
        [InlineData("\u2028")]
        [InlineData("\u2029")]
        [InlineData("\u205F")]
        [InlineData("\u3000")]
        public void TrimStart_NoArguments_UnicodeWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Memory(whitespace + "x");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 否定系: 空白と判定されない U+200B (ZERO WIDTH SPACE) と U+FEFF (BOM) は削除されない
        /// </summary>
        [Theory]
        [InlineData("\u200Bx")]
        [InlineData("\uFEFFx")]
        public void TrimStart_NoArguments_ZeroWidthCharacters_AreNotTrimmed(string sourceText)
        {
            // Arrange
            var source = Memory(sourceText);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal(sourceText, result.ToString());
        }

        /// <summary>
        /// TrimStart() - 境界値: 空白のみのソースは空になる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_WhitespaceOnlySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(" \t\r\n ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart() - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart() - 境界値: null 配列から生成したソースは空として扱われる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_NullArraySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringMemory((byte[])null!);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart() - 境界値: 空白 1 文字のソースは空になる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_SingleWhitespaceSource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(" ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart() - 境界値: 空白ではない 1 文字のソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_SingleNonWhitespaceSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("x");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 否定系: 内部の空白は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_InteriorWhitespace_PreservesIt()
        {
            // Arrange
            var source = Memory("h e l l o");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("h e l l o", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 正常系: マルチバイト文字のソースでは先頭の空白のみ削除される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiByteSourceWithLeadingSpaces_RemovesOnlySpaces()
        {
            // Arrange
            var source = Memory("  あいう");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("あいう", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 正常系: 末尾の空白とマルチバイト文字は保持される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_TrailingSpacesAndMultiByte_PreservesThem()
        {
            // Arrange
            var source = Memory("あいう  ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("あいう  ", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 否定系: 先頭のサロゲートペア (絵文字) は空白ではないため削除されない
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_LeadingSupplementaryCharacter_IsNotTrimmed()
        {
            // Arrange
            var source = Memory("😀x");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("😀x", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 正常系: Slice した範囲内でのみ先頭の空白が削除される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_SliceOfSource_TrimsWithinSlice()
        {
            // Arrange
            var source = new Utf8StringMemory(Memory("  hello  ").AsMemory().Slice(2));

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 境界値: 先頭に空白が無い場合は同じバイト列が返る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_NoLeadingWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello   ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello   ", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hello   "), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimStart() - 正常系: 2 回適用しても結果は変わらない (冪等)
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_ApplyTwice_IsIdempotent()
        {
            // Arrange
            var source = Memory("   hello   ");

            // Act
            var once = source.TrimStart();
            var twice = once.TrimStart();

            // Assert
            Assert.Equal("hello   ", twice.ToString());
            Assert.Equal(once.Length, twice.Length);
        }

        /// <summary>
        /// TrimStart() - 境界値: 削除されたバイト数だけ Length が減少する
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_LengthReducedByLeadingWhitespaceBytes()
        {
            // Arrange
            var source = Memory(" \t hello");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello").Length, result.Length);
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, in Utf8StringMemory trimString)

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 正常系: 先頭で一致した削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingMatch_RemovesIt()
        {
            // Arrange
            var source = Memory("XXhello");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 正常系: 先頭で繰り返す削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_RepeatedLeadingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Memory("XXXXhello");
            var trimString = Memory("X");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 正常系: 末尾にある一致は削除されずに残る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("helloXX");
            var trimString = Memory("X");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("helloXX", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 否定系: 先頭に一致が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimString = Memory("X");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: 空の削除文字列を指定すると元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimString = Memory("");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            var trimString = Memory("X");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: ソースより長い削除文字列では何も削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            var trimString = Memory("abcdef");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: ソースと削除文字列が完全に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abc");
            var trimString = Memory("abc");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 否定系: 内部にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("hXXello");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hXXello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 正常系: マルチバイト文字の削除文字列を先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_MultiByteTrimString_RemovesIt()
        {
            // Arrange
            var source = Memory("ああhello");
            var trimString = Memory("あ");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: 同じ長さだが内容が異なる場合は何も削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_EqualLengthDifferentContent_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimString = Memory("world");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: 奇数個の一致では末尾に 1 文字残る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_OddNumberOfOccurrences_LeavesOneCharacter()
        {
            // Arrange
            var source = Memory("XXXXXhello");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("Xhello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: マルチバイト文字の一部バイト列では先頭が一致しないため削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_PartialByteSequenceAtStart_DoesNotTrim()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var trimString = new Utf8StringMemory(new byte[] { 0x81, 0x82 });

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal(3, result.Length);
            Assert.Equal(Encoding.UTF8.GetBytes("あ"), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 正常系: 空白 1 バイトを削除文字列として先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_SpaceTrimString_RemovesLeadingSpacesOnly()
        {
            // Arrange
            var source = Memory("  hello  ");
            var trimString = Memory(" ");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello  ", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, Utf8StringSpan trimString)

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 正常系: 先頭で一致した削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingMatch_RemovesIt()
        {
            // Arrange
            var source = Memory("XXhello");
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 正常系: 先頭で繰り返す削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_RepeatedLeadingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Memory("abababhello");
            var trimString = Span("ab");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 正常系: 末尾にある一致は削除されずに残る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("helloab");
            var trimString = Span("ab");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("helloab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 否定系: 先頭に一致が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimString = Span("X");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: 空の削除文字列を指定すると元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimString = Span("");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            var trimString = Span("X");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: ソースより長い削除文字列では何も削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            var trimString = Span("abcdef");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: ソースと削除文字列が完全に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abc");
            var trimString = Span("abc");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 否定系: 内部にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("abXabYab");
            var trimString = Span("ab");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("XabYab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 正常系: マルチバイト文字の削除文字列を先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_MultiByteTrimString_RemovesIt()
        {
            // Arrange
            var source = Memory("あいhello");
            var trimString = Span("あい");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 正常系: 結果は元のバイト列のスライスである
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingMatch_ResultIsSliceOfSource()
        {
            // Arrange
            var source = Memory("  hello");
            var trimString = Span(" ");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: 奇数個の一致では末尾に 1 バイト残る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_OddNumberOfOccurrences_LeavesOneByte()
        {
            // Arrange
            var source = Memory("XXXXXhello");
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("Xhello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: 1 バイト同士の一致で空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_SingleByteMatch_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("a");
            var trimString = Span("a");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 正常系: 削除文字列の末尾がソース末尾と重なっても正しく処理する
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_TrailingPartialMatch_PreservesRemainder()
        {
            // Arrange
            var source = Memory("helloa");
            var trimString = Span("ab");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("helloa", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 正常系: 空白を削除文字列として先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_SpaceTrimString_RemovesLeadingSpacesOnly()
        {
            // Arrange
            var source = Memory("  hello  ");
            var trimString = Span(" ");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello  ", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 正常系: 先頭にある集合内のバイト値がすべて削除される (バイト値の集合として扱う)
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_LeadingByteSetRemovesAllLeadingMatches()
        {
            // Arrange
            var source = Memory("aabbaa");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("bbaa", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 正常系: 複数のバイト値を指定すると先頭でどちらにも一致するバイトが削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_MultipleByteValues_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("abchi");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a', (byte)'b' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("chi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 正常系: 末尾にある一致バイトは削除されずに残る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_TrailingMatchingBytes_PreserveThem()
        {
            // Arrange
            var source = Memory("aabb");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'b' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("aabb", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 否定系: 先頭に一致するバイト値が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'z' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 境界値: 空のバイト集合では元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_EmptyTrimBytes_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<byte> trimBytes = default;

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 境界値: 先頭から末尾まで一致する場合は空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_AllBytesMatch_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("aaa");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 境界値: マルチバイト文字の先頭バイトだけを削除すると続きのバイトが残る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_PartialMultiByteSequence_LeavesRemainingBytes()
        {
            // Arrange
            var source = Memory("あiあ");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { 0xE3 };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal(6, result.Length);
            Assert.Equal(new byte[] { 0x81, 0x82, 0x69, 0xE3, 0x81, 0x82 }, result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 境界値: 1 バイトのソースと 1 バイトの削除値で空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_SingleByteSourceAndTrimValue_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("a");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 否定系: 一致バイトが内部以降にある場合はその位置までしか削除されない
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_InteriorMatchingByte_StopsAtFirstNonMatch()
        {
            // Arrange
            var source = Memory("babb");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'b' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("abb", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 正常系: 空白バイトを先頭から削除しても末尾の空白は残る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_SpaceByte_RemovesLeadingSpacesOnly()
        {
            // Arrange
            var source = Memory("  x  ");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)' ' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("x  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 正常系: 空白とタブの両方を先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_SpaceAndTabByteSet_RemovesLeadingWhitespaceOnly()
        {
            // Arrange
            var source = Memory(" \t x \t");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)' ', (byte)'\t' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("x \t", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, params ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 正常系: 先頭で一致した削除文字がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_LeadingMatch_RemovesAllOccurrences()
        {
            // Arrange
            var source = Memory("aaachi");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("chi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 正常系: 複数の削除文字を指定できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MultipleChars_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("abchii");
            ReadOnlySpan<char> trimChars = new[] { 'a', 'b' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("chii", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 正常系: マルチバイト文字を削除文字として先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MultiByteChar_RemovesIt()
        {
            // Arrange
            var source = Memory("ああhi");
            ReadOnlySpan<char> trimChars = new[] { 'あ' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 正常系: ASCII 文字とマルチバイト文字を混在させて削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MixedAsciiAndMultiByte_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("あa hi");
            ReadOnlySpan<char> trimChars = new[] { 'あ', 'a', ' ' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 正常系: 空白とタブを削除文字として先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_SpaceAndTab_RemovesLeadingWhitespaceOnly()
        {
            // Arrange
            var source = Memory(" \t hi \t");
            ReadOnlySpan<char> trimChars = new[] { ' ', '\t' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hi \t", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 否定系: 先頭に一致する文字が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<char> trimChars = new[] { 'x', 'y' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 否定系: 内部以降にある一致文字は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("zabiz");
            ReadOnlySpan<char> trimChars = new[] { 'a', 'b' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("zabiz", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 境界値: ソース全体が一致文字で構成されると空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("aaa");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 境界値: 削除文字を一つも指定しない場合は元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_EmptyCharSet_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<char> trimChars = Array.Empty<char>();

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 境界値: 同じ削除文字を重複指定しても結果は変わらない
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_DuplicateChars_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("aachi");
            ReadOnlySpan<char> trimChars = new[] { 'a', 'a' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("chi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 境界値: 1 文字のソースが一致すると空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_SingleCharacterSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("a");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 正常系: ソース中のサロゲートペアは削除対象でなければ保持される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_SupplementaryCharacterInSource_PreservesIt()
        {
            // Arrange
            var source = Memory("  😀hi");
            ReadOnlySpan<char> trimChars = new[] { ' ' };

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("😀hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 異常系: サロゲートペア上位だけの不正な文字を指定すると EncoderFallbackException となる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_LoneHighSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => Memory("hello").TrimStart(new[] { '\uD800' }));
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 異常系: サロゲートペア下位だけの不正な文字を指定すると EncoderFallbackException となる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_LoneLowSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => Memory("hello").TrimStart(new[] { '\uDC00' }));
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, params ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 正常系: 先頭で一致した削除ルーンがすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_LeadingMatch_RemovesAllOccurrences()
        {
            // Arrange
            var source = Memory("###hi");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 正常系: 複数の削除ルーンを指定できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_MultipleRunes_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("abchii");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('a'), new Rune('b') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("chii", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 正常系: マルチバイト文字のルーンを先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_MultiByteRune_RemovesIt()
        {
            // Arrange
            var source = Memory("あいhi");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('あ'), new Rune('い') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 正常系: サロゲートペア相当 (補助文字) のルーンを先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_SupplementaryRune_RemovesIt()
        {
            // Arrange
            var source = Memory("😀😀hi");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 正常系: 空白とタブのルーンを先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_SpaceAndTabRunes_RemovesLeadingWhitespaceOnly()
        {
            // Arrange
            var source = Memory(" \t hi \t");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(' '), new Rune('\t') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi \t", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 否定系: 先頭に一致するルーンが無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('x') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 否定系: 内部以降にある一致ルーンは削除されない
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("zabiz");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('a'), new Rune('b') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("zabiz", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 境界値: ソース全体が一致ルーンで構成されると空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("😀😀");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 境界値: 削除ルーンを一つも指定しない場合は元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_EmptyRuneSet_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<Rune> trimRunes = Array.Empty<Rune>();

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('a') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 境界値: 同じ削除ルーンを重複指定しても結果は変わらない
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_DuplicateRunes_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("##hi");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#'), new Rune('#') };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 正常系: 削除ルーンより短いソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_SourceShorterThanRune_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("h");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("h", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 正常系: 末尾の一致ルーンは保持される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_TrailingRune_PreservesIt()
        {
            // Arrange
            var source = Memory("hi😀");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi😀", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, in Utf8StringMultiSpan trimStrings)

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 正常系: 2 つの削除文字列の先頭の出現がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_TwoTrimStrings_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Memory("ab--hi");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 正常系: 3 つの削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_ThreeTrimStrings_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Memory("ab--##hi");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"), Memory("##"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 正常系: 同じ位置で複数一致する場合は長い削除文字列が優先される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_LongestTrimStringWins()
        {
            // Arrange
            var source = Memory("--hi");
            var trimStrings = new Utf8StringMultiSpan(Memory("-"), Memory("--"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 正常系: 先頭で繰り返す削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_RepeatedLeadingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Memory("abababhi");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 正常系: マルチバイト文字を含む削除文字列を先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_MultiByteTrimStrings_RemovesThem()
        {
            // Arrange
            var source = Memory("あ-い-hi");
            var trimStrings = new Utf8StringMultiSpan(Memory("あ"), Memory("-"), Memory("い"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 正常系: サロゲートペアを含む削除文字列を先頭から削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_SupplementaryTrimString_RemovesIt()
        {
            // Arrange
            var source = Memory("\U0001F600hi");
            var trimStrings = new Utf8StringMultiSpan(Memory("\U0001F600"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 否定系: 先頭に一致する削除文字列が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 否定系: 内部以降にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("XabYab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("XabYab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 境界値: ソース全体が削除文字列に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 境界値: 削除文字列を 1 つも保持しないコンテナでは元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_DefaultContainer_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimStrings = default(Utf8StringMultiSpan);

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 境界値: 255 バイトの削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_MaximumLengthTrimString_RemovesIt()
        {
            // Arrange
            var source = Memory(new string('a', 255) + "hi");
            var trimStrings = new Utf8StringMultiSpan(Memory(new string('a', 255)));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 異常系: 空の削除文字列を含むコンテナは ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_EmptyTrimString_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(Memory(string.Empty), Memory("ab")));
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 異常系: 255 バイトを超える削除文字列は ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_TrimStringExceedingMaxLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(Memory(new string('a', 256))));
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: 複数の削除文字列の先頭の出現がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_MultipleTrimStrings_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Memory("ab--hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 否定系: 先頭に一致する削除文字列が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: ソース全体が削除文字列に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: 削除文字列を一つも指定しない場合は元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_NoTrimValuesSupplied_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 否定系: 内部以降にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("XabYab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("XabYab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: 削除文字列より短いソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_SourceShorterThanTrimStrings_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["abcd", "--"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: ソースと削除文字列が完全に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_TrimStringEqualsSource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abc");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["abc"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: UTF-8 のマルチバイト境界をまたぐ削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_MultiByteUtf8Boundary_RemovesThem()
        {
            // Arrange
            var source = Memory("ああ-い-hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["あ", "い", "-"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: サロゲートペアを含む削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_SupplementaryCharacter_RemovesIt()
        {
            // Arrange
            var source = Memory("\U0001F600\U0001F600hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["\U0001F600"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: Slice したソースに対しても正しく先頭を削除する
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_SliceOfSource_TrimsWithinSlice()
        {
            // Arrange
            var source = new Utf8StringMemory(Memory("zzabhi").AsMemory().Slice(2));
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: 同じ位置で複数一致する場合は長い削除文字列が優先される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_LongestTrimStringWins()
        {
            // Arrange
            var source = Memory("--hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["-", "--"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: 末尾にある一致は削除されずに残る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("hiab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hiab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空の削除文字列を指定しても無限ループせず元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithNonEmptySource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空と非空の削除文字列を混ぜても非空の一致だけが削除される
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptyAndNonEmptyTrimStrings_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("--hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["--", string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): すべての削除文字列が空では無限ループせず元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_AllEmptyTrimStrings_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, string.Empty, string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("  hello  ", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空白のみのソースで空の削除文字列を指定しても無限ループしない
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithWhitespaceSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("   ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("   ", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空のソースに空の削除文字列を指定しても無限ループしない
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithEmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(string.Empty);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空の削除文字列が混在しても先頭の一致は正しく削除される
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_MultipleEmptyTrimStringsWithLeadingMatch_RemovesMatch()
        {
            // Arrange
            var source = Memory("ababhi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", string.Empty, string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        #endregion

        #region TrimStart(this Utf8StringMemory source, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: 文字から作成した検索値で先頭の一致がすべて削除される (末尾は残る)
        /// </summary>
        [Theory]
        [InlineData("###hi", "#", "hi")]
        [InlineData("abchii", "ab", "chii")]
        [InlineData("  hi  ", " ", "hi  ")]
        [InlineData("hello", "x", "hello")]
        public void TrimStart_Utf8SearchValues_CharSearchValues_RemovesLeadingMatches(string sourceText, string searchValueTexts, string expectedText)
        {
            // Arrange
            var source = Memory(sourceText);
            var trimValues = new Utf8SearchValues(searchValueTexts.ToCharArray());

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: マルチバイト文字の検索値で先頭の一致が削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultiByteCharSearchValues_RemovesThem()
        {
            // Arrange
            var source = Memory("ああhi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["あ"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: 補助文字の検索値で先頭の一致が削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_SupplementaryRuneSearchValues_RemovesThem()
        {
            // Arrange
            var source = Memory("\U0001F600\U0001F600hi");
            ReadOnlySpan<Rune> values = new[] { new Rune(0x1F600) };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: Utf8StringMemory のスパンから作成した検索値で先頭の一致が削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultipleUtf8StringMemorySearchValues_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Memory("ab--hi--ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi--ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: IEnumerable で検索値を渡した場合も先頭の一致が削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EnumerableUtf8StringMemorySearchValues_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Memory("--abhi");
            IEnumerable<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: 同じ位置で複数一致する場合は長い検索値が優先される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_LongestSearchValueWins()
        {
            // Arrange
            var source = Memory("--hi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["-", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: Utf8StringMultiSpan から作成した検索値で先頭の一致が削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_FromUtf8StringMultiSpan_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Memory("ab--hi");
            var multiSpan = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));
            var trimValues = new Utf8SearchValues(in multiSpan);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: 検索値より短いソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_SourceShorterThanSearchValue_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["abcd"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: 削除結果は元のバイト列のスライスである
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_LeadingMatchesRemoved_ResultIsSliceOfSource()
        {
            // Arrange
            var source = Memory("  hello");
            var trimValues = new Utf8SearchValues(" ".ToCharArray());

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: 末尾にある一致は削除されずに残る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("hiab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hiab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 否定系: 内部以降にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("XabYab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("XabYab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: ソース全体が検索値に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: 空のソースは検索値があっても空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 正常系: 空白とタブの検索値で先頭の空白だけが削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_WhitespaceSearchValues_RemovesLeadingWhitespaceOnly()
        {
            // Arrange
            var source = Memory(" \t hi \t");
            var trimValues = new Utf8SearchValues(new[] { ' ', '\t' });

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi \t", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: 先頭に一致が無い場合は同じバイト列が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_NoLeadingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello  ");
            var trimValues = new Utf8SearchValues(" ".ToCharArray());

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello  "), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: 同じ検索値を重複指定しても結果は変わらない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_DuplicateSearchValues_RemovesLeadingMatches()
        {
            // Arrange
            var source = Memory("ababhi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 異常系: ソースが空でない場合に null を指定すると NullReferenceException となる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_NullTrimValues_ThrowsNullReferenceException()
        {
            // Arrange
            Utf8SearchValues trimValues = null!;

            // Act & Assert
            Assert.Throws<NullReferenceException>(() => Memory("hello").TrimStart(trimValues));
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: ソースが空なら検索値が null でも例外なく空が返る (先に長さで打ち切られるため)
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_NullTrimValuesWithEmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            Utf8SearchValues trimValues = null!;

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 異常系: 空の文字集合から検索値を作成すると ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EmptyCharSearchValues_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<char>()));
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 異常系: 空の削除文字列を検索値として指定すると ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EmptyUtf8StringMemorySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new[] { Memory(string.Empty) }));
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 異常系: サロゲートペア上位だけの不正な文字から検索値を作成すると EncoderFallbackException となる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_LoneSurrogateChar_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => new Utf8SearchValues(new[] { '\uD800' }));
        }

        #endregion
    }
}
