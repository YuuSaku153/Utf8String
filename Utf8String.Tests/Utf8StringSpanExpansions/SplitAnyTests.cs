// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// <see cref="Utf8StringSpanExpansions"/> の SplitAny 拡張メソッド (Utf8StringSpan 版) の単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_SplitAnyTests
    {
        #region Utf8StringSpanBytesSplitAnyEnumerable SplitAny(in this Utf8StringSpan source, ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 単一の区切りバイトが存在する場合、区切られたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 複数の区切りバイトを指定し、いずれにも一致する場合、全てで区切った結果を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_MultipleSeparatorsPresent_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("a,b;c");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - options を省略した既定値は StringSplitOptions.None として振る舞い、空エントリが保持される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_OptionsOmitted_BehavesAsNone()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - ソースに区切りバイトが一度も現れない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 先頭が区切りバイトの場合、先頭に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = ToSpan(",a");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 末尾が区切りバイトの場合、末尾に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = ToSpan("a,");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 区切りバイトが連続する場合、間に空エントリを返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - RemoveEmptyEntries 指定時、連続する区切りバイトによる空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(",a,,b,");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a , b ");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - TrimEntries のみを指定した場合、空白のみのソースは空エントリ 1 件として保持される (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = ToSpan("   ");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a ,   , b ");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 空のソースを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - ソースが区切りバイトのみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan(",");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 区切りバイトが空の集合の場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_EmptySeparators_ReturnsArgumentException()
        {
            // Act
            var exception = Assert.Throws<ArgumentException>(EnumerateWithZeroLengthByteSeparators);

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - ASCII 区切りバイトでマルチバイト UTF-8 文字列を分割した場合、正しくデコードされたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_MultiByteSourceWithAsciiSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = ToSpan("あ,い");
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "い" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - バイト値 0 を区切りとして指定した場合、その位置で分割される (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_ZeroByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("a\0b"));
            var separators = new byte[] { 0 };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 区切りバイトがマルチバイト文字の途中バイトと一致する場合、バイト位置で分割される (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_SeparatorMatchesByteInsideMultiByteCharacter_SplitsAtBytePosition()
        {
            // Arrange
            // "あい" = E3 81 82 E3 81 84 なので、0x81 は両文字の途中バイトである
            var source = ToSpan("あい");
            var separators = new byte[] { 0x81 };

            // Act
            var lengths = ToByteLengthArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { 1, 2, 1 }, lengths);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - スライスしたソースを指定した場合、スライス範囲のみを分割する (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_SlicedSource_ReturnsSubstringsWithinSliceOnly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("zzza,bzzz");
            var source = new Utf8StringSpan(new ReadOnlyMemory<byte>(bytes, 3, 3));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;byte&gt;) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanByte_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var separators = new byte[] { (byte)',' };
            var split = source.SplitAny(separators);

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringSpanCharsSplitAnyEnumerable SplitAny(this in Utf8StringSpan source, ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 単一の区切り文字を指定した場合、その位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 複数の区切り文字を指定した場合、いずれにも一致する位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_MultipleSeparatorsPresent_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("a,b;c");
            var separators = new[] { ',', ';' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - options を省略した既定値は StringSplitOptions.None として振る舞い、空エントリが保持される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_DefaultOptions_ReturnsEmptyEntries()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - ソースに区切り文字が一度も現れない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");
            var separators = new[] { ',', ';' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - RemoveEmptyEntries 指定時、連続する区切り文字による空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a , b ");
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a ,   , b ");
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 空のソースを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - ソースが区切り文字のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan(",");
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - マルチバイト文字を区切りとして指定した場合、その UTF-8 バイト列の位置で区切る (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_MultiByteCharacterSeparator_SplitsAtEncodedBytes()
        {
            // Arrange
            var source = ToSpan("あいいう");
            var separators = new[] { 'い' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "", "う" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 区切り文字が空の集合の場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_EmptySeparators_ReturnsArgumentException()
        {
            // Act
            var exception = Assert.Throws<ArgumentException>(() => ToSpan("a,b").SplitAny(ReadOnlySpan<char>.Empty));

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 単独サロゲートを区切り文字に含めた場合、UTF-8 エンコードに失敗して EncoderFallbackException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_UnpairedSurrogateSeparator_ThrowsEncoderFallbackException()
        {
            // Arrange
            var separators = new[] { ',', '\uD83D' };

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() =>
            {
                var source = ToSpan("a\U0001F600b");
                foreach (var entry in source.SplitAny(separators))
                {
                    _ = entry;
                }
            });
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanChar_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var separators = new[] { ',' };
            var split = source.SplitAny(separators);

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringSpanRunesSplitAnyEnumerable SplitAny(in this Utf8StringSpan source, ReadOnlySpan<Rune> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 単一の区切り Rune を指定した場合、その位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 複数の区切り Rune を指定した場合、いずれにも一致する位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_MultipleSeparatorsPresent_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("a,b;c");
            var separators = new[] { new Rune(','), new Rune(';') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - options を省略した既定値は StringSplitOptions.None として振る舞い、空エントリが保持される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_DefaultOptions_ReturnsEmptyEntries()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - ソースに区切り Rune が一度も現れない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");
            var separators = new[] { new Rune(','), new Rune(';') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - RemoveEmptyEntries 指定時、連続する区切り Rune による空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a , b ");
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a ,   , b ");
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 空のソースを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - ソースが区切り Rune のみ場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan(",");
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - サロゲートペアで構成される Rune を区切りとして指定した場合、その位置で区切る (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_AstralPlaneRuneSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a\U0001F600b");
            var separators = new[] { new Rune(0x1F600) };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 区切り Rune が空の集合の場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_EmptySeparators_ReturnsArgumentException()
        {
            // Act
            var exception = Assert.Throws<ArgumentException>(() => ToSpan("a,b").SplitAny(ReadOnlySpan<Rune>.Empty));

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndReadOnlySpanRune_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var separators = new[] { new Rune(',') };
            var split = source.SplitAny(separators);

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringSpanStringsSplitAnyEnumerable SplitAny(in this Utf8StringSpan source, scoped in Utf8StringMultiSpan separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 単一の区切り文字列が存在する場合、区切られたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a::b");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 複数の区切り文字列を指定し、いずれにも一致する場合、全てで区切った結果を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_MultipleSeparatorsPresent_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("a,b;c");
            var separators = new Utf8StringMultiSpan(ToSpan(","), ToSpan(";"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 複数文字の区切り文字列に一致した場合、区切り文字列全体が消費される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_MultiCharacterSeparatorPresent_WholeSeparatorIsConsumed()
        {
            // Arrange
            var source = ToSpan("a--b");
            var separators = new Utf8StringMultiSpan(stackalloc byte[] { (byte)'-', (byte)'-' });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - options を省略した既定値は StringSplitOptions.None として振る舞い、空エントリが保持される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_OptionsOmitted_BehavesAsNone()
        {
            // Arrange
            var source = ToSpan("a::::b");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - ソースに区切り文字列が一度も現れない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 区切り文字列の先頭バイトが一致しても後続が一致しない場合、分割しない (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_SeparatorStartByteMatchesButRemainderDiffers_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("a-x-b");
            var separators = new Utf8StringMultiSpan(ToSpan("--"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a-x-b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 先頭が区切り文字列の場合、先頭に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = ToSpan("::a");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 末尾が区切り文字列の場合、末尾に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = ToSpan("a::");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 区切り文字列が連続する場合、間に空エントリを返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = ToSpan("a::::b");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - RemoveEmptyEntries 指定時、連続する区切り文字列による空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan("::a::::b::");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a :: b ");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - TrimEntries のみを指定した場合、空白のみのソースは空エントリ 1 件として保持される (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = ToSpan("   ");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a ::   :: b ");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 空のソースを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - ソースが区切り文字列のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan("::");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 区切り文字列を保持しない既定値の Utf8StringMultiSpan を指定した場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_ZeroLengthSeparators_ReturnsArgumentException()
        {
            // Act
            var exception = Assert.Throws<ArgumentException>(EnumerateWithZeroLengthSeparators);

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - マルチバイト UTF-8 区切り文字列を指定した場合、正しくデコードされたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_MultiByteSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = ToSpan("あいう");
            var separators = new Utf8StringMultiSpan("い"u8);

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "う" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 保持できる上限の 16 個の区切り文字列を指定した場合、全てで区切った結果を返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_MaximumSixteenSeparators_ReturnsSubstringsSplitAtAllSeparators()
        {
            // Arrange
            var source = ToSpan("1a2b3c4d5e6f7g8h9iAjBkClDmEnFoGp");
            var separators = new Utf8StringMultiSpan(
                ToSpan("1"), ToSpan("2"), ToSpan("3"), ToSpan("4"),
                ToSpan("5"), ToSpan("6"), ToSpan("7"), ToSpan("8"),
                ToSpan("9"), ToSpan("A"), ToSpan("B"), ToSpan("C"),
                ToSpan("D"), ToSpan("E"), ToSpan("F"), ToSpan("G"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 先頭が共通の重なる区切り文字列のうち長い方を先に登録した場合、長い方が一致する (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_OverlappingSeparatorsWithLongerRegisteredFirst_ReturnsSubstringsSplitByLongerSeparator()
        {
            // Arrange
            var source = ToSpan("a--b");
            var separators = new Utf8StringMultiSpan(ToSpan("--"), ToSpan("-"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 先頭が共通の重なる区切り文字列のうち短い方を先に登録した場合、登録順に従い短い方が一致する (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_OverlappingSeparatorsWithShorterRegisteredFirst_ReturnsSubstringsSplitByShorterSeparator()
        {
            // Arrange
            var source = ToSpan("a--b");
            var separators = new Utf8StringMultiSpan(ToSpan("-"), ToSpan("--"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - スライスしたソースを指定した場合、スライス範囲のみを分割する (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_SlicedSource_ReturnsSubstringsWithinSliceOnly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("zzza::bzzz");
            var source = new Utf8StringSpan(new ReadOnlyMemory<byte>(bytes, 3, 4));
            var separators = new Utf8StringMultiSpan(ToSpan("::"));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a::b::c");
            var separators = new Utf8StringMultiSpan(ToSpan("::"));
            var split = source.SplitAny(separators);

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        /// <summary>
        /// SplitAny(Utf8StringMultiSpan) - 空の区切り文字列は Utf8StringMultiSpan の構築時点で ArgumentOutOfRangeException がスローされるため、SplitAny は空の区切り文字列を受け取れない (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8StringMultiSpan_EmptySeparator_ReturnsArgumentOutOfRangeExceptionAtSeparatorConstruction()
        {
            // Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(ConstructMultiSpanWithEmptySeparator);

            // Assert
            Assert.Equal("span0", exception.ParamName);
        }

        #endregion

        #region Utf8StringSpanSearchValuesSplitEnumerable SplitAny(in this Utf8StringSpan source, Utf8SearchValues separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 単一の区切り値が登録された Utf8SearchValues を指定した場合、その位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b");
            var separators = new Utf8SearchValues(new[] { ToMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数の区切り値が登録された Utf8SearchValues を指定した場合、いずれにも一致する位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_MultipleSeparatorsPresent_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("aXXb--c");
            var separators = new Utf8SearchValues(new[] { ToMemory("XX"), ToMemory("--") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 文字から構築した Utf8SearchValues を指定した場合、その位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SeparatorsBuiltFromChars_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("a,b;c");
            var separators = new Utf8SearchValues(',', ';');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - Rune から構築した Utf8SearchValues を指定した場合、その位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SeparatorsBuiltFromRunes_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("a,b;c");
            var separators = new Utf8SearchValues(new Rune(','), new Rune(';'));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - IEnumerable&lt;Utf8StringMemory&gt; から構築した Utf8SearchValues を指定した場合、その位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SeparatorsBuiltFromEnumerableUtf8StringMemory_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("a,b;c");
            var values = new List<Utf8StringMemory> { ToMemory(","), ToMemory(";") };
            var separators = new Utf8SearchValues(values);

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - options を省略した既定値は StringSplitOptions.None として振る舞い、空エントリが保持される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_OptionsOmitted_BehavesAsNone()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - ソースに区切り値が一度も現れない場合、ソース全体を単一エントリとして返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("abc");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値の先頭バイトが一致しても後続が一致しない場合、分割しない (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SeparatorStartByteMatchesButRemainderDiffers_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("a-x-b");
            var separators = new Utf8SearchValues(new[] { ToMemory("--") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a-x-b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 先頭バイトが共通の複数の区切り値を登録した場合、双方で区切る (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SeparatorsSharingStartByte_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("aXXbXYc");
            var separators = new Utf8SearchValues(new[] { ToMemory("XX"), ToMemory("XY") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数文字の区切り値に一致した場合、区切り値全体が消費される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_MultiCharacterSeparatorPresent_WholeSeparatorIsConsumed()
        {
            // Arrange
            var source = ToSpan("a--b");
            var separators = new Utf8SearchValues(new[] { ToMemory("--") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 先頭が区切り値の場合、先頭に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = ToSpan(",a");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 末尾が区切り値の場合、末尾に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = ToSpan("a,");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値が連続する場合、間に空エントリを返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = ToSpan("a,,b");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - RemoveEmptyEntries 指定時、先頭・末尾・連続する区切り値による空エントリが除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(",a,,b,");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - TrimEntries 指定時、各サブ文字列の前後の空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = ToSpan(" a , b ");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - TrimEntries のみを指定した場合、空白のみのソースは空エントリ 1 件として保持される (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = ToSpan("   ");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - TrimEntries | RemoveEmptyEntries 指定時、空白のみのエントリも除去される (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = ToSpan(" a ,   , b ");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 空のソースを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = ToSpan(string.Empty);
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - ソースが区切り値のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = ToSpan(",");
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - マルチバイト UTF-8 区切り値を指定した場合、正しくデコードされたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_MultiByteSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = ToSpan("あいう");
            var separators = new Utf8SearchValues(new[] { ToMemory("い") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "う" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - マルチバイト文字から構築した Utf8SearchValues を指定した場合、正しくデコードされたサブ文字列を返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_MultiByteSeparatorBuiltFromChar_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = ToSpan("うあお");
            var separators = new Utf8SearchValues('あ');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "う", "お" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - スライスしたソースを指定した場合、スライス範囲のみを分割する (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_SlicedSource_ReturnsSubstringsWithinSliceOnly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("zzza,bzzz");
            var source = new Utf8StringSpan(new ReadOnlyMemory<byte>(bytes, 3, 3));
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 返された列挙子を二回列挙しても同じ結果が得られる (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b,c");
            var separators = new Utf8SearchValues(',');
            var split = source.SplitAny(separators);

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 空の区切り値集合は Utf8SearchValues の構築時点で拒否されるため、SplitAny は空の区切り値集合を受け取れない (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_EmptySeparatorSet_ReturnsArgumentOutOfRangeExceptionAtSeparatorConstruction()
        {
            // Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<char>()));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 長さゼロの区切り値は Utf8SearchValues の構築時点で拒否されるため、空の区切り値では分割できない (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValues_ZeroLengthSeparator_ReturnsArgumentOutOfRangeExceptionAtSeparatorConstruction()
        {
            // Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new[] { new Utf8StringMemory(Array.Empty<byte>()) }));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        #endregion

        #region SplitAny(in this Utf8StringSpan source, Utf8SearchValues separators - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 単一の区切り値が登録された Utf8SearchValues を指定した場合、その位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValuesFromMultiSpan_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = ToSpan("a,b");
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数の区切り値が登録された Utf8SearchValues を指定した場合、いずれにも一致する位置で区切る (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValuesFromMultiSpan_MultipleSeparatorsPresent_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("aXXb--c");
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToMemory("XX"), ToMemory("--")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値の先頭バイトが一致しても後続が一致しない場合、分割しない (否定系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValuesFromMultiSpan_SeparatorStartByteMatchesButRemainderDiffers_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = ToSpan("a-x-b");
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToMemory("--")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a-x-b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 先頭バイトが共通の複数の区切り値を登録した場合、双方で区切る (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValuesFromMultiSpan_SeparatorsSharingStartByte_ReturnsSubstringsSplitAtEach()
        {
            // Arrange
            var source = ToSpan("aXXbXYc");
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToMemory("XX"), ToMemory("XY")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数文字の区切り値に一致した場合、区切り値全体が消費される (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValuesFromMultiSpan_MultiCharacterSeparatorPresent_WholeSeparatorIsConsumed()
        {
            // Arrange
            var source = ToSpan("a--b");
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToMemory("--")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - マルチバイト UTF-8 区切り値を指定した場合、正しくデコードされたサブ文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValuesFromMultiSpan_MultiByteSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = ToSpan("あいう");
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToMemory("い")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "う" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 長さゼロの区切り値は Utf8StringMultiSpan の構築時点で拒否されるため、空の区切り値では分割できない (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSpanAndUtf8SearchValuesFromMultiSpan_ZeroLengthSeparator_ReturnsArgumentOutOfRangeExceptionAtSeparatorConstruction()
        {
            // Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new Utf8StringMultiSpan(new Utf8StringMemory(Array.Empty<byte>()))));

            // Assert
            Assert.Equal("span0", exception.ParamName);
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
        /// バイト集合区切りの列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanBytesSplitAnyEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// バイト集合区切りの列挙結果を各サブ文字列のバイト長配列として materialize するヘルパー
        /// </summary>
        private static int[] ToByteLengthArray(Utf8StringSpanBytesSplitAnyEnumerable source)
        {
            var result = new List<int>();
            foreach (var item in source)
            {
                result.Add(item.Length);
            }
            return result.ToArray();
        }

        /// <summary>
        /// 空の区切り文字列から <see cref="Utf8StringMultiSpan"/> を構築するヘルパー。
        /// ref 構造体はラムダ式で捕捉できないため、ここで構築する。
        /// </summary>
        private static void ConstructMultiSpanWithEmptySeparator()
        {
            var emptySeparator = new Utf8StringSpan(Array.Empty<byte>());
            _ = new Utf8StringMultiSpan(in emptySeparator);
        }

        /// <summary>
        /// 区切り文字列を保持しない <see cref="Utf8StringMultiSpan"/> で SplitAny を呼び出すヘルパー。<br/>
        /// Utf8StringSpan は ref struct のためラムダ式で捕捉できず、例外検証用にメソッド化している。
        /// </summary>
        private static void EnumerateWithZeroLengthSeparators()
        {
            var source = ToSpan("a::b");
            var separators = default(Utf8StringMultiSpan);
            _ = source.SplitAny(separators);
        }

        /// <summary>
        /// 空の区切りバイト集合で SplitAny を呼び出すヘルパー。<br/>
        /// Utf8StringSpan は ref struct のためラムダ式で捕捉できず、例外検証用にメソッド化している。
        /// </summary>
        private static void EnumerateWithZeroLengthByteSeparators()
        {
            var source = ToSpan("a,b");
            var separators = Array.Empty<byte>();
            _ = source.SplitAny(separators);
        }

        /// <summary>
        /// 文字列を UTF-8 エンコードして <see cref="Utf8StringMemory"/> を作成するヘルパー
        /// </summary>
        private static Utf8StringMemory ToMemory(string value)
        {
            return new Utf8StringMemory(Encoding.UTF8.GetBytes(value));
        }

        /// <summary>
        /// 検索値集合区切りの列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanSearchValuesSplitEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// 文字集合区切りの列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanCharsSplitAnyEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// Rune 集合区切りの列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanRunesSplitAnyEnumerable source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// 文字列集合区切りの列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(Utf8StringSpanStringsSplitAnyEnumerable source)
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
