// Copyright (c) 2027 Copilot (AI)

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequence の TrimEnd 拡張メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_TrimEndTests
    {
        private static Utf8StringSequence Sequence(string value) => new Utf8StringSequence(Encoding.UTF8.GetBytes(value));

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

        /// <summary>
        /// 文字列を構成する各文字を <see cref="Rune"/> の配列として返します。
        /// </summary>
        private static Rune[] Runes(string value) => [.. value.EnumerateRunes()];

        /// <summary>
        /// 各要素を独立したセグメントとするマルチセグメントの Utf8StringSequence を作成します。
        /// </summary>
        private static Utf8StringSequence MultiSegment(params string[] segments)
        {
            var builder = new Utf8StringBuilder();
            foreach (var segment in segments)
            {
                builder.Append(Memory(segment));
            }

            return builder.AsStringSequence();
        }

        /// <summary>
        /// 文字列の UTF-8 バイト列を指定した長さで区切ってマルチセグメントの Utf8StringSequence を作成します。
        /// </summary>
        /// <remarks>
        /// マルチバイト文字の途中やセグメント境界にまたがる一致を検証するために使用します。
        /// </remarks>
        private static Utf8StringSequence SegmentsOf(string value, params int[] segmentLengths)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            var builder = new Utf8StringBuilder();
            int offset = 0;
            foreach (int length in segmentLengths)
            {
                builder.Append(new Utf8StringMemory(bytes.AsMemory(offset, length)));
                offset += length;
            }

            Assert.Equal(bytes.Length, offset);
            return builder.AsStringSequence();
        }

        #region TrimEnd(this Utf8StringSequence source)

        /// <summary>
        /// TrimEnd() - 末尾の空白文字が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_TrailingWhitespace_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello   ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 先頭側の空白は除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_LeadingWhitespace_PreservesIt()
        {
            // Arrange
            var source = Sequence("   hello");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("   hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 末尾の複数の空白がまとめて除去される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_MultipleTrailingWhitespace_RemovesAll()
        {
            // Arrange
            var source = Sequence("hi \t\r\n  ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 内部の空白は除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_InteriorWhitespace_PreservesIt()
        {
            // Arrange
            var source = Sequence("he llo ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("he llo", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 末尾が空白でない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_NoTrailingWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - すべての文字が空白の場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_AllWhitespace_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(" \t\n\r ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd() - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd() - 末尾の改行コードが除去される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_TrailingNewLine_RemovesIt()
        {
            // Arrange
            var source = Sequence("line\r\n");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("line", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 全角スペース (U+3000) も空白として除去される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_TrailingIdeographicSpace_RemovesIt()
        {
            // Arrange
            var source = Sequence("hi　");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 末尾の制御文字の空白 (タブ・垂直タブ・フォームフィード) が除去される
        /// </summary>
        [Theory]
        [InlineData("hi\t", "hi")]
        [InlineData("hi\v", "hi")]
        [InlineData("hi\f", "hi")]
        [InlineData("hi\v\f", "hi")]
        public void TrimEnd_NoArguments_TrailingControlWhitespace_RemovesIt(string sourceText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 空白と識別できない文字 (U+200B) は除去されない
        /// </summary>
        /// <remarks>
        /// char.IsWhiteSpace が false を返す文字は空白として扱われません。
        /// </remarks>
        [Fact]
        public void TrimEnd_NoArguments_TrailingZeroWidthSpace_PreservesIt()
        {
            // Arrange
            var source = Sequence("hi​");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("hi​", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - BOM (U+FEFF) は空白として扱われない
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_TrailingByteOrderMark_PreservesIt()
        {
            // Arrange
            var source = Sequence("hi﻿");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("hi﻿", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 補助文字の末尾は除去されず残る
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_TrailingSupplementaryCharacter_PreservesIt()
        {
            // Arrange
            var source = Sequence("hi😀");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("hi😀", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - 境界値: 1 文字の空白のみ
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_SingleWhitespace_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(" ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd() - 境界値: 1 文字の空白でない文字
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_SingleNonWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("a");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal("a", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - マルチセグメント: 末尾セグメントの空白が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_MultiSegmentTrailingWhitespace_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hello", "   ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - マルチセグメント: 空白が複数セグメントにまたがっても除去される
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_MultiSegmentWhitespaceSpanningSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("hi", " ", " ", " ");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - マルチセグメント: 末尾セグメントが空白でない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_MultiSegmentNoTrailingWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("hel", "lo");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd() - マルチセグメント: 全セグメントが空白の場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_MultiSegmentAllWhitespace_ReturnsEmpty()
        {
            // Arrange
            var source = MultiSegment("  ", "\t");

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd() - マルチセグメント: 全角スペースがセグメント境界をまたぐ場合
        /// </summary>
        [Fact]
        public void TrimEnd_NoArguments_MultiSegmentIdeographicSpaceSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "　" (E3 80 80) を 2 バイトと 1 バイトに分割する
            var source = SegmentsOf("hi　", 2, 3);

            // Act
            var result = source.TrimEnd();

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, scoped in Utf8StringMemory trimString)

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 末尾の削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_TrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello--");
            var trimString = Memory("--");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_NoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Memory("--");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - ソース全体が削除文字列と一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("hi");
            var trimString = Memory("hi");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 削除文字列が途切れずに並ぶ場合、すべて除去される
        /// </summary>
        /// <remarks>
        /// 先頭から途切れずに一致が連続する場合は、その全体が除去されて空になる。
        /// </remarks>
        [Theory]
        [InlineData("aaa", "a", "")]
        [InlineData("aaaa", "aa", "")]
        [InlineData("abab", "ab", "")]
        [InlineData("----", "--", "")]
        public void TrimEnd_Utf8StringMemory_ContiguousMatches_RemovesAll(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 末尾に削除文字列が重複して並ぶ場合、末尾でなくなるまで繰り返し除去される
        /// </summary>
        /// <remarks>
        /// 削除文字列同士が先頭と末尾で重複していても、末尾から 1 回ずつ除去を繰り返す。
        /// </remarks>
        [Theory]
        [InlineData("aaaaa", "aa", "a")]
        [InlineData("aaa", "aa", "a")]
        [InlineData("ababab", "abab", "ab")]
        [InlineData("aaaaa", "aaa", "aa")]
        [InlineData("ababa", "aba", "ab")]
        public void TrimEnd_Utf8StringMemory_TrailingOverlappingOccurrences_RemovesUntilNoLongerEndsWith(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 末尾が削除文字列で終わらない場合、元の内容が返る
        /// </summary>
        [Theory]
        [InlineData("----hi", "--")]
        [InlineData("abXabX", "ab")]
        [InlineData("ababX", "ab")]
        [InlineData("xaaX", "aa")]
        [InlineData("hello", "--")]
        public void TrimEnd_Utf8StringMemory_SourceDoesNotEndWithTrimString_ReturnsUnchanged(string sourceText, string trimText)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(sourceText, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 最後の一致より前が保持される
        /// </summary>
        [Theory]
        [InlineData("abXab", "ab", "abX")]
        [InlineData("abXabXab", "ab", "abXabX")]
        [InlineData("xaxaa", "aa", "xax")]
        [InlineData("ab--hi--ab", "ab", "ab--hi--")]
        [InlineData("--hi--", "--", "--hi")]
        public void TrimEnd_Utf8StringMemory_PrecedingContent_PreservesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 内部に一致があるだけでは除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_InteriorMatchOnly_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("ababX");
            var trimString = Memory("ab");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("ababX", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 先頭に一致があるだけでは除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_LeadingMatchOnly_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("abhi");
            var trimString = Memory("ab");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("abhi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 空の削除文字列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            var trimString = Memory(string.Empty);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var trimString = Memory("a");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: ソースが削除文字列より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SourceShorterThanTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            var trimString = Memory("hihi");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: 1 バイト同士の一致
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SingleByteMatch_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("a");
            var trimString = Memory("a");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 境界値: 1 バイトで一致しない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SingleByteNoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("b");
            var trimString = Memory("a");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("b", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Theory]
        [InlineData("あい", "い", "あ")]
        [InlineData("ああ", "あ", "")]
        [InlineData("hiあ", "あ", "hi")]
        public void TrimEnd_Utf8StringMemory_MultiByteTrimString_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 補助文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_SupplementaryCharacterTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("hi\U0001F600");
            var trimString = Memory("\U0001F600");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチバイト文字の末尾バイトだけを削除文字列に指定した場合、そのバイトだけが除去される
        /// </summary>
        /// <remarks>
        /// このオーバーロードは削除対象をバイト列として扱うため、文字の一部だけを指定することもできる。
        /// </remarks>
        [Fact]
        public void TrimEnd_Utf8StringMemory_LastByteOfMultiByteCharacter_RemovesThatByte()
        {
            // Arrange
            // "hiあ" は 68 69 E3 81 82
            var source = new Utf8StringSequence(new byte[] { 0x68, 0x69, 0xE3, 0x81, 0x82 });
            var trimString = new Utf8StringMemory(new byte[] { 0x82 });

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(4, result.Length);
            Assert.Equal(new byte[] { 0x68, 0x69, 0xE3, 0x81 }, result.ToArray());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチセグメント: 末尾セグメントの削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "c", "--");
            var trimString = Memory("--");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチセグメント: セグメント境界にまたがる削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_MultiSegmentMatchSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hi-", "-");
            var trimString = Memory("--");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチセグメント: マルチバイト文字が境界をまたぐ削除文字列を除去できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_MultiSegmentMultiByteSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あい" (E3 81 82 E3 81 84) を 4 バイトと 2 バイトに分割する
            var source = SegmentsOf("あい", 4, 2);
            var trimString = Memory("い");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("あ", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチセグメント: 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("ab", "cX");
            var trimString = Memory("ab");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abcX", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 末尾の一致が削除文字列の先頭と重複する場合、繰り返し除去される
        /// </summary>
        /// <remarks>
        /// 除去後に残った末尾が再び削除文字列で終わる場合は、次の一致としてさらに除去される。
        /// </remarks>
        [Theory]
        [InlineData("aabab", "ab", "a")]
        [InlineData("aaab", "aab", "a")]
        [InlineData("abaaba", "aba", "")]
        [InlineData("aaaaaa", "aaa", "")]
        [InlineData("xaxaxa", "xa", "")]
        [InlineData("--ab--ab", "--ab", "")]
        public void TrimEnd_Utf8StringMemory_TrailingMatchOverlapsPrefix_RemovesRepeatedly(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - 一致間に複数のギャップがある場合、末尾の一致だけが除去される
        /// </summary>
        [Theory]
        [InlineData("ababXab", "ab", "ababX")]
        [InlineData("aabXaab", "aab", "aabX")]
        [InlineData("aaaaXaa", "aa", "aaaaX")]
        [InlineData("aXaa", "aa", "aX")]
        [InlineData("xabXab", "ab", "xabX")]
        [InlineData("ababXabXab", "ab", "ababXabX")]
        public void TrimEnd_Utf8StringMemory_MultipleInteriorGaps_RemovesTrailingMatches(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチセグメント: セグメント境界をまたぐ末尾の一致が除去される
        /// </summary>
        [Theory]
        [InlineData("ab", "X", "ab", "ab", "abX")]
        [InlineData("a", "ab", "ab", "ab", "a")]
        [InlineData("aab", "X", "aab", "aab", "aabX")]
        [InlineData("abab", "Xab", "ab", "ab", "ababX")]
        [InlineData("-", "-hi", "--", "--", "--hi")]
        public void TrimEnd_Utf8StringMemory_MultiSegmentMatchesAcrossBoundary_RemovesTrailing(string first, string second, string third, string trimText, string expected)
        {
            // Arrange
            var source = MultiSegment(first, second, third);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMemory) - マルチセグメント: 末尾が削除文字列で終わらなくなるまで繰り返し除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMemory_MultiSegmentTrailingPartialMatch_RemovesRepeatedly()
        {
            // Arrange
            var source = MultiSegment("aa", "aa", "a");
            var trimString = Memory("aa");

            // Act
            var result = source.TrimEnd(in trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("a", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, scoped Utf8StringSpan trimString)

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 末尾の削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_TrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello--");
            var trimString = Span("--");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_NoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Span("--");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - ソース全体が削除文字列と一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("hi");
            var trimString = Span("hi");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 削除文字列が途切れずに並ぶ場合、すべて除去される
        /// </summary>
        [Theory]
        [InlineData("aaa", "a", "")]
        [InlineData("aaaa", "aa", "")]
        [InlineData("abab", "ab", "")]
        public void TrimEnd_Utf8StringSpan_ContiguousMatches_RemovesAll(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 最後の一致より前が保持される
        /// </summary>
        [Theory]
        [InlineData("abXab", "ab", "abX")]
        [InlineData("xaxaa", "aa", "xax")]
        [InlineData("--hi--", "--", "--hi")]
        public void TrimEnd_Utf8StringSpan_PrecedingContent_PreservesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 末尾に削除文字列が重複して並ぶ場合、末尾でなくなるまで繰り返し除去される
        /// </summary>
        /// <remarks>
        /// 削除文字列同士が先頭と末尾で重複していても、末尾から 1 回ずつ除去を繰り返す。
        /// </remarks>
        [Theory]
        [InlineData("aaaaa", "aa", "a")]
        [InlineData("aaa", "aa", "a")]
        [InlineData("ababab", "abab", "ab")]
        public void TrimEnd_Utf8StringSpan_TrailingOverlappingOccurrences_RemovesUntilNoLongerEndsWith(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 末尾が削除文字列で終わらない場合、元の内容が返る
        /// </summary>
        [Theory]
        [InlineData("----hi", "--")]
        [InlineData("abXabX", "ab")]
        [InlineData("ababX", "ab")]
        [InlineData("xaaX", "aa")]
        [InlineData("hello", "--")]
        public void TrimEnd_Utf8StringSpan_SourceDoesNotEndWithTrimString_ReturnsUnchanged(string sourceText, string trimText)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(sourceText, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 内部に一致があるだけでは除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_InteriorMatchOnly_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("abXabY");
            var trimString = Span("ab");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("abXabY", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 空の削除文字列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            var trimString = Span(string.Empty);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var trimString = Span("a");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: ソースが削除文字列より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_SourceShorterThanTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            var trimString = Span("hihi");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 境界値: ソースと削除文字列が同じ長さで一致しない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_EqualLengthNoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            var trimString = Span("ix");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Theory]
        [InlineData("あい", "い", "あ")]
        [InlineData("hiあ", "あ", "hi")]
        [InlineData("hi\U0001F600", "\U0001F600", "hi")]
        public void TrimEnd_Utf8StringSpan_MultiByteTrimString_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 空白の削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_WhitespaceTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("hi  ");
            var trimString = Span(" ");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチセグメント: 末尾セグメントの削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "c", "--");
            var trimString = Span("--");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチセグメント: セグメント境界にまたがる削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_MultiSegmentMatchSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hi-", "-");
            var trimString = Span("--");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチセグメント: 削除文字列が 3 セグメントにまたがる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_MultiSegmentMatchSpanningThreeSegments_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hi", "a", "bc");
            var trimString = Span("abc");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチセグメント: マルチバイト文字が境界をまたぐ削除文字列を除去できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_MultiSegmentMultiByteSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "hiあ" (68 69 E3 81 82) を 3 バイトと 2 バイトに分割する
            var source = SegmentsOf("hiあ", 3, 2);
            var trimString = Span("あ");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチセグメント: 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("ab", "cX");
            var trimString = Span("ab");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abcX", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 末尾の一致が削除文字列の先頭と重複する場合、繰り返し除去される
        /// </summary>
        /// <remarks>
        /// 除去後に残った末尾が再び削除文字列で終わる場合は、次の一致としてさらに除去される。
        /// </remarks>
        [Theory]
        [InlineData("aabab", "ab", "a")]
        [InlineData("aaab", "aab", "a")]
        [InlineData("abaaba", "aba", "")]
        [InlineData("aaaaaa", "aaa", "")]
        [InlineData("xaxaxa", "xa", "")]
        [InlineData("--ab--ab", "--ab", "")]
        public void TrimEnd_Utf8StringSpan_TrailingMatchOverlapsPrefix_RemovesRepeatedly(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - 一致間に複数のギャップがある場合、末尾の一致だけが除去される
        /// </summary>
        [Theory]
        [InlineData("ababXab", "ab", "ababX")]
        [InlineData("aabXaab", "aab", "aabX")]
        [InlineData("aaaaXaa", "aa", "aaaaX")]
        [InlineData("aXaa", "aa", "aX")]
        [InlineData("xabXab", "ab", "xabX")]
        [InlineData("ababXabXab", "ab", "ababXabX")]
        public void TrimEnd_Utf8StringSpan_MultipleInteriorGaps_RemovesTrailingMatches(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチセグメント: セグメント境界をまたぐ末尾の一致が除去される
        /// </summary>
        [Theory]
        [InlineData("ab", "X", "ab", "ab", "abX")]
        [InlineData("a", "ab", "ab", "ab", "a")]
        [InlineData("aab", "X", "aab", "aab", "aabX")]
        [InlineData("abab", "Xab", "ab", "ab", "ababX")]
        [InlineData("-", "-hi", "--", "--", "--hi")]
        public void TrimEnd_Utf8StringSpan_MultiSegmentMatchesAcrossBoundary_RemovesTrailing(string first, string second, string third, string trimText, string expected)
        {
            // Arrange
            var source = MultiSegment(first, second, third);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringSpan) - マルチセグメント: 末尾が削除文字列で終わらなくなるまで繰り返し除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringSpan_MultiSegmentTrailingPartialMatch_RemovesRepeatedly()
        {
            // Arrange
            var source = MultiSegment("aa", "aa", "a");
            var trimString = Span("aa");

            // Act
            var result = source.TrimEnd(trimString);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("a", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, scoped ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 末尾の一致バイトが除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_TrailingMatchByte_RemovesIt()
        {
            // Arrange
            var source = Sequence("helloXX");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 複数のバイト値からなる集合を一度に指定できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultipleByteSet_RemovesAllMatchingEndBytes()
        {
            // Arrange
            var source = Sequence("hi-_.");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'-', (byte)'_', (byte)'.' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 空のバイト集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_EmptyTrimBytes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<byte> trimBytes = ReadOnlySpan<byte>.Empty;

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 内部の一致バイトは除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_InteriorMatchingBytes_PreservesThem()
        {
            // Arrange
            var source = Sequence("XaXbXc");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("XaXbXc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 先頭の一致バイトは除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_LeadingMatchingBytes_PreservesThem()
        {
            // Arrange
            var source = Sequence("XXXabc");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'X' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("XXXabc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: 1 バイトのソースが集合に含まれる場合、空になる
        /// </summary>
        /// <remarks>
        /// ソースの全バイトが削除対象でも例外にはならず、空の Utf8StringSequence が返る。
        /// </remarks>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_SingleByteSourceInSet_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("a");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'a' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: ソースの全バイトが集合に含まれる場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_AllBytesInSet_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("----");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'-' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: 複数のバイト値の集合がソース全体を覆う場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultipleBytesInSetCoverWholeSource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("abab");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'a', (byte)'b' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: 1 バイトのソースが集合に含まれない場合
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_SingleByteSourceNotInSet_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("b");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'a' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("b", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 境界値: 末尾の 1 バイトのみが除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_OnlyLastByteMatches_RemovesOneByte()
        {
            // Arrange
            var source = Sequence("aba");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'a' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 削除は文字単位ではなくバイト単位で行われる
        /// </summary>
        /// <remarks>
        /// このオーバーロードは文字ではなくバイトの集合として扱うため、文字の一部だけを指定するとそのバイトだけを削除する。
        /// 結果として不正な UTF-8 が残る。文字単位で削除する場合は char / Rune / Utf8StringMemory のオーバーロードを使うこと。
        /// </remarks>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultiByteCharacterPartialByte_RemovesThatByte()
        {
            // Arrange
            // "あい" は E3 81 82 E3 81 84。末尾バイト 84 のみを集合に含める。
            var source = Sequence("あい");
            ReadOnlySpan<byte> trimBytes = new byte[] { 0x84 };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(5, result.Length);
            Assert.Equal(new byte[] { 0xE3, 0x81, 0x82, 0xE3, 0x81 }, result.ToArray());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 空白バイトを削除対象にできる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_SpaceBytes_RemovesSpaces()
        {
            // Arrange
            var source = Sequence("hi   ");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)' ' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - NUL バイトを削除対象にできる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_TrailingNullByte_RemovesIt()
        {
            // Arrange
            var source = new Utf8StringSequence(new byte[] { (byte)'h', (byte)'i', 0x00 });
            ReadOnlySpan<byte> trimBytes = new byte[] { 0x00 };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(new byte[] { (byte)'h', (byte)'i' }, result.ToArray());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - 削除バイト集合の境界値: 1 要素から 255 要素まで
        /// </summary>
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(255)]
        public void TrimEnd_ReadOnlySpanOfByte_LargeTrimByteSet_RemovesTrailingBytes(int setLength)
        {
            // Arrange
            // 集合は 0x01 から setLength までのバイト値とする
            var trimBytes = new byte[setLength];
            for (int i = 0; i < setLength; i++)
            {
                trimBytes[i] = (byte)(i + 1);
            }

            // 0x01 は集合に含まれるため除去され、0x00 は集合に含まれないため残る
            var source = new Utf8StringSequence(new byte[] { 0x00, 0x01 });

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.Equal(new byte[] { 0x00 }, result.ToArray());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 末尾セグメントの一致バイトが除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hi", "--");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'-' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 削除がセグメント境界をまたがる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultiSegmentTrimSpanningBoundary_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("hi-", "-", "-");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'-' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 全バイトが集合に含まれる場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultiSegmentAllBytesInSet_ReturnsEmpty()
        {
            // Arrange
            var source = MultiSegment("--", "--");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'-' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 末尾セグメントが一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfByte_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("--", "hi");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'-' };

            // Act
            var result = source.TrimEnd(trimBytes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("--hi", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, params scoped ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 末尾の指定文字が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_TrailingMatchChar_RemovesIt()
        {
            // Arrange
            var source = Sequence("helloXX");
            ReadOnlySpan<char> trimChars = new char[] { 'X' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 末尾に並んだ同じ文字が繰り返し除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_RepeatedTrailingChars_RemovesAll()
        {
            // Arrange
            var source = Sequence("aaa");
            ReadOnlySpan<char> trimChars = new char[] { 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - params の各文字が個別の削除対象として扱われる
        /// </summary>
        /// <remarks>
        /// "ab" は 1 つの削除文字列ではなく 'a' と 'b' の 2 つの削除対象として扱われる。
        /// </remarks>
        [Theory]
        [InlineData("abXab", "ab", "abX")]
        [InlineData("ab--hi--ab", "ab", "ab--hi--")]
        [InlineData("----", "--", "")]
        [InlineData("--hi--", "--", "--hi")]
        public void TrimEnd_ReadOnlySpanOfChar_MultipleCharsAsSeparateValues_RemovesEachChar(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<char> trimChars = trimText.ToCharArray();

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - params 指定のため同じ文字を繰り返しても結果は変わらない
        /// </summary>
        [Theory]
        [InlineData("aaaaa", "aa", "")]
        [InlineData("aaa", "aa", "")]
        [InlineData("hi", "hihi", "")]
        public void TrimEnd_ReadOnlySpanOfChar_DuplicateCharValues_RemovesAll(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<char> trimChars = trimText.ToCharArray();

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Theory]
        [InlineData("hello", "X")]
        [InlineData("----hi", "--")]
        [InlineData("a-_hi", "-")]
        public void TrimEnd_ReadOnlySpanOfChar_NoTrailingMatch_ReturnsUnchanged(string sourceText, string trimText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<char> trimChars = trimText.ToCharArray();

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal(sourceText, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 内部の一致文字は除去されない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_InteriorMatch_PreservesIt()
        {
            // Arrange
            var source = Sequence("Xabc");
            ReadOnlySpan<char> trimChars = new char[] { 'X' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("Xabc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 空の削除文字集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_EmptyTrimChars_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<char> trimChars = Array.Empty<char>();

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<char> trimChars = new char[] { 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - マルチバイト文字の削除ができる
        /// </summary>
        [Theory]
        [InlineData("hi\u3042", "\u3042", "hi")]
        [InlineData("\u3042\u3042", "\u3042", "")]
        [InlineData("\u3042hi", "\u3042", "\u3042hi")]
        public void TrimEnd_ReadOnlySpanOfChar_MultiByteChar_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<char> trimChars = trimText.ToCharArray();

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 空白文字を削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_SpaceChar_RemovesIt()
        {
            // Arrange
            var source = Sequence("hi   ");
            ReadOnlySpan<char> trimChars = new char[] { ' ' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 境界値: 先頭まで削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_AllCharsMatch_RemovesEverything()
        {
            // Arrange
            var source = Sequence("abab");
            ReadOnlySpan<char> trimChars = new char[] { 'a', 'b' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 境界値: 1 文字だけ削除される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_SingleTrailingChar_RemovesOne()
        {
            // Arrange
            var source = Sequence("aba");
            ReadOnlySpan<char> trimChars = new char[] { 'a' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 単独で現れたサロゲートは例外となる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_LoneHighSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = Sequence("hi");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() =>
            {
                ReadOnlySpan<char> trimChars = new char[] { (char)0xD83D };
                return source.TrimEnd(trimChars);
            });
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 単独で現れた低サロゲートは例外となる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_LoneLowSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = Sequence("hi");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() =>
            {
                ReadOnlySpan<char> trimChars = new char[] { (char)0xDE00 };
                return source.TrimEnd(trimChars);
            });
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - 補助文字を char 配列で渡すとサロゲートが分離されるため例外となる
        /// </summary>
        /// <remarks>
        /// このオーバーロードは各 char を個別の削除対象とするため、サロゲートペアは正しく扱えない。
        /// 補助文字を削除する場合は Rune のオーバーロードを使用すること。
        /// </remarks>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_SupplementaryCharacter_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = Sequence("hi");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() =>
            {
                ReadOnlySpan<char> trimChars = "\U0001F600".ToCharArray();
                return source.TrimEnd(trimChars);
            });
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - マルチセグメント: 末尾セグメントの一致文字が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "c", "--");
            ReadOnlySpan<char> trimChars = new char[] { '-' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - マルチセグメント: 削除がセグメント境界をまたがる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_MultiSegmentTrimSpanningBoundary_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("hi-", "-", "-");
            ReadOnlySpan<char> trimChars = new char[] { '-' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - マルチセグメント: マルチバイト文字が境界をまたぐ場合の削除
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_MultiSegmentMultiByteSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "hiあ" (68 69 E3 81 82) を 3 バイトと 2 バイトに分割する
            var source = SegmentsOf("hi\u3042", 3, 2);
            ReadOnlySpan<char> trimChars = new char[] { '\u3042' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;char&gt;) - マルチセグメント: 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfChar_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("--", "hi");
            ReadOnlySpan<char> trimChars = new char[] { '-' };

            // Act
            var result = source.TrimEnd(trimChars);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("--hi", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, params scoped ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 末尾の指定ルーンが除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_TrailingMatchRune_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello--");
            ReadOnlySpan<Rune> trimRunes = Runes("-");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 末尾に並んだ同じルーンが繰り返し除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_RepeatedTrailingRunes_RemovesAll()
        {
            // Arrange
            var source = Sequence("aaa");
            ReadOnlySpan<Rune> trimRunes = Runes("a");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - params の各ルーンが個別の削除対象として扱われる
        /// </summary>
        [Theory]
        [InlineData("abXab", "ab", "abX")]
        [InlineData("--hi--", "--", "--hi")]
        [InlineData("----", "--", "")]
        [InlineData("ab--hi--ab", "ab", "ab--hi--")]
        public void TrimEnd_ReadOnlySpanOfRune_MultipleRunesAsSeparateValues_RemovesEachRune(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Rune> trimRunes = Runes(trimText);

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Theory]
        [InlineData("hello", "X")]
        [InlineData("----hi", "--")]
        public void TrimEnd_ReadOnlySpanOfRune_NoTrailingMatch_ReturnsUnchanged(string sourceText, string trimText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Rune> trimRunes = Runes(trimText);

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(sourceText, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 空の削除ルーン集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_EmptyTrimRunes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<Rune> trimRunes = Array.Empty<Rune>();

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<Rune> trimRunes = Runes("a");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 補助文字のルーンを削除できる
        /// </summary>
        [Theory]
        [InlineData("hi\U0001F600", "\U0001F600", "hi")]
        [InlineData("\U0001F600\U0001F600", "\U0001F600", "")]
        [InlineData("hi\U0001F600X", "\U0001F600", "hi\U0001F600X")]
        public void TrimEnd_ReadOnlySpanOfRune_SupplementaryRune_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Rune> trimRunes = Runes(trimText);

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - マルチバイト文字のルーンを削除できる
        /// </summary>
        [Theory]
        [InlineData("hi\u3042", "\u3042", "hi")]
        [InlineData("\u3042\u3042", "\u3042", "")]
        public void TrimEnd_ReadOnlySpanOfRune_MultiByteRune_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Rune> trimRunes = Runes(trimText);

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 境界値: 最小のコードポイント U+0000 を削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MinimumCodePoint_RemovesIt()
        {
            // Arrange
            var source = new Utf8StringSequence(new byte[] { 0x68, 0x69, 0x00 });
            ReadOnlySpan<Rune> trimRunes = new Rune[] { new Rune(0) };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal(new byte[] { 0x68, 0x69 }, result.ToArray());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 境界値: 最大のコードポイント U+10FFFF を削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MaximumCodePoint_RemovesIt()
        {
            // Arrange
            var source = Sequence("hi\U0010FFFF");
            ReadOnlySpan<Rune> trimRunes = new Rune[] { new Rune(0x10FFFF) };

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - 境界値: 複数のコードポイントを混在した集合から削除できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MixedCodePointWidths_RemovesAll()
        {
            // Arrange
            var source = Sequence("hi\u00E1\u3042\U0001F600");
            ReadOnlySpan<Rune> trimRunes = Runes("a\u00E1\u3042\U0001F600");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - サロゲート領域のコードポイントは Rune を構築できない
        /// </summary>
        [Theory]
        [InlineData(0xD800)]
        [InlineData(0xDFFF)]
        [InlineData(0x110000)]
        public void TrimEnd_ReadOnlySpanOfRune_InvalidCodePoint_ThrowsArgumentOutOfRangeException(int codePoint)
        {
            // Arrange
            var source = Sequence("hi");

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                ReadOnlySpan<Rune> trimRunes = new Rune[] { new Rune(codePoint) };
                return source.TrimEnd(trimRunes);
            });
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: 末尾セグメントの一致ルーンが除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "c", "--");
            ReadOnlySpan<Rune> trimRunes = Runes("-");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: 削除がセグメント境界をまたがる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MultiSegmentTrimSpanningBoundary_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("hi-", "-", "-");
            ReadOnlySpan<Rune> trimRunes = Runes("-");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: 補助文字がセグメント境界をまたぐ場合の削除
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MultiSegmentSupplementarySpanningBoundary_RemovesIt()
        {
            // Arrange
            // "hi\U0001F600" (68 69 F0 9F 98 80) を 3 バイトと 3 バイトに分割する
            var source = SegmentsOf("hi\U0001F600", 3, 3);
            ReadOnlySpan<Rune> trimRunes = Runes("\U0001F600");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfRune_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("--", "hi");
            ReadOnlySpan<Rune> trimRunes = Runes("-");

            // Act
            var result = source.TrimEnd(trimRunes);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("--hi", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, scoped params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 末尾の削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_TrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello--");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 末尾に並んだ削除文字列が繰り返し除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_RepeatedMatches_RemovesAll()
        {
            // Arrange
            var source = Sequence("aaa");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["a"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 複数の削除文字列が順に除去される
        /// </summary>
        [Theory]
        [InlineData("ab--hi--ab", "ab|--", "ab--hi")]
        [InlineData("abab--", "ab|--", "")]
        [InlineData("ab-_hi_-ab", "ab|-|_", "ab-_hi")]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultipleValues_RemovesEach(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(trimText.Split('|'));

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 複数の削除文字列が一致する場合は最長一致が優先される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_LongestMatchWins_RemovesLongest()
        {
            // Arrange
            var source = Sequence("xabab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "abab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 末尾の余りだけが残る場合、そこで停止する
        /// </summary>
        [Theory]
        [InlineData("aaaaa", "aa", "a")]
        [InlineData("aaa", "aa", "a")]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_TrailingRemainder_StopsThere(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([trimText]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Theory]
        [InlineData("hello", "--")]
        [InlineData("abhi", "ab")]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_NoTrailingMatch_ReturnsUnchanged(string sourceText, string trimText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([trimText]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(sourceText, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列配列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStrings_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["a"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列だけを指定した場合、何も消費されず元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_OnlyEmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列が混在しても末尾の一致は 1 回削除される
        /// </summary>
        /// <remarks>
        /// 末尾一致が途切れた地点で空の削除文字列は長さ 0 の一致として返るため、
        /// <c>matchLength &gt; 0</c> のループ条件で停止する。結果は空の削除文字列を指定しない場合と同じであり、
        /// 先頭側の "ab" は残って "abhi" になる。
        /// </remarks>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringMixedWithMatchingTrimString_RemovesTrailingOccurrence()
        {
            // Arrange
            var source = Sequence("abhiab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, "ab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("abhi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列が混在しても最長一致で末尾が削除される
        /// </summary>
        /// <remarks>
        /// 候補は長い順に試されるため末尾の "--" が 1 回で削除され、その地点で空の削除文字列が
        /// 長さ 0 の一致を返してループが停止する。先頭側の "--" は残って "--abhiab" になる。
        /// </remarks>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringMixedWithTrimStrings_LongestMatchStillWins()
        {
            // Arrange
            var source = Sequence("--abhiab--");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, "-", "--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("--abhiab", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列が混在しても末尾の一致を全て消費すると空になる
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimEnd_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringMixedWithTrimString_AllBytesConsumed_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("xxx");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, "x"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(0, result.Length);

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: ソースが削除文字列より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_SourceShorterThanTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["hihi"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 境界値: ソースと削除文字列が完全に一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_SourceEqualsTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["hi"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Theory]
        [InlineData("hi\u3042\u3044", "\u3042\u3044", "hi")]
        [InlineData("hi\U0001F600", "\U0001F600", "hi")]
        [InlineData("\u3042hi", "\u3042", "\u3042hi")]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultiByteTrimString_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([trimText]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: 末尾セグメントの削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "c", "--");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: セグメント境界にまたがる削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultiSegmentMatchSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hi-", "-");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: マルチバイト文字が境界をまたぐ削除文字列を除去できる
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultiSegmentMultiByteSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "hiあ" (68 69 E3 81 82) を 3 バイトと 2 バイトに分割する
            var source = SegmentsOf("hi\u3042", 3, 2);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["\u3042"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: 複数の削除文字列が順に除去される
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultiSegmentMultipleValues_RemovesEach()
        {
            // Arrange
            var source = MultiSegment("ab", "--hi", "--", "ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("ab--hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_ReadOnlySpanOfUtf8StringMemory_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("ab", "cX");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimEnd(trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abcX", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, scoped in Utf8StringMultiSpan trimStrings)

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 単一の削除文字列が末尾から除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_SingleTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello--");
            var trimStrings = new Utf8StringMultiSpan(Span("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 複数の削除文字列が順に除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_TwoTrimStrings_RemovesEach()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            var trimStrings = new Utf8StringMultiSpan(Span("ab"), Span("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("ab--hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 3 つの削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_ThreeTrimStrings_RemovesEach()
        {
            // Arrange
            var source = Sequence("ab-_hi_-ab");
            var trimStrings = new Utf8StringMultiSpan(Span("ab"), Span("-"), Span("_"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("ab-_hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 末尾に並んだ削除文字列が繰り返し除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_RepeatedMatches_RemovesAll()
        {
            // Arrange
            var source = Sequence("abab--");
            var trimStrings = new Utf8StringMultiSpan(Span("ab"), Span("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 複数の削除文字列が一致する場合は最長一致が優先される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_LongestMatchWins_RemovesLongest()
        {
            // Arrange
            var source = Sequence("xabab");
            var trimStrings = new Utf8StringMultiSpan(Span("ab"), Span("abab"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_NoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimStrings = new Utf8StringMultiSpan(Span("--"), Span("ab"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var trimStrings = new Utf8StringMultiSpan(Span("a"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: ソースが削除文字列より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_SourceShorterThanTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            var trimStrings = new Utf8StringMultiSpan(Span("hihi"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: 1 バイトの削除文字列
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MinimumTrimStringLength_RemovesIt()
        {
            // Arrange
            var source = Sequence("hia");
            var trimStrings = new Utf8StringMultiSpan(Span("a"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: 255 バイトの削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MaximumTrimStringLength_RemovesIt()
        {
            // Arrange
            string trimText = new string('x', 255);
            var source = Sequence("hi" + trimText);
            var trimStrings = new Utf8StringMultiSpan(Span(trimText));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: 256 バイトの削除文字列は指定できない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_TrimStringTooLong_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var trimStrings = new Utf8StringMultiSpan(Span(new string('x', 256)));
                return Sequence("hi").TrimEnd(in trimStrings);
            });
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 境界値: 空の削除文字列は指定できない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_EmptyTrimString_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var trimStrings = new Utf8StringMultiSpan(Span(string.Empty));
                return Sequence("hi").TrimEnd(in trimStrings);
            });
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - 空の削除文字列が混在した場合、例外となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_EmptyTrimStringAmongValues_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var trimStrings = new Utf8StringMultiSpan(Span("ab"), Span(string.Empty), Span("--"));
                return Sequence("hi").TrimEnd(in trimStrings);
            });
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Theory]
        [InlineData("hi\u3042\u3044", "\u3042\u3044", "hi")]
        [InlineData("hi\U0001F600", "\U0001F600", "hi")]
        public void TrimEnd_Utf8StringMultiSpan_MultiByteTrimString_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimStrings = new Utf8StringMultiSpan(Span(trimText));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - マルチセグメント: 末尾セグメントの削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "c", "--");
            var trimStrings = new Utf8StringMultiSpan(Span("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - マルチセグメント: セグメント境界にまたがる削除文字列が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MultiSegmentMatchSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hi-", "-");
            var trimStrings = new Utf8StringMultiSpan(Span("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - マルチセグメント: マルチバイト文字が境界をまたぐ削除文字列を除去できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MultiSegmentMultiByteSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "hiあい" (68 69 E3 81 82 E3 81 84) を 4 バイトと 4 バイトに分割する
            var source = SegmentsOf("hi\u3042\u3044", 4, 4);
            var trimStrings = new Utf8StringMultiSpan(Span("\u3042\u3044"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - マルチセグメント: 複数の削除文字列が順に除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MultiSegmentMultipleValues_RemovesEach()
        {
            // Arrange
            var source = MultiSegment("ab", "--hi", "--", "ab");
            var trimStrings = new Utf8StringMultiSpan(Span("ab"), Span("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("ab--hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8StringMultiSpan) - マルチセグメント: 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8StringMultiSpan_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("ab", "cX");
            var trimStrings = new Utf8StringMultiSpan(Span("ab"), Span("--"));

            // Act
            var result = source.TrimEnd(in trimStrings);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abcX", result.ToString());
        }

        #endregion

        #region TrimEnd(this Utf8StringSequence source, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 末尾の検索値が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_TrailingMatch_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello--");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 複数の検索値が順に除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultipleValues_RemovesEach()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("ab--hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 末尾に並んだ検索値が繰り返し除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_RepeatedMatches_RemovesAll()
        {
            // Arrange
            var source = Sequence("abab--");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 複数の検索値が一致する場合は最長一致が優先される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_LongestMatchWins_RemovesLongest()
        {
            // Arrange
            var source = Sequence("xabab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "abab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_NoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["--", "ab"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 検索値が null の場合、例外となる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_NullTrimValues_ThrowsNullReferenceException()
        {
            // Arrange
            var source = Sequence("hi");
            Utf8SearchValues? trimValues = null;

            // Act & Assert
            Assert.Throws<NullReferenceException>(() => source.TrimEnd(trimValues!));
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 検索値が null でも空のソースでは例外とならない
        /// </summary>
        /// <remarks>
        /// ソースが空の場合、検索値を参照する前に戻されるため null でも例外は発生しない。
        /// </remarks>
        [Fact]
        public void TrimEnd_Utf8SearchValues_NullTrimValuesWithEmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            Utf8SearchValues? trimValues = null;

            // Act
            var result = source.TrimEnd(trimValues!);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - char から構築した検索値は文字ごとに除去される
        /// </summary>
        [Theory]
        [InlineData("abXab", "ab", "abX")]
        [InlineData("--hi--", "--", "--hi")]
        [InlineData("----", "--", "")]
        public void TrimEnd_Utf8SearchValues_CharValuesConstruction_RemovesEachChar(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            char[] values = trimText.ToCharArray();
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - Rune から構築した検索値はルーンごとに除去される
        /// </summary>
        [Theory]
        [InlineData("abXab", "ab", "abX")]
        [InlineData("hi\U0001F600", "\U0001F600", "hi")]
        [InlineData("hi\u3042", "\u3042", "hi")]
        public void TrimEnd_Utf8SearchValues_RuneValuesConstruction_RemovesEachRune(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            Rune[] values = Runes(trimText);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - IEnumerable&lt;Utf8StringMemory&gt; から構築した検索値を扱える
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_IEnumerableConstruction_RemovesIt()
        {
            // Arrange
            var source = Sequence("hello--");
            IEnumerable<Utf8StringMemory> values = CreateMemories(["--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - Utf8StringMultiSpan から構築した検索値を扱える
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultiSpanConstruction_RemovesIt()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            var trimValues = new Utf8SearchValues(new Utf8StringMultiSpan(Span("ab"), Span("--")));

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("ab--hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 空の検索値配列では検索値を構築できない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EmptyMemoryValues_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                ReadOnlySpan<Utf8StringMemory> values = Array.Empty<Utf8StringMemory>();
                return Sequence("hi").TrimEnd(new Utf8SearchValues(values));
            });
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 空の char 配列では検索値を構築できない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EmptyCharValues_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                char[] values = Array.Empty<char>();
                return Sequence("hi").TrimEnd(new Utf8SearchValues(values));
            });
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 空の Rune 配列では検索値を構築できない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_EmptyRuneValues_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Rune[] values = Array.Empty<Rune>();
                return Sequence("hi").TrimEnd(new Utf8SearchValues(values));
            });
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 長さが 0 の検索値を含む場合、構築できない
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_ContainsEmptyValue_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", string.Empty]);
                return Sequence("hi").TrimEnd(new Utf8SearchValues(values));
            });
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: ソースが検索値より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_SourceShorterThanTrimValue_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["hihi"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - 境界値: ソースと検索値が完全に一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_SourceEqualsTrimValue_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("hi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["hi"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - マルチバイト文字の検索値を扱える
        /// </summary>
        [Theory]
        [InlineData("hi\u3042\u3044", "\u3042\u3044", "hi")]
        [InlineData("hi\U0001F600", "\U0001F600", "hi")]
        public void TrimEnd_Utf8SearchValues_MultiByteTrimValue_RemovesIt(string sourceText, string trimText, string expected)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories([trimText]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.Equal(expected, result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - マルチセグメント: 末尾セグメントの検索値が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultiSegmentTrailingMatch_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "c", "--");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - マルチセグメント: セグメント境界にまたがる検索値が除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultiSegmentMatchSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("hi-", "-");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - マルチセグメント: マルチバイト文字が境界をまたぐ検索値を除去できる
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultiSegmentMultiByteSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "hiあ" (68 69 E3 81 82) を 3 バイトと 2 バイトに分割する
            var source = SegmentsOf("hi\u3042", 3, 2);
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["\u3042"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - マルチセグメント: 複数の検索値が順に除去される
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultiSegmentMultipleValues_RemovesEach()
        {
            // Arrange
            var source = MultiSegment("ab", "--hi", "--", "ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("ab--hi", result.ToString());
        }

        /// <summary>
        /// TrimEnd(Utf8SearchValues) - マルチセグメント: 末尾が一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimEnd_Utf8SearchValues_MultiSegmentNoTrailingMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("ab", "cX");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimEnd(trimValues);

            // Assert
            Assert.False(source.IsSingleSegment);
            Assert.Equal("abcX", result.ToString());
        }

        #endregion
    }
}
