// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// <see cref="Utf8StringMemory"/> の TrimEnd 拡張メソッド (Utf8String/Utf8StringMemoryExpansions/TrimEnd.cs) の単体テスト。
    /// TrimEnd は末尾側の一致のみを削除し、先頭側の一致はそのまま保持する点に注目して検証する。
    /// </summary>
    public class Utf8StringMemoryExpansions_TrimEndTests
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

        #region TrimEnd(this Utf8StringMemory source)

        /// <summary>
        /// TrimEnd() - 正常系: 末尾の空白のみ削除され、先頭の空白はそのまま残る
        /// </summary>
        [Theory]
        [InlineData("  hello  ", "  hello")]
        [InlineData(" hello ", " hello")]
        [InlineData("x   ", "x")]
        [InlineData("hello ", "hello")]
        [InlineData("hello \t\n ", "hello")]
        [InlineData("   hello", "   hello")]
        public void TrimEnd_NoArguments_TrailingWhitespaceRemovedLeadingPreserved(string sourceText, string expectedText)
        {
            // Arrange
            var source = Memory(sourceText);

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 正常系: ASCII の制御文字による空白 (\t \n \v \f \r) が末尾から削除される
        /// </summary>
        [Theory]
        [InlineData("\t")]
        [InlineData("\n")]
        [InlineData("\v")]
        [InlineData("\f")]
        [InlineData("\r")]
        public void TrimEnd_NoArguments_AsciiControlWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Memory("x" + whitespace);

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 正常系: Unicode の空白文字 (U+0085, U+00A0, U+1680, U+2000, U+2009, U+2028, U+2029, U+205F, U+3000) が末尾から削除される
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
        public void TrimEnd_NoArguments_UnicodeWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Memory("x" + whitespace);

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 否定系: 空白と判定されない U+200B (ZERO WIDTH SPACE) と U+FEFF (BOM) は末尾にあっても削除されない
        /// </summary>
        [Theory]
        [InlineData("x\u200B")]
        [InlineData("x\uFEFF")]
        public void TrimEnd_NoArguments_ZeroWidthCharacters_AreNotTrimmed(string sourceText)
        {
            // Arrange
            var source = Memory(sourceText);

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(sourceText, result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 境界値: 空白のみのソースは空になる
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_WhitespaceOnlySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(" \t\r\n ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd() - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd() - 境界値: null 配列から生成したソースは空として扱われる
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_NullArraySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringMemory((byte[])null!);

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd() - 境界値: 空白 1 文字のソースは空になる
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_SingleWhitespaceSource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(" ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd() - 境界値: 空白ではない 1 文字のソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_SingleNonWhitespaceSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("x");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 否定系: 内部の空白は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_InteriorWhitespace_PreservesIt()
        {
            // Arrange
            var source = Memory("h e l l o");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("h e l l o", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 正常系: マルチバイト文字のソースでは末尾の空白のみ削除される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_MultiByteSourceWithTrailingSpaces_RemovesOnlySpaces()
        {
            // Arrange
            var source = Memory("あいう  ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("あいう", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 正常系: 先頭の空白とマルチバイト文字は保持される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_LeadingSpacesAndMultiByte_PreservesThem()
        {
            // Arrange
            var source = Memory("  あいう");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("  あいう", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 否定系: 末尾のサロゲートペア (絵文字) は空白ではないため削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_TrailingSupplementaryCharacter_IsNotTrimmed()
        {
            // Arrange
            var source = Memory("x\U0001F600");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("x\U0001F600", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 正常系: Slice した範囲内でのみ末尾の空白が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_SliceOfSource_TrimsWithinSlice()
        {
            // Arrange
            // "  hello  " の先頭 8 バイト ("  hello ") のみを対象にする
            var source = new Utf8StringMemory(Memory("  hello  ").AsMemory().Slice(0, 8));

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("  hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 境界値: 末尾に空白が無い場合は同じバイト列が返る
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_NoTrailingWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("   hello");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("   hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("   hello"), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimEnd() - 正常系: 2 回適用しても結果は変わらない (冪等)
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_ApplyTwice_IsIdempotent()
        {
            // Arrange
            var source = Memory("   hello   ");

            // Act
            var once = source.TrimEnd();
            var twice = once.TrimEnd();

            // Assert
            Assert.Equal("   hello", twice.ToString());
            Assert.Equal(once.Length, twice.Length);
        }

        /// <summary>
        /// TrimEnd() - 境界値: 削除されたバイト数だけ Length が減少する
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_LengthReducedByTrailingWhitespaceBytes()
        {
            // Arrange
            var source = Memory("hello \t ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello").Length, result.Length);
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, in Utf8StringMemory trimString)

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 正常系: 末尾で一致した削除文字列が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Memory("helloXX");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 正常系: 末尾で繰り返す削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_RepeatedTrailingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Memory("helloababab");
            var trimString = Memory("ab");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 否定系: 先頭にだけ一致があっても削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_LeadingMatchOnly_PreservesIt()
        {
            // Arrange
            var source = Memory("XXhello");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("XXhello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 正常系: 先頭と末尾の両方に一致があっても末尾だけが削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_LeadingAndTrailingMatch_RemovesOnlyTrailing()
        {
            // Arrange
            var source = Memory("XXhelloXX");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("XXhello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: 空の削除文字列では何も削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimString = Memory(string.Empty);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(string.Empty);
            var trimString = Memory("XX");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: 削除文字列の方が長い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            var trimString = Memory("abcdef");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: ソースと削除文字列が完全に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abc");
            var trimString = Memory("abc");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: 削除文字列が繰り返すだけのソースは空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_OnlyRepeatedTrimStrings_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("ababab");
            var trimString = Memory("ab");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 否定系: 内部の一致は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_InteriorMatch_PreservesIt()
        {
            // Arrange
            var source = Memory("hXXi");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hXXi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 正常系: マルチバイト文字が末尾で一致して削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_MultiByteTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Memory("helloあ");
            var trimString = Memory("あ");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: マルチバイト文字の一部バイト列が末尾に一致するとバイト単位で削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_PartialByteSequenceAtEnd_TrimsAsBytes()
        {
            // Arrange
            // "あ" = E3 81 82。末尾 2 バイト (81 82) が削除文字列と一致するため、残るのは先頭バイト E3 のみ
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var trimString = new Utf8StringMemory(new byte[] { 0x81, 0x82 });

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(1, result.Length);
            Assert.Equal(new byte[] { 0xE3 }, result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 正常系: 空白 1 バイトを削除文字列として末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SpaceTrimString_RemovesTrailingSpacesOnly()
        {
            // Arrange
            var source = Memory("  hello  ");
            var trimString = Memory(" ");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("  hello", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, Utf8StringSpan trimString)

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 正常系: 末尾で一致した削除文字列が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_TrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Memory("helloXX");
            var trimString = Span("XX");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 正常系: 末尾で繰り返す削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_RepeatedTrailingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Memory("helloababab");
            var trimString = Span("ab");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 否定系: 先頭にだけ一致があっても削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_LeadingMatchOnly_PreservesIt()
        {
            // Arrange
            var source = Memory("XXhello");
            var trimString = Span("XX");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("XXhello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 正常系: 先頭と末尾の両方に一致があっても末尾だけが削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_LeadingAndTrailingMatch_RemovesOnlyTrailing()
        {
            // Arrange
            var source = Memory("XXhelloXX");
            var trimString = Span("XX");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("XXhello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 正常系: 先頭に削除文字列が残る場合、末尾分だけを削除する
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_TrailingMatchesWithLeadingRemainder_KeepsLeading()
        {
            // Arrange
            var source = Memory("abXabab");
            var trimString = Span("ab");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("abX", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: 空の削除文字列では何も削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimString = Span(string.Empty);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(string.Empty);
            var trimString = Span("XX");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: 削除文字列の方が長い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            var trimString = Span("abcdef");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: ソースと削除文字列が完全に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abc");
            var trimString = Span("abc");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: 削除文字列が繰り返すだけのソースは空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_OnlyRepeatedTrimStrings_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("ababab");
            var trimString = Span("ab");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 否定系: 内部の一致は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_InteriorMatch_PreservesIt()
        {
            // Arrange
            var source = Memory("hXXi");
            var trimString = Span("XX");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hXXi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 正常系: マルチバイト文字が末尾で一致して削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_MultiByteTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Memory("helloあ");
            var trimString = Span("あ");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: マルチバイト文字の一部バイト列が末尾に一致するとバイト単位で削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_PartialByteSequenceAtEnd_TrimsAsBytes()
        {
            // Arrange
            // "あ" = E3 81 82。末尾 2 バイト (81 82) が削除文字列と一致するため、残るのは先頭バイト E3 のみ
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ"));
            var trimString = new Utf8StringMemory(new byte[] { 0x81, 0x82 });

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(1, result.Length);
            Assert.Equal(new byte[] { 0xE3 }, result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 正常系: 空白 1 バイトを削除文字列として末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_SpaceTrimString_RemovesTrailingSpacesOnly()
        {
            // Arrange
            var source = Memory("  hello  ");
            var trimString = Span(" ");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("  hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: 削除結果は元バイト列の先頭側スライスである
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_ResultIsSliceOfSourceBytes()
        {
            // Arrange
            var source = Memory("helloXX");
            var trimString = Span("XX");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.AsSpan().ToArray());
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 正常系: 末尾にある集合内のバイト値がすべて削除される (バイト値の集合として扱う)
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_TrailingByteSetRemovesAllTrailingMatches()
        {
            // Arrange
            var source = Memory("aabbaa");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("aabb", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 正常系: 複数のバイト値を指定すると末尾でどちらにも一致するバイトが削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultipleByteValues_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("chiab");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a', (byte)'b' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("chi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 正常系: 先頭にある一致バイトは削除されずに残る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_LeadingMatchingBytes_PreserveThem()
        {
            // Arrange
            var source = Memory("bbaa");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'b' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("bbaa", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 否定系: 末尾に一致するバイト値が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'z' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 否定系: 内部にある一致バイトは削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_InteriorMatchingBytes_PreserveThem()
        {
            // Arrange
            var source = Memory("abca");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'b' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("abca", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: 空のバイト集合では何も削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_EmptyTrimBytes_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: すべてのバイトが集合に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_AllBytesMatch_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("aaa");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(string.Empty);
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'a' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: マルチバイト文字の一部バイトが末尾で一致するとバイト単位で削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_PartialMultiByteBytesAtEnd_AreRemoved()
        {
            // Arrange
            // "あiあ" = E3 81 82 69 E3 81 82。末尾の 82 のみが集合に一致して削除される
            var source = Memory("あiあ");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { 0x82 };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(new byte[] { 0xE3, 0x81, 0x82, 0x69, 0xE3, 0x81 }, result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 正常系: 複数のマルチバイト部分バイトを指定すると末尾から続けて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultipleMultiByteValues_RemovesConsecutiveBytes()
        {
            // Arrange
            // "あい" = E3 81 82 E3 81 84。末尾から 84, 81 が削除され、E3 で停止する
            var source = Memory("あい");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { 0x81, 0x84 };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(new byte[] { 0xE3, 0x81, 0x82, 0xE3 }, result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 正常系: NUL のような制御バイト値も末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_ControlByteValues_RemovesThem()
        {
            // Arrange
            var source = Memory("hi\0\0");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { 0x00 };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 正常系: Slice した範囲内でのみ末尾のバイトが削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_SliceOfSource_TrimsWithinSlice()
        {
            // Arrange
            // "helloXX" の先頭 6 バイト ("helloX") のみを対象にする
            var source = new Utf8StringMemory(Memory("helloXX").AsMemory().Slice(0, 6));
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'X' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: 削除結果は元バイト列の先頭側スライスである
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_ResultIsSliceOfSourceBytes()
        {
            // Arrange
            var source = Memory("aabb");
            ReadOnlySpan<byte> trimBytes = stackalloc byte[] { (byte)'b' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("aa"), result.AsSpan().ToArray());
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, params ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 正常系: 末尾で一致した削除文字がすべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_TrailingMatch_RemovesAllOccurrences()
        {
            // Arrange
            var source = Memory("chiaaa");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("chi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 正常系: 複数の削除文字を指定できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_MultipleChars_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("chiabb");
            ReadOnlySpan<char> trimChars = new[] { 'a', 'b' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("chi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 正常系: マルチバイト文字を削除文字として末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_MultiByteChar_RemovesIt()
        {
            // Arrange
            var source = Memory("hiああ");
            ReadOnlySpan<char> trimChars = new[] { 'あ' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 正常系: ASCII 文字とマルチバイト文字を混在させて削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_MixedAsciiAndMultiByte_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("hi aあ");
            ReadOnlySpan<char> trimChars = new[] { 'あ', 'a', ' ' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 正常系: 空白とタブを削除文字として末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_SpaceAndTab_RemovesTrailingWhitespaceOnly()
        {
            // Arrange
            var source = Memory("\t hi \t");
            ReadOnlySpan<char> trimChars = new[] { ' ', '\t' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("\t hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 否定系: 末尾に一致する文字が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<char> trimChars = new[] { 'x', 'y' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 否定系: 内部より手前にある一致文字は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("zabiz");
            ReadOnlySpan<char> trimChars = new[] { 'a', 'b' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("zabiz", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 境界値: ソース全体が一致文字で構成されると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("aaa");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 境界値: 削除文字を一つも指定しない場合は元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_EmptyCharSet_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<char> trimChars = Array.Empty<char>();

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 境界値: 同じ削除文字を重複指定しても結果は変わらない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_DuplicateChars_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("chiaa");
            ReadOnlySpan<char> trimChars = new[] { 'a', 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("chi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 境界値: 1 文字のソースが一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_SingleCharacterSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("a");
            ReadOnlySpan<char> trimChars = new[] { 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 正常系: ソース中のサロゲートペアは削除対象でなければ保持される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_SupplementaryCharacterInSource_PreservesIt()
        {
            // Arrange
            var source = Memory("😀hi  ");
            ReadOnlySpan<char> trimChars = new[] { ' ' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("😀hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 異常系: サロゲートペア上位だけの不正な文字を指定すると EncoderFallbackException となる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_LoneHighSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => Memory("hello").TrimEnd(new[] { '\uD800' }));
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 異常系: サロゲートペア下位だけの不正な文字を指定すると EncoderFallbackException となる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_LoneLowSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => Memory("hello").TrimEnd(new[] { '\uDC00' }));
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, params ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 正常系: 末尾で一致した削除ルーンがすべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_TrailingMatch_RemovesAllOccurrences()
        {
            // Arrange
            var source = Memory("hi###");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 正常系: 複数の削除ルーンを指定できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MultipleRunes_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("chiiab");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('a'), new Rune('b') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("chii", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 正常系: マルチバイト文字のルーンを末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MultiByteRune_RemovesIt()
        {
            // Arrange
            var source = Memory("hiあい");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('あ'), new Rune('い') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 正常系: サロゲートペア相当 (補助文字) のルーンを末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_SupplementaryRune_RemovesIt()
        {
            // Arrange
            var source = Memory("hi😀😀");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 正常系: 空白とタブのルーンを末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_SpaceAndTabRunes_RemovesTrailingWhitespaceOnly()
        {
            // Arrange
            var source = Memory("\t hi \t");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(' '), new Rune('\t') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("\t hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 否定系: 末尾に一致するルーンが無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('x') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 否定系: 内部より手前にある一致ルーンは削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("zabiz");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('a'), new Rune('b') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("zabiz", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 境界値: ソース全体が一致ルーンで構成されると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("😀😀");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 境界値: 削除ルーンを一つも指定しない場合は元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_EmptyRuneSet_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<Rune> trimRunes = Array.Empty<Rune>();

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('a') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 境界値: 同じ削除ルーンを重複指定しても結果は変わらない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_DuplicateRunes_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("hi##");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune('#'), new Rune('#') };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 正常系: 削除ルーンより短いソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_SourceShorterThanRune_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("h");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("h", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 正常系: 先頭の一致ルーンは保持される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_LeadingRune_PreservesIt()
        {
            // Arrange
            var source = Memory("😀hi");
            ReadOnlySpan<Rune> trimRunes = new[] { new Rune(0x1F600) };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("😀hi", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, in Utf8StringMultiSpan trimStrings)

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 正常系: 2 つの削除文字列の末尾の出現がすべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_TwoTrimStrings_RemovesTrailingOccurrences()
        {
            // Arrange
            var source = Memory("hi--ab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 正常系: 3 つの削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_ThreeTrimStrings_RemovesTrailingOccurrences()
        {
            // Arrange
            var source = Memory("hi##--ab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"), Memory("##"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 正常系: 同じ位置で複数一致する場合は長い削除文字列が優先される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_LongestTrimStringWins()
        {
            // Arrange
            var source = Memory("hi--");
            var trimStrings = new Utf8StringMultiSpan(Memory("-"), Memory("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 正常系: 末尾で繰り返す削除文字列がすべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_RepeatedTrailingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Memory("hiababab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 正常系: マルチバイト文字を含む削除文字列を末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MultiByteTrimStrings_RemovesThem()
        {
            // Arrange
            var source = Memory("hiあ-い");
            var trimStrings = new Utf8StringMultiSpan(Memory("あ"), Memory("-"), Memory("い"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 正常系: サロゲートペアを含む削除文字列を末尾から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_SupplementaryTrimString_RemovesIt()
        {
            // Arrange
            var source = Memory("hi\U0001F600");
            var trimStrings = new Utf8StringMultiSpan(Memory("\U0001F600"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 否定系: 末尾に一致する削除文字列が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 否定系: 内部より手前にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("XabY");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("XabY", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 否定系: 先頭にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_LeadingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("abhi");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("abhi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: ソース全体が削除文字列に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: 削除文字列を 1 つも保持しないコンテナでは元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_DefaultContainer_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            var trimStrings = default(Utf8StringMultiSpan);

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: 255 バイトの削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MaximumLengthTrimString_RemovesIt()
        {
            // Arrange
            var source = Memory("hi" + new string('a', 255));
            var trimStrings = new Utf8StringMultiSpan(Memory(new string('a', 255)));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 異常系: 空の削除文字列を含むコンテナは ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_EmptyTrimString_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(Memory(string.Empty), Memory("ab")));
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 異常系: 255 バイトを超える削除文字列は ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_TrimStringExceedingMaxLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(Memory(new string('a', 256))));
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: 複数の削除文字列の末尾の出現がすべて削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultipleTrimStrings_RemovesTrailingOccurrences()
        {
            // Arrange
            var source = Memory("hi--ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 否定系: 末尾に一致する削除文字列が無い場合はそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: ソース全体が削除文字列に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: 削除文字列を一つも指定しない場合は元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_NoTrimValuesSupplied_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 否定系: 内部より手前にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("XabY");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("XabY", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: 削除文字列より短いソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_SourceShorterThanTrimStrings_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["abcd", "--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: ソースと削除文字列が完全に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_TrimStringEqualsSource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abc");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["abc"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: UTF-8 のマルチバイト境界をまたぐ削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultiByteUtf8Boundary_RemovesThem()
        {
            // Arrange
            var source = Memory("hiあ-い");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["あ", "い", "-"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: サロゲートペアを含む削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_SupplementaryCharacter_RemovesIt()
        {
            // Arrange
            var source = Memory("hi\U0001F600\U0001F600");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["\U0001F600"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: Slice したソースに対しても正しく末尾を削除する
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_SliceOfSource_TrimsWithinSlice()
        {
            // Arrange
            var source = new Utf8StringMemory(Memory("hiabzz").AsMemory().Slice(0, 4));
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 正常系: 同じ位置で複数一致する場合は長い削除文字列が優先される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_LongestTrimStringWins()
        {
            // Arrange
            var source = Memory("hi--");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["-", "--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 否定系: 先頭にある一致は削除されずに残る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_LeadingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("abhi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("abhi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空の削除文字列を指定しても無限ループせず元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithNonEmptySource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空と非空の削除文字列を混ぜても非空の一致だけが削除される
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyAndNonEmptyTrimStrings_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("hi--");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["--", string.Empty]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): すべての削除文字列が空では無限ループせず元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_AllEmptyTrimStrings_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("  hello  ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, string.Empty, string.Empty]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("  hello  ", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空白のみのソースで空の削除文字列を指定しても無限ループしない
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithWhitespaceSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("   ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("   ", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空のソースに空の削除文字列を指定しても無限ループしない
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithEmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory(string.Empty);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 異常系 (回帰防止): 空の削除文字列が混在しても末尾の一致は正しく削除される
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultipleEmptyTrimStringsWithTrailingMatch_RemovesMatch()
        {
            // Arrange
            var source = Memory("hiabab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", string.Empty, string.Empty]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        #endregion

        #region TrimEnd(this Utf8StringMemory source, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: 文字から作成した検索値で末尾の一致がすべて削除される (先頭は残る)
        /// </summary>
        [Theory]
        [InlineData("hi###", "#", "hi")]
        [InlineData("hiab", "ab", "hi")]
        [InlineData("  hi  ", " ", "  hi")]
        [InlineData("hello", "x", "hello")]
        public void TrimEnd_Utf8SearchValues_CharSearchValues_RemovesTrailingMatches(string sourceText, string searchValueTexts, string expectedText)
        {
            // Arrange
            var source = Memory(sourceText);
            var trimValues = new Utf8SearchValues(searchValueTexts.ToCharArray());

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: マルチバイト文字の検索値で末尾の一致が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultiByteCharSearchValues_RemovesThem()
        {
            // Arrange
            var source = Memory("hiああ");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["あ"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: 補助文字の検索値で末尾の一致が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_SupplementaryRuneSearchValues_RemovesThem()
        {
            // Arrange
            var source = Memory("hi\U0001F600\U0001F600");
            ReadOnlySpan<Rune> values = new[] { new Rune(0x1F600) };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: Utf8StringMemory のスパンから作成した検索値で末尾の一致が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultipleUtf8StringMemorySearchValues_RemovesTrailingOccurrences()
        {
            // Arrange
            var source = Memory("ab--hi--ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("ab--hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: IEnumerable で検索値を渡した場合も末尾の一致が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EnumerableUtf8StringMemorySearchValues_RemovesTrailingOccurrences()
        {
            // Arrange
            var source = Memory("hi--ab");
            IEnumerable<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: 同じ位置で複数一致する場合は長い検索値が優先される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_LongestSearchValueWins()
        {
            // Arrange
            var source = Memory("hi--");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["-", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: Utf8StringMultiSpan から作成した検索値で末尾の一致が削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_FromUtf8StringMultiSpan_RemovesTrailingOccurrences()
        {
            // Arrange
            var source = Memory("hiab--");
            var multiSpan = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));
            var trimValues = new Utf8SearchValues(in multiSpan);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: 検索値より短いソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_SourceShorterThanSearchValue_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["abcd"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: 削除結果は元のバイト列のスライスである
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_TrailingMatchesRemoved_ResultIsSliceOfSource()
        {
            // Arrange
            var source = Memory("  hello  ");
            var trimValues = new Utf8SearchValues(" ".ToCharArray());

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("  hello"), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 否定系: 先頭にある一致は削除されずに残る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_LeadingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("abhi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("abhi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 否定系: 内部より手前にある一致は削除されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Memory("XabY");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("XabY", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: ソース全体が検索値に一致すると空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EntireSourceMatches_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("abab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: 空のソースは検索値があっても空のまま返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 正常系: 空白とタブの検索値で末尾の空白だけが削除される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_WhitespaceSearchValues_RemovesTrailingWhitespaceOnly()
        {
            // Arrange
            var source = Memory("\t hi \t");
            var trimValues = new Utf8SearchValues(new[] { ' ', '\t' });

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("\t hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: 末尾に一致が無い場合は同じバイト列が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_NoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Memory("  hello");
            var trimValues = new Utf8SearchValues(" ".ToCharArray());

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("  hello"), result.AsSpan().ToArray());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: 同じ検索値を重複指定しても結果は変わらない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_DuplicateSearchValues_RemovesTrailingMatches()
        {
            // Arrange
            var source = Memory("hiabab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 異常系: ソースが空でない場合に null を指定すると NullReferenceException となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_NullTrimValues_ThrowsNullReferenceException()
        {
            // Arrange
            Utf8SearchValues trimValues = null!;

            // Act & Assert
            Assert.Throws<NullReferenceException>(() => Memory("hello").TrimEnd(trimValues));
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: ソースが空なら検索値が null でも例外なく空が返る (先に長さで打ち切られるため)
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_NullTrimValuesWithEmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Memory("");
            Utf8SearchValues trimValues = null!;

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 異常系: 空の文字集合から検索値を作成すると ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EmptyCharSearchValues_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<char>()));
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 異常系: 空の削除文字列を検索値として指定すると ArgumentOutOfRangeException となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EmptyUtf8StringMemorySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new[] { Memory(string.Empty) }));
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 異常系: サロゲートペア上位だけの不正な文字から検索値を作成すると EncoderFallbackException となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_LoneSurrogateChar_ThrowsEncoderFallbackException()
        {
            // Arrange & Act & Assert
            Assert.Throws<EncoderFallbackException>(() => new Utf8SearchValues(new[] { '\uD800' }));
        }

        #endregion
    }
}
