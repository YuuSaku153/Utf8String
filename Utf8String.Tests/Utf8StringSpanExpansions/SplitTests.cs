// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// <see cref="Utf8StringSpanExpansions"/> の Split 拡張メソッド (Utf8StringSpan 版) の単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_SplitTests
    {
        #region Utf8StringSpanByteSplitEnumerable Split(in this Utf8StringSpan source, byte separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(byte) - 区切りバイトが存在する場合、区切られたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - options を省略した既定値は StringSplitOptions.None として振る舞い、空エントリが保持される (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_OptionsOmitted_BehavesAsNone()
        {
            // Arrange
            var source = ToSpan("a,,b");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - 区切りバイトが一つも存在しない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// Split(byte) - 先頭が区切りバイトの場合、先頭に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = ToSpan(",a");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "", "a" }, result);
        }

        /// <summary>
        /// Split(byte) - 末尾が区切りバイトの場合、末尾に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = ToSpan("a,");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "" }, result);
        }

        /// <summary>
        /// Split(byte) - 区切りバイトが連続する場合、間に空エントリを返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = ToSpan("a,,b");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - RemoveEmptyEntries 指定時、連続する区切りバイトによる空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan("a,,b,");

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a , b ");

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - TrimEntries のみを指定した場合、空白のみのソースは空エントリ 1 件として保持される (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = ToSpan("   ");

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// Split(byte) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a , , b ");

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - マルチバイト UTF-8 内容を含むソースでも正しく分割・デコードできる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_MultiByteUtf8Content_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = ToSpan("あ,い,う");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, result);
        }

        /// <summary>
        /// Split(byte) - バイト値 0 を区切りとして使用できる (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_NullByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a\0b");

            // Act
            var result = ToStringArray(source.Split((byte)0));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - 空のソースの場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(byte) - 1文字のみのソースに区切りバイトが無い場合、その文字を単一エントリとして返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_SingleCharacterSourceWithoutSeparator_ReturnsSingleEntry()
        {
            // Arrange
            var source = ToSpan("a");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a" }, result);
        }

        /// <summary>
        /// Split(byte) - ソースが区切りバイトのみの場合、前後の空エントリ 2 件を返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan(",");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(byte) - ソースが区切りバイトのみで RemoveEmptyEntries を指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_SourceIsSeparatorOnlyWithRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(",");

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(byte) - 単一文字の両端が区切りバイトの場合、両側に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_SeparatorBeforeAndAfterSingleCharacter_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = ToSpan(",a,");

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// Split(byte) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndByteSeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var split = source.Split((byte)',');

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringSpanCharSplitEnumerable Split(in this Utf8StringSpan source, char separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(char) - 区切り文字が存在する場合、区切られたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b");

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - 区切り文字が一つも存在しない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");

            // Act
            var result = ToStringArray(source.Split(';'));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// Split(char) - 区切り文字が連続する場合、間に空エントリを返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = ToSpan("a,,b");

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(char) - 先頭と末尾が区切り文字の場合、両側に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_LeadingAndTrailingSeparators_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = ToSpan(",a,");

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// Split(char) - RemoveEmptyEntries 指定時、空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan("a,,b");

            // Act
            var result = ToStringArray(source.Split(',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a , b ");

            // Act
            var result = ToStringArray(source.Split(',', StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a , , b ");

            // Act
            var result = ToStringArray(source.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - 2バイトでエンコードされる文字を区切りとして使用できる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_TwoByteCharSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a\u00B7b");

            // Act
            var result = ToStringArray(source.Split('\u00B7'));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - 3バイトでエンコードされる全角文字を区切りとして使用できる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_ThreeByteFullWidthCharSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a\uFF0Cb");

            // Act
            var result = ToStringArray(source.Split('\uFF0C'));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - 空のソースの場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(char) - ソースが区切り文字のみの場合、前後の空エントリ 2 件を返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan(",");

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(char) - 単独サロゲートを区切りとして指定した場合、UTF-8 エンコードに失敗して EncoderFallbackException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_UnpairedSurrogateSeparator_ThrowsEncoderFallbackException()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("a,b");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() =>
            {
                var source = new Utf8StringSpan(bytes);
                foreach (var entry in source.Split('\uD800'))
                {
                    Assert.NotNull(entry.ToString());
                }
            });
        }

        /// <summary>
        /// Split(char) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndCharSeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var split = source.Split(',');

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringSpanRuneSplitEnumerable Split(in this Utf8StringSpan source, Rune separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(Rune) - 区切り Rune が存在する場合、区切られたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b");

            // Act
            var result = ToStringArray(source.Split(new Rune(',')));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - 区切り Rune が一つも存在しない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");

            // Act
            var result = ToStringArray(source.Split(new Rune(';')));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// Split(Rune) - 区切り Rune が連続する場合、間に空エントリを返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = ToSpan("a,,b");

            // Act
            var result = ToStringArray(source.Split(new Rune(',')));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - RemoveEmptyEntries 指定時、空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan("a,,b");

            // Act
            var result = ToStringArray(source.Split(new Rune(','), StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a , b ");

            // Act
            var result = ToStringArray(source.Split(new Rune(','), StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a , , b ");

            // Act
            var result = ToStringArray(source.Split(new Rune(','), StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - 3バイトでエンコードされる Rune を区切りとして使用できる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_ThreeByteRuneSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a\u3001b");

            // Act
            var result = ToStringArray(source.Split(new Rune('\u3001')));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - 4バイトでエンコードされる非 BMP の Rune を区切りとして使用できる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_NonBmpRuneSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a\U0001F600b");

            // Act
            var result = ToStringArray(source.Split(new Rune(0x1F600)));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - Unicode の最大コードポイント U+10FFFF を区切りとして使用できる (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_MaximumUnicodeRuneSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a\U0010FFFFb");

            // Act
            var result = ToStringArray(source.Split(new Rune(0x10FFFF)));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - 空のソースの場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);

            // Act
            var result = ToStringArray(source.Split(new Rune(',')));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(Rune) - ソースが区切り Rune のみの場合、前後の空エントリ 2 件を返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan(",");

            // Act
            var result = ToStringArray(source.Split(new Rune(',')));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(Rune) - ASCII 区切り Rune はマルチバイト文字の途中では一致しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_AsciiRuneSeparatorWithMultiByteContent_DoesNotSplitInsideCharacter()
        {
            // Arrange
            var source = ToSpan("あ,い");

            // Act
            var result = ToStringArray(source.Split(new Rune(',')));

            // Assert
            Assert.Equal(new[] { "あ", "い" }, result);
        }

        /// <summary>
        /// Split(Rune) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndRuneSeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var split = source.Split(new Rune(','));

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringSpanStringSplitEnumerable Split(in this Utf8StringSpan source, Utf8StringSpan separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(Utf8StringSpan) - 区切り文字列が存在する場合、区切られたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a::b");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 区切り文字列が一つも存在しない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("a,b");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a,b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 区切り文字列が連続する場合、間に空エントリを返す (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = ToSpan("a::::b");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 先頭と末尾が区切り文字列の場合、両側に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_LeadingAndTrailingSeparators_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = ToSpan("::a::");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - RemoveEmptyEntries 指定時、空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan("a::::b::");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a :: b ");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a ::  :: b ");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - マルチバイト UTF-8 でエンコードされた区切り文字列を使用できる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_MultiByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("あ、い、う");
            var separator = ToSpan("、");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 区切りは Ordinal セマンティクスなので、全角と半角は一致しない (否定系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_OrdinalMatchingBetweenFullWidthAndHalfWidth_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("a\uFF0Cb");
            var separator = ToSpan(",");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a\uFF0Cb" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 空のソースの場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - ソースが区切り文字列のみの場合、前後の空エントリ 2 件を返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan("::");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - ソースが区切り文字列より短い場合、ソース全体を単一エントリとして返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_SourceShorterThanSeparator_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("a");
            var separator = ToSpan("::");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a" }, result);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 空の区切り文字列を指定した場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_EmptySeparator_ThrowsArgumentException()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("a::b");
            var separatorBytes = Array.Empty<byte>();

            // Act
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                var source = new Utf8StringSpan(bytes);
                source.Split(new Utf8StringSpan(separatorBytes));
            });

            // Assert
            Assert.Equal("separator", exception.ParamName);
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 空の区切り文字列には RemoveEmptyEntries を指定しても ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_EmptySeparatorWithRemoveEmptyEntries_ThrowsArgumentException()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("a::b");
            var separatorBytes = Array.Empty<byte>();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
            {
                var source = new Utf8StringSpan(bytes);
                source.Split(new Utf8StringSpan(separatorBytes), StringSplitOptions.RemoveEmptyEntries);
            });
        }

        /// <summary>
        /// Split(Utf8StringSpan) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanAndUtf8StringSpanSeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a::b::c");
            var separator = ToSpan("::");
            var split = source.Split(separator);

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        /// <summary>
        /// 文字列を UTF-8 エンコードして <see cref="Utf8StringSpan"/> を作成するヘルパー
        /// </summary>
        private static Utf8StringSpan ToSpan(string value)
        {
            return new Utf8StringSpan(Encoding.UTF8.GetBytes(value));
        }

        /// <summary>
        /// バイト区切り文字の列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanByteSplitEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// 文字区切り文字の列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanCharSplitEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// Rune 区切り文字の列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanRuneSplitEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// 文字列区切り文字の列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanStringSplitEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }
    }
}
