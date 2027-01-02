// Copyright (c) 2027 Copilot (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequence の TrimStart 拡張メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_TrimStartTests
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

        #region TrimStart(this Utf8StringSequence source)

        /// <summary>
        /// TrimStart() - 先頭の空白のみが削除される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_LeadingWhitespaceOnly_RemovesLeadingWhitespace()
        {
            // Arrange
            var source = Sequence("   hello");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetByteCount("hello"), result.Length);
        }

        /// <summary>
        /// TrimStart() - 末尾の空白は削除されず先頭のみが削除される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_LeadingAndTrailingWhitespace_RemovesOnlyLeading()
        {
            // Arrange
            var source = Sequence("  hello  ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 空白を含まない文字列はそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_NoWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimStart() - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.True(result.IsEmpty);
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart() - バイト配列が null のソースは空として扱われる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_NullByteArraySource_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSequence((byte[])null!);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart() - すべて空白のソースは空になる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_WhitespaceOnlySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(" \t\r\n ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart() - 境界値: 空白 1 文字のソースは空になる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_SingleWhitespaceCharacter_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(" ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimStart() - 境界値: 空白でない 1 文字のソースはそのまま返る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_SingleNonWhitespaceCharacter_ReturnsSameCharacter()
        {
            // Arrange
            var source = Sequence("a");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("a", result.ToString());
            Assert.Equal(1, result.Length);
        }

        /// <summary>
        /// TrimStart() - ASCII の制御空白文字はすべて削除される
        /// </summary>
        [Theory]
        [InlineData("\t")]
        [InlineData("\n")]
        [InlineData("\r")]
        [InlineData("\f")]
        [InlineData("\v")]
        [InlineData(" ")]
        public void TrimStart_NoArguments_AsciiControlWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Sequence(whitespace + whitespace + "hello");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart() - Unicode の空白文字も削除される
        /// </summary>
        [Theory]
        [InlineData("\u00A0")] // NO-BREAK SPACE (2 バイト)
        [InlineData("\u1680")] // OGHAM SPACE MARK
        [InlineData("\u2000")] // EN QUAD
        [InlineData("\u2028")] // LINE SEPARATOR
        [InlineData("\u3000")] // IDEOGRAPHIC SPACE (3 バイト)
        public void TrimStart_NoArguments_UnicodeWhitespace_RemovesIt(string whitespace)
        {
            // Arrange
            var source = Sequence(whitespace + "hello");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetByteCount("hello"), result.Length);
        }

        /// <summary>
        /// TrimStart() - char.IsWhiteSpace が false の Unicode 文字は削除されない
        /// </summary>
        [Theory]
        [InlineData("\u200B")] // ZERO WIDTH SPACE
        [InlineData("\uFEFF")] // ZERO WIDTH NO-BREAK SPACE / BOM
        public void TrimStart_NoArguments_NonWhitespaceUnicodeCharacter_PreservesIt(string character)
        {
            // Arrange
            var source = Sequence(" " + character + " ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal(character + " ", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 内部の空白は除去されない
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_InteriorWhitespace_PreservesIt()
        {
            // Arrange
            var source = Sequence("  a b  c  ");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("a b  c  ", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 異種混合の先頭空白がまとめて削除される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MixedLeadingWhitespaceKinds_RemovesAll()
        {
            // Arrange
            var source = Sequence("\t\r\n \u3000hello");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart() - 空白の後ろにあるマルチバイト文字の内容は保持される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiByteCharactersAfterWhitespace_PreservesThem()
        {
            // Arrange
            var source = Sequence("  あいう");

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("あいう", result.ToString());
            Assert.Equal(Encoding.UTF8.GetByteCount("あいう"), result.Length);
        }

        /// <summary>
        /// TrimStart() - 削除結果は元のデータ上のスライスになる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_LeadingWhitespaceRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes(" \t hi");
            var source = new Utf8StringSequence(bytes);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hi", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hi"), result.ToArray());
        }

        /// <summary>
        /// TrimStart() - マルチセグメント: 空白セグメントが連続しても全て削除される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiSegmentConsecutiveWhitespaceSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("  ", " ", "\t", "hello");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimStart() - マルチセグメント: 先頭セグメントが空白のみの場合、次のセグメントの内容が残る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiSegmentFirstSegmentAllWhitespace_RemovesFirstSegment()
        {
            // Arrange
            var source = MultiSegment("   ", "hello world");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello world", result.ToString());
        }

        /// <summary>
        /// TrimStart() - マルチセグメント: 空白の直後がセグメント境界でも内容が正しく残る (境界値)
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiSegmentBoundaryAfterWhitespace_KeepsRemainingBytes()
        {
            // Arrange
            // "  hello" を空白 2 バイト / "he" / "llo" の 3 セグメントに分割する
            var source = SegmentsOf("  hello", 2, 2, 3);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
        }

        /// <summary>
        /// TrimStart() - マルチセグメント: マルチバイトの空白文字がセグメント境界にまたがっても削除される
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiSegmentMultiByteWhitespaceSpanningBoundary_RemovesIt()
        {
            // Arrange
            // U+3000 (E3 80 80) を 1 バイト + 2 バイトに分割してセグメント境界にまたがらせる
            var source = SegmentsOf("\u3000hello", 1, 2, 5);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart() - マルチセグメント: 全セグメントが空白の場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiSegmentAllSegmentsWhitespace_ReturnsEmpty()
        {
            // Arrange
            var source = MultiSegment(" ", "\t", "\u3000");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart() - マルチセグメント: 先頭に空白が無い場合は内容がそのまま残る
        /// </summary>
        [Fact]
        public void TrimStart_NoArguments_MultiSegmentNoLeadingWhitespace_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("hello", " ", "world");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart();

            // Assert
            Assert.Equal("hello world", result.ToString());
            Assert.Equal(Encoding.UTF8.GetByteCount("hello world"), result.Length);
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, scoped in Utf8StringMemory trimString)

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 先頭の一致文字列が削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingMatch_RemovesIt()
        {
            // Arrange
            var source = Sequence("XXhello");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 先頭に繰り返し出現しても全て削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_RepeatedLeadingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("XXXXXXhello");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 末尾の一致文字列は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("helloXX");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("helloXX", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 内部の一致文字列は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_InteriorOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("XXaXXbXX");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("aXXbXX", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 空の削除文字列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Memory(string.Empty);

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: 削除文字列がソースより長い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("ab");
            var trimString = Memory("abcd");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: ソース全体が削除文字列と一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_TrimStringEqualsSource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("XX");
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: 同長さだが内容が異なる場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_EqualLengthButDifferentContent_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("abc");
            var trimString = Memory("abd");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 境界値: 削除文字列の長さで割り切れない端数は保持される
        /// </summary>
        [Theory]
        [InlineData("aaaaa", "aa", "a")]
        [InlineData("aaa", "aa", "a")]
        [InlineData("aaaa", "aa", "")]
        public void TrimStart_Utf8StringMemory_OddRemainderAtStart_KeepsRemainder(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Memory(trimText);

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 部分バイトだけ一致する場合は文字列として一致しないため削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_PartialByteMatchOfTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("aXb");
            var trimString = Memory("ab");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("aXb", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_MultiByteTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("ああhello");
            var trimString = Memory("あ");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - サロゲートペアの削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_SupplementaryTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("😀😀hi");
            var trimString = Memory("😀");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 空白文字を削除文字列として指定できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_SpaceTrimString_RemovesSpaces()
        {
            // Arrange
            var source = Sequence("   hi");
            var trimString = Memory(" ");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - 削除結果は元のデータ上のスライスになる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_LeadingMatchRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("XXhello");
            var source = new Utf8StringSequence(bytes);
            var trimString = Memory("XX");

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - マルチセグメント: 削除文字列がセグメント境界にまたがっても削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_MultiSegmentTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("a", "bc", "def");
            var trimString = Memory("abc");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("def", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - マルチセグメント: セグメントをまたいで繰り返し出現しても全て削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_MultiSegmentRepeatedOccurrencesAcrossSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("ab", "abab", "hi");
            var trimString = Memory("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - マルチセグメント: 境界値として未読長が削除文字列より短くなった時点で停止する
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_MultiSegmentUnreadShorterThanTrimString_StopsThere()
        {
            // Arrange
            // "ab" + "a" から "ab" を削除すると、未読は 1 バイトとなり削除文字列 (2 バイト) より短くなる
            var source = MultiSegment("ab", "a");
            var trimString = Memory("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("a", result.ToString());
            Assert.Equal(1, result.Length);
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - マルチセグメント: 全セグメントが削除文字列で構成される場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_MultiSegmentAllSegmentsMatchTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = MultiSegment("ab", "ab", "ab");
            var trimString = Memory("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMemory) - マルチセグメント: マルチバイト文字がセグメント境界にまたがる削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMemory_MultiSegmentMultiByteTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あa" (E3 82 82 61) を 2 / 1 / 1 バイトに分割し、先頭の 'あ' をセグメント境界にまたがらせる
            var source = SegmentsOf("あa", 2, 1, 1);
            var trimString = Memory("あ");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimString);

            // Assert
            Assert.Equal("a", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("a"), result.ToArray());
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, scoped Utf8StringSpan trimString)

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 先頭の一致文字列が削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingMatch_RemovesIt()
        {
            // Arrange
            var source = Sequence("XXhello");
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 先頭に繰り返し出現しても全て削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_RepeatedLeadingOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("XXXXhello");
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 末尾と内部の一致文字列は削除されない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_TrailingAndInteriorOccurrence_PreservesThem()
        {
            // Arrange
            var source = Sequence("XXaXXbXX");
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("aXXbXX", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 一致しない場合は元の文字列が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 空の削除文字列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_EmptyTrimString_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("  hello  ");
            var trimString = Span(string.Empty);

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 空のソースには何も起こらない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: 削除文字列がソースより長い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("abc");
            var trimString = Span("abcde");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("abc", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: ソース全体が削除文字列と一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_TrimStringEqualsSource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("abc");
            var trimString = Span("abc");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 境界値: 削除文字列の長さで割り切れない端数は保持される
        /// </summary>
        [Theory]
        [InlineData("aaaaa", "aa", "a")]
        [InlineData("aaaa", "aa", "")]
        [InlineData("abababX", "ab", "X")]
        public void TrimStart_Utf8StringSpan_OddRemainderAtStart_KeepsRemainder(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimString = Span(trimText);

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_MultiByteTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("あいあいhi");
            var trimString = Span("あい");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hi"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - サロゲートペアの削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_SupplementaryTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("😀hi");
            var trimString = Span("😀");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - 削除結果は元のデータ上のスライスになる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_LeadingMatchRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("XXhello");
            var source = new Utf8StringSequence(bytes);
            var trimString = Span("XX");

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - マルチセグメント: 削除文字列がセグメント境界にまたがっても削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_MultiSegmentTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = MultiSegment("ab", "cd", "efgh");
            var trimString = Span("abcd");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("efgh", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - マルチセグメント: セグメントをまたいで繰り返し出現しても全て削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_MultiSegmentRepeatedOccurrencesAcrossSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("ab", "ab", "ab", "hi");
            var trimString = Span("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - マルチセグメント: 境界値として未読長が削除文字列より短くなった時点で停止する
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_MultiSegmentUnreadShorterThanTrimString_StopsThere()
        {
            // Arrange
            var source = MultiSegment("ab", "ab", "b");
            var trimString = Span("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("b", result.ToString());
            Assert.Equal(1, result.Length);
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - マルチセグメント: 全セグメントが削除文字列で構成される場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_MultiSegmentAllSegmentsMatchTrimString_ReturnsEmpty()
        {
            // Arrange
            var source = MultiSegment("ab", "a", "b");
            var trimString = Span("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringSpan) - マルチセグメント: マルチバイト文字がセグメント境界にまたがる削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringSpan_MultiSegmentMultiByteTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あいhi" (E3 81 82 E3 82 84 68 69) を 2 / 1 / 5 バイトに分割し、削除文字列をセグメント境界にまたがらせる
            var source = SegmentsOf("あいhi", 2, 1, 5);
            var trimString = Span("あい");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimString);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, scoped ReadOnlySpan<byte> trimBytes)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 先頭にある一致バイトが全て削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_LeadingMatchingBytes_RemovesThem()
        {
            // Arrange
            var source = Sequence("###hi");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 複数のバイト値のいずれかに一致する先頭バイトが削除される
        /// </summary>
        [Theory]
        [InlineData(" \t\nhi", " \t\n", "hi")]
        [InlineData("-_*hi", "-*", "_*hi")]
        [InlineData("abcXcba", "abc", "Xcba")]
        [InlineData("hello", "#", "hello")]
        [InlineData("a#b", "#", "a#b")]
        public void TrimStart_ReadOnlySpanOfByte_MultipleByteValues_RemovesAnyLeadingMatches(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<byte> trimBytes = Encoding.UTF8.GetBytes(trimText);

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 一致するバイトが無い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_NoMatchingBytes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 空の削除バイト集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_EmptyTrimBytes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("  hello  ");
            ReadOnlySpan<byte> trimBytes = ReadOnlySpan<byte>.Empty;

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - null から作った空スパンを指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_NullTrimBytes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("  hello  ");
            ReadOnlySpan<byte> trimBytes = null!;

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - ソース全体が一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_SourceComposedOnlyOfTrimBytes_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("#####");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 末尾にある一致バイトは保持される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_TrailingMatchingBytes_PreservesThem()
        {
            // Arrange
            var source = Sequence("##hi##");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hi##", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 境界値: 1 バイトのソースが一致する場合空になり、一致しない場合はそのまま返る
        /// </summary>
        [Theory]
        [InlineData("#", "#", "")]
        [InlineData("a", "#", "a")]
        public void TrimStart_ReadOnlySpanOfByte_SingleByteSource_ReturnsExpected(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<byte> trimBytes = Encoding.UTF8.GetBytes(trimText);

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 重複を含む削除バイト集合でも一致バイトが削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_DuplicateTrimBytes_RemovesMatchingBytes()
        {
            // Arrange
            var source = Sequence("aabXaa");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'a', (byte)'a', (byte)'b' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("Xaa", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - マルチバイト文字を構成するバイトが全て含まれる場合、文字単位で削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_AllBytesOfMultiByteCharacter_RemovesWholeCharacter()
        {
            // Arrange
            var source = Sequence("ああa");
            ReadOnlySpan<byte> trimBytes = new byte[] { 0xE3, 0x81, 0x82 };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("a", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("a"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 境界値: マルチバイト文字の先頭バイトのみ一致する場合、バイト単位で削除され UTF-8 の境界が壊れる
        /// </summary>
        /// <remarks>
        /// このオーバーロードは文字ではなくバイトの集合として扱うため、文字の一部だけを指定するとそのバイトだけを削除する。
        /// 結果として不正な UTF-8 が残る。文字単位で削除する場合は char / Rune / Utf8StringMemory のオーバーロードを使うこと。
        /// </remarks>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_PartialBytesOfMultiByteCharacter_RemovesOnlyThoseBytes()
        {
            // Arrange
            // "あa" = E3 81 82 61 から E3 のみを削除する
            var source = Sequence("あa");
            ReadOnlySpan<byte> trimBytes = new byte[] { 0xE3 };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal(new byte[] { 0x81, 0x82, 0x61 }, result.ToArray());
            Assert.Equal(3, result.Length);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - 削除結果は元のデータ上のスライスになる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_LeadingBytesRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("##hello");
            var source = new Utf8StringSequence(bytes);
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 先頭セグメントが全て一致する場合、次のセグメントへ進む
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_MultiSegmentFirstSegmentFullyMatched_ContinuesToNextSegment()
        {
            // Arrange
            var source = MultiSegment("  ", "  hi");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)' ' };
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 境界値として削除域がセグメント境界で終わる場合、以降がそのまま残る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_MultiSegmentTrimRegionEndsExactlyAtSegmentBoundary_KeepsRest()
        {
            // Arrange
            var source = MultiSegment("  ", "hi  ");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)' ' };
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hi  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 全セグメントが一致バイトのみで構成される場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_MultiSegmentAllSegmentsFullyMatched_ReturnsEmpty()
        {
            // Arrange
            var source = MultiSegment(" ", "##", " #");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)' ', (byte)'#' };
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 削除域が 3 つのセグメントにまたがっても全て削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_MultiSegmentTrimRegionSpansThreeSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("#", "#", "#", "hi", "#");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hi#", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;byte&gt;) - マルチセグメント: 先頭バイトが一致しない場合、全セグメントが残る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfByte_MultiSegmentFirstByteNotMatched_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("h", "i", " ");
            ReadOnlySpan<byte> trimBytes = new byte[] { (byte)'#' };
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimBytes);

            // Assert
            Assert.Equal("hi ", result.ToString());
            Assert.Equal(3, result.Length);
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, params scoped ReadOnlySpan<char> trimChars)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 先頭にある一致する文字がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_SingleTrimChar_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Sequence("aaahi");
            ReadOnlySpan<char> trimChars = ['a'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 複数の削除文字のうち先頭から一致するものがすべて削除される
        /// </summary>
        [Theory]
        [InlineData("aabbhi", "ab", "hi")]
        [InlineData("-_*hi", "-*", "_*hi")]
        [InlineData(" \t\nhi", " \t\n", "hi")]
        [InlineData("hello", "#", "hello")]
        [InlineData("a#b", "#", "a#b")]
        public void TrimStart_ReadOnlySpanOfChar_MultipleTrimChars_RemovesAnyLeadingMatches(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<char> trimChars = trimText.ToCharArray();

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 一致する削除文字が無い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_NoMatchingTrimChars_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<char> trimChars = ['#', '%'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 空の削除文字集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_EmptyTrimChars_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("  hello  ");
            ReadOnlySpan<char> trimChars = [];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            ReadOnlySpan<char> trimChars = ['a'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - ソース全体が削除文字で構成される場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_SourceComposedOnlyOfTrimChars_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("ababab");
            ReadOnlySpan<char> trimChars = ['a', 'b'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 先頭より後にある一致文字は保持される
        /// </summary>
        [Theory]
        [InlineData("##hi##", "#", "hi##")]
        [InlineData("aXa", "a", "Xa")]
        [InlineData("Xab", "ab", "Xab")]
        public void TrimStart_ReadOnlySpanOfChar_TrailingMatchingChars_PreservesThem(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            ReadOnlySpan<char> trimChars = trimText.ToCharArray();

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 空白文字を削除文字として指定できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_WhitespaceTrimChars_RemovesThem()
        {
            // Arrange
            var source = Sequence(" \r\n\t hi");
            ReadOnlySpan<char> trimChars = [' ', '\r', '\n', '\t'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - マルチバイト文字を削除文字として指定できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MultiByteTrimChar_RemovesIt()
        {
            // Arrange
            var source = Sequence("あああx");
            ReadOnlySpan<char> trimChars = ['あ'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 削除文字が混在する順序でも先頭から順に削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_InterleavedTrimChars_RemovesLeadingRun()
        {
            // Arrange
            var source = Sequence("-=-=hi");
            ReadOnlySpan<char> trimChars = ['=', '-'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 重複を含む削除文字集合でも一致文字が削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_DuplicateTrimChars_RemovesMatchingChars()
        {
            // Arrange
            var source = Sequence("aabXaa");
            ReadOnlySpan<char> trimChars = ['a', 'a', 'b'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("Xaa", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 削除後に先頭のスライスが返される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_LeadingCharsRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            var source = Sequence("aaahi");
            ReadOnlySpan<char> trimChars = ['a'];

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal(2, result.Length);
            Assert.Equal(Encoding.UTF8.GetBytes("hi"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 単独サロゲート (高) を指定した場合 EncoderFallbackException がスローされる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_LoneHighSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = Sequence("hello");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => source.TrimStart("\uD83D".AsSpan()));
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - 単独サロゲート (低) を指定した場合 EncoderFallbackException がスローされる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_LoneLowSurrogate_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = Sequence("hello");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => source.TrimStart("\uDE00".AsSpan()));
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - サロゲートペアを char 配列に分解して指定した場合 EncoderFallbackException がスローされる
        /// </summary>
        /// <remarks>
        /// 補助文字を削除文字に指定する場合は、char ではなく Rune を使用する必要があります。
        /// </remarks>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_SupplementaryCharArray_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = Sequence("😀hello");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => source.TrimStart("😀".ToCharArray().AsSpan()));
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - マルチセグメント: セグメント境界にまたがる削除文字を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MultiSegmentTrimCharSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あa" (E3 82 82 61) を 2 / 1 / 1 バイトに分割し、削除文字をセグメント境界にまたがらせる
            var source = SegmentsOf("あa", 2, 1, 1);
            ReadOnlySpan<char> trimChars = ['あ'];
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("a", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - マルチセグメント: 各セグメントにまたがる削除文字をすべて削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MultiSegmentTrimCharsAcrossSegments_RemovesAll()
        {
            // Arrange
            var source = SegmentsOf("ab", 1, 1);
            ReadOnlySpan<char> trimChars = ['a', 'b'];
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - マルチセグメント: 複数のマルチバイト文字が境界にまたがる場合も削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MultiSegmentMultiByteTrimCharsSpanningBoundary_RemovesAll()
        {
            // Arrange
            // "あいx" (E3 81 82 E3 82 84 78) を 1 / 2 / 3 / 1 バイトに分割する
            var source = SegmentsOf("あいx", 1, 2, 3, 1);
            ReadOnlySpan<char> trimChars = ['あ', 'い'];
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;char&gt;) - マルチセグメント: 先頭のバイトが一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfChar_MultiSegmentFirstCharNotMatched_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("x", "a", "b");
            ReadOnlySpan<char> trimChars = ['a', 'b'];
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimChars);

            // Assert
            Assert.Equal("xab", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, params scoped ReadOnlySpan<Rune> trimRunes)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 先頭にある一致する文字がすべて削除される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_SingleTrimRune_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Sequence("aaahi");
            Rune[] trimRunes = [new Rune('a')];

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 複数の削除文字のうち先頭から一致するものがすべて削除される
        /// </summary>
        [Theory]
        [InlineData("aabbhi", "ab", "hi")]
        [InlineData("-_*hi", "-*", "_*hi")]
        [InlineData(" \t\nhi", " \t\n", "hi")]
        [InlineData("hello", "#", "hello")]
        [InlineData("a#b", "#", "a#b")]
        public void TrimStart_ReadOnlySpanOfRune_MultipleTrimRunes_RemovesAnyLeadingMatches(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            Rune[] trimRunes = Runes(trimText);

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 一致する削除文字が無い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_NoMatchingTrimRunes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            Rune[] trimRunes = Runes("#%");

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 空の削除文字集合を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_EmptyTrimRunes_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("  hello  ");
            Rune[] trimRunes = [];

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("  hello  ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            Rune[] trimRunes = [new Rune('a')];

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - ソース全体が削除文字で構成される場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_SourceComposedOnlyOfTrimRunes_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("ababab");
            Rune[] trimRunes = Runes("ab");

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 先頭より後にある一致文字は保持される
        /// </summary>
        [Theory]
        [InlineData("##hi##", "#", "hi##")]
        [InlineData("aXa", "a", "Xa")]
        [InlineData("Xab", "ab", "Xab")]
        public void TrimStart_ReadOnlySpanOfRune_TrailingMatchingRunes_PreservesThem(string sourceText, string trimText, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            Rune[] trimRunes = Runes(trimText);

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - マルチバイト文字を削除文字として指定できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_MultiByteTrimRune_RemovesIt()
        {
            // Arrange
            var source = Sequence("あああx");
            Rune[] trimRunes = Runes("あ");

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 補助平面の文字を削除文字として指定できる
        /// </summary>
        /// <remarks>
        /// char のオーバーロードと異なり、Rune はサロゲートペアを 1 文字として扱えるため補助文字を削除できます。
        /// </remarks>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_SupplementaryTrimRune_RemovesIt()
        {
            // Arrange
            var source = Sequence("😀😀x");
            Rune[] trimRunes = [new Rune(0x1F600)];

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 空白文字を削除文字として指定できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_WhitespaceTrimRune_RemovesIt()
        {
            // Arrange
            var source = Sequence("\u3000\u00A0hi");
            Rune[] trimRunes = [new Rune('\u3000'), new Rune('\u00A0')];

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 削除後に先頭のスライスが返される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_LeadingRunesRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            var source = Sequence("aaahi");
            Rune[] trimRunes = [new Rune('a')];

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal(2, result.Length);
            Assert.Equal(Encoding.UTF8.GetBytes("hi"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - 境界値として Unicode の最小 (U+0000) と最大 (U+10FFFF) の符号点を削除できる
        /// </summary>
        [Theory]
        [InlineData("\0")]
        [InlineData("\U0010FFFF")]
        public void TrimStart_ReadOnlySpanOfRune_MinimumAndMaximumCodePoint_RemovesIt(string trimText)
        {
            // Arrange
            var source = Sequence(trimText + "hi");
            Rune[] trimRunes = Runes(trimText);

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: セグメント境界にまたがる削除文字を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_MultiSegmentTrimRuneSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あa" (E3 82 82 61) を 2 / 1 / 1 バイトに分割し、削除文字をセグメント境界にまたがらせる
            var source = SegmentsOf("あa", 2, 1, 1);
            Rune[] trimRunes = Runes("あ");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("a", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: 補助文字がセグメント境界にまたがる場合も削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_MultiSegmentSupplementaryTrimRuneSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "😀x" (F0 9F 98 80 78) を 2 / 1 / 2 バイトに分割する
            var source = SegmentsOf("😀x", 2, 1, 2);
            Rune[] trimRunes = [new Rune(0x1F600)];
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: 各セグメントにまたがる削除文字をすべて削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_MultiSegmentTrimRunesAcrossSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("ab", "a", "b");
            Rune[] trimRunes = Runes("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Rune&gt;) - マルチセグメント: 先頭のバイトが一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfRune_MultiSegmentFirstByteNotMatched_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("x", "a", "b");
            Rune[] trimRunes = Runes("ab");
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimRunes);

            // Assert
            Assert.Equal("xab", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, scoped params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 複数の削除文字列のいずれかが先頭から全て除去される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_TwoTrimStrings_RemovesAllMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            // 先頭から一致した分だけ除去されるため、末尾側の "--ab" は残る
            Assert.Equal("hi--ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 3 個の削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_ThreeTrimStrings_RemovesAllMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("ab-_hi_-ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "-", "_"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi_-ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 部分関係にある削除文字列が複数ある場合、最も長いものが優先して除去される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_OverlappingTrimStrings_PrefersLongestMatch()
        {
            // Arrange
            var source = Sequence("abcXabc");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "abc"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("Xabc", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 削除文字列が繰り返し出現しても先頭分から全て除去される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_RepeatedOccurrences_RemovesAll()
        {
            // Arrange
            var source = Sequence("ababXabab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("Xabab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 一致する削除文字列が無い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab", "--"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列配列を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStrings_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = [];

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 削除文字列がソースより長い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_TrimStringLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["abcd"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 末尾にある一致は保持される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("hiab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hiab", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_MultiByteTrimStrings_RemovesThem()
        {
            // Arrange
            var source = Sequence("あいhiいいあ");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["あ", "い"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hiいいあ", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - サロゲートペアの削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_SupplementaryTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("😀😀hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["😀"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 削除後に先頭のスライスが返される
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_LeadingMatchesRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("ababhi");
            var source = new Utf8StringSequence(bytes);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal(2, result.Length);
            Assert.Equal(Encoding.UTF8.GetBytes("hi"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列だけを指定した場合、何も消費されず元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_OnlyEmptyTrimString_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列を複数指定した場合も元の内容が返る
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_MultipleEmptyTrimStrings_ReturnsSourceUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, string.Empty, string.Empty]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列が混在しても有効な削除文字列は通常どおり削除される
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringWithMatchingTrimString_RemovesMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("abhiab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, "ab"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hiab", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の削除文字列が混在しても最長一致の優先順位は変わらない
        /// </summary>
        [Fact(Timeout = 5000)]
        public async Task TrimStart_ReadOnlySpanOfUtf8StringMemory_EmptyTrimStringDoesNotAffectLongestMatch_RemovesLongestFirst()
        {
            // Arrange
            var source = Sequence("--hi");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([string.Empty, "-", "--"]);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());

            await Task.Delay(0, TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: セグメント境界にまたがる削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_MultiSegmentTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = SegmentsOf("  x", 1, 1, 1);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories([" "]);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: 各セグメントにまたがる繰り返し出現を全て削除できる
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_MultiSegmentRepeatedOccurrencesAcrossSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("--", "-", "-x");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["-", "--"]);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: マルチバイト文字がセグメント境界にまたがる削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_MultiSegmentMultiByteTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あいhi" (E3 81 82 E3 82 84 68 69) を 2 / 1 / 5 バイトに分割し、削除文字列をセグメント境界にまたがらせる
            var source = SegmentsOf("あいhi", 2, 1, 5);
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["あい"]);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(ReadOnlySpan&lt;Utf8StringMemory&gt;) - マルチセグメント: 先頭がどの削除文字列にも一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_ReadOnlySpanOfUtf8StringMemory_MultiSegmentFirstByteNotMatched_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("x", "ab", "ab");
            ReadOnlySpan<Utf8StringMemory> trimStrings = CreateMemories(["ab"]);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimStrings);

            // Assert
            Assert.Equal("xabab", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, scoped in Utf8StringMultiSpan trimStrings)

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 複数の削除文字列のいずれかが先頭から全て除去される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_TwoTrimStrings_RemovesAllMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi--ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 3 個の削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_ThreeTrimStrings_RemovesAllMatchingOccurrences()
        {
            // Arrange
            var source = Sequence("ab-_hi");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("-"), Memory("_"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 1 個の削除文字列を指定できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_SingleTrimString_RemovesLeadingOccurrences()
        {
            // Arrange
            var source = Sequence("ababhi");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 部分関係にある削除文字列が複数ある場合、最も長いものが優先して除去される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_OverlappingTrimStrings_PrefersLongestMatch()
        {
            // Arrange
            var source = Sequence("abcXabc");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("abc"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("Xabc", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 一致する削除文字列が無い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_NoMatch_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 空のソースは空のまま返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_EmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 削除文字列を持たない既定値を指定した場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_DefaultMultiSpan_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("hello");
            Utf8StringMultiSpan trimStrings = default;

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal(0, trimStrings.Count);
            Assert.Equal("hello", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 末尾にある一致は保持される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("hiab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hiab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - ソース全体が削除文字列で構成される場合、空になる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_SourceComposedOnlyOfTrimStrings_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence("ab-ab-ab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("-"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - マルチバイト文字の削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_MultiByteTrimStrings_RemovesThem()
        {
            // Arrange
            var source = Sequence("あいhiいいあ");
            var trimStrings = new Utf8StringMultiSpan(Memory("あ"), Memory("い"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hiいいあ", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - サロゲートペアの削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_SupplementaryTrimString_RemovesIt()
        {
            // Arrange
            var source = Sequence("😀😀hi");
            var trimStrings = new Utf8StringMultiSpan(Memory("😀"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 削除後に先頭のスライスが返される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_LeadingMatchesRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("ababhi");
            var source = new Utf8StringSequence(bytes);
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal(2, result.Length);
            Assert.Equal(Encoding.UTF8.GetBytes("hi"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 境界値: 255 バイトの削除文字列は指定できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_TrimStringOfExactly255Bytes_RemovesIt()
        {
            // Arrange
            string trimText = new string('a', 255);
            var source = Sequence(trimText + "hi");
            var trimStrings = new Utf8StringMultiSpan(Memory(trimText));

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 異常系: 空の削除文字列は Utf8StringMultiSpan を構築できない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_EmptyTrimString_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(Memory(string.Empty), Memory("ab")));
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - 異常系: 256 バイトの削除文字列は Utf8StringMultiSpan を構築できない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_TrimStringOf256Bytes_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var trimString = Memory(new string('a', 256));

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringMultiSpan(trimString));
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - マルチセグメント: セグメント境界にまたがる削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_MultiSegmentTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = SegmentsOf("  x", 1, 1, 1);
            var trimStrings = new Utf8StringMultiSpan(Memory(" "));
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - マルチセグメント: 各セグメントにまたがる繰り返し出現を全て削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_MultiSegmentRepeatedOccurrencesAcrossSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("ab", "ab", "X");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"), Memory("abab"));
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("X", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - マルチセグメント: マルチバイト文字がセグメント境界にまたがる削除文字列を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_MultiSegmentMultiByteTrimStringSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あいhi" (E3 81 82 E3 82 84 68 69) を 2 / 1 / 5 バイトに分割し、削除文字列をセグメント境界にまたがらせる
            var source = SegmentsOf("あいhi", 2, 1, 5);
            var trimStrings = new Utf8StringMultiSpan(Memory("あ"), Memory("あい"));
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8StringMultiSpan) - マルチセグメント: 先頭がどの削除文字列にも一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8StringMultiSpan_MultiSegmentFirstByteNotMatched_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("x", "ab", "ab");
            var trimStrings = new Utf8StringMultiSpan(Memory("ab"));
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(in trimStrings);

            // Assert
            Assert.Equal("xabab", result.ToString());
        }

        #endregion

        #region TrimStart(this Utf8StringSequence source, Utf8SearchValues trimValues)

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 検索値に一致する先頭の文字を全て削除する
        /// </summary>
        [Theory]
        [InlineData("##hi##", "#", "hi##")]
        [InlineData("  hi  ", " ", "hi  ")]
        [InlineData("abcXcba", "abc", "Xcba")]
        [InlineData("ababXabab", "ab", "Xabab")]
        [InlineData("hello", "#", "hello")]
        [InlineData("", "#", "")]
        [InlineData("###", "#", "")]
        [InlineData("a#b", "#", "a#b")]
        [InlineData("\t\n hi \n\t", "\t\n ", "hi \n\t")]
        public void TrimStart_Utf8SearchValues_CharSearchValues_RemovesAllLeadingMatches(string sourceText, string searchValueTexts, string expectedText)
        {
            // Arrange
            var source = Sequence(sourceText);
            var trimValues = new Utf8SearchValues(searchValueTexts.ToCharArray());

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal(expectedText, result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - マルチバイトの文字を検索値にした場合も文字単位で削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultiByteCharSearchValues_RemovesThem()
        {
            // Arrange
            var source = Sequence("あいhiいいあ");
            ReadOnlySpan<char> values = new[] { 'あ', 'い' };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hiいいあ", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hiいいあ"), result.ToArray());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - サロゲートペアのルーンを検索値にできる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_SupplementaryRuneSearchValues_RemovesThem()
        {
            // Arrange
            var source = Sequence("😀😀hi");
            ReadOnlySpan<Rune> values = new[] { new Rune(0x1F600) };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 文字列単位の検索値を複数指定すると先頭の一致を全て削除する
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultipleUtf8StringMemorySearchValues_RemovesAllOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi--ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - IEnumerable で検索値を渡した場合も先頭の一致を全て削除する
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EnumerableUtf8StringMemorySearchValues_RemovesAllOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            IEnumerable<Utf8StringMemory> values = CreateMemories(["ab", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi--ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - Utf8StringMultiSpan から作った検索値を削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_FromUtf8StringMultiSpan_RemovesAllOccurrences()
        {
            // Arrange
            var source = Sequence("ab--hi--ab");
            var multiSpan = new Utf8StringMultiSpan(Memory("ab"), Memory("--"));
            var trimValues = new Utf8SearchValues(in multiSpan);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi--ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 長い検索値が優先されるため "-" より "--" が先に削除される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_LongestSearchValueWins_RemovesLongestFirst()
        {
            // Arrange
            var source = Sequence("----hi");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["-", "--"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 末尾にある一致は保持される
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_TrailingOccurrence_PreservesIt()
        {
            // Arrange
            var source = Sequence("hi#");
            var trimValues = new Utf8SearchValues(new[] { '#' });

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi#", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: ソースが検索値より短い場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_SourceShorterThanSearchValue_ReturnsUnchanged()
        {
            // Arrange
            var source = Sequence("ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["abcd"]);
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("ab", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 削除結果は元のデータ上のスライスになる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_LeadingMatchesRemoved_ReturnsSliceOfSource()
        {
            // Arrange
            byte[] bytes = Encoding.UTF8.GetBytes("##hello");
            var source = new Utf8StringSequence(bytes);
            ReadOnlySpan<char> values = new[] { '#' };
            var trimValues = new Utf8SearchValues(values);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hello", result.ToString());
            Assert.Equal(Encoding.UTF8.GetBytes("hello"), result.ToArray());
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
            Assert.Throws<NullReferenceException>(() => Sequence("hello").TrimStart(trimValues));
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 境界値: ソースが空なら検索値が null でも例外なく空が返る (先に長さで打ち切られるため)
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_NullTrimValuesWithEmptySource_ReturnsEmpty()
        {
            // Arrange
            var source = Sequence(string.Empty);
            Utf8SearchValues trimValues = null!;

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 異常系: 空の検索値セットは Utf8SearchValues を構築できない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EmptyCharSearchValues_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<char>()));
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 異常系: 長さ 0 の検索値を含むセットは Utf8SearchValues を構築できない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_EmptyUtf8StringMemorySearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new[] { Memory(string.Empty) }));
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - 異常系: 単独サロゲートは UTF-8 に変換できない
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_LoneSurrogateChar_ThrowsEncoderFallbackException()
        {
            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => new Utf8SearchValues(new[] { '\uD800' }));
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - マルチセグメント: セグメント境界にまたがる検索値を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultiSegmentSearchValueSpanningBoundary_RemovesIt()
        {
            // Arrange
            var source = SegmentsOf("  x", 1, 1, 1);
            var trimValues = new Utf8SearchValues(new[] { ' ' });
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - マルチセグメント: 各セグメントにまたがる繰り返し出現を全て削除できる
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultiSegmentRepeatedOccurrencesAcrossSegments_RemovesAll()
        {
            // Arrange
            var source = MultiSegment("--", "-", "-x");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["-", "--"]);
            var trimValues = new Utf8SearchValues(values);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("x", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - マルチセグメント: マルチバイト文字がセグメント境界にまたがる検索値を扱える
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultiSegmentMultiByteSearchValueSpanningBoundary_RemovesIt()
        {
            // Arrange
            // "あいhi" (E3 81 82 E3 82 84 68 69) を 2 / 1 / 5 バイトに分割し、検索値をセグメント境界にまたがらせる
            var source = SegmentsOf("あいhi", 2, 1, 5);
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["あい"]);
            var trimValues = new Utf8SearchValues(values);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("hi", result.ToString());
        }

        /// <summary>
        /// TrimStart(Utf8SearchValues) - マルチセグメント: 先頭がどの検索値にも一致しない場合、元の内容が返る
        /// </summary>
        [Fact]
        public void TrimStart_Utf8SearchValues_MultiSegmentFirstByteNotMatched_ReturnsUnchanged()
        {
            // Arrange
            var source = MultiSegment("x", "ab", "ab");
            ReadOnlySpan<Utf8StringMemory> values = CreateMemories(["ab"]);
            var trimValues = new Utf8SearchValues(values);
            Assert.False(source.IsSingleSegment);

            // Act
            var result = source.TrimStart(trimValues);

            // Assert
            Assert.Equal("xabab", result.ToString());
        }

        #endregion
    }
}
