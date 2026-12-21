// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.Split メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_SplitTests
    {
        #region Utf8StringByteSplitEnumerable Split(in this Utf8StringSequence source, byte separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(byte) - 区切りバイトが存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - 区切りバイトが一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// Split(byte) - ソースの先頭が区切りバイトの場合、先頭に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a"));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "", "a" }, result);
        }

        /// <summary>
        /// Split(byte) - ソースの末尾が区切りバイトの場合、末尾に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b,"));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "b", "" }, result);
        }

        /// <summary>
        /// Split(byte) - 区切りバイトが連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,,b,"));

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - TrimEntries を指定した場合、各エントリの前後の空白を除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a , b "));

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a ,   , b "));

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - マルチバイトの UTF-8 コンテンツを分割した場合、正しくデコードされたサブ文字列を返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_MultiByteUtf8Content_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("あ,い"));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "あ", "い" }, result);
        }

        /// <summary>
        /// Split(byte) - 複数セグメントからなるシーケンスを分割した場合、全セグメントを跨いで分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("a,")));
            var second = first.Append(Encoding.UTF8.GetBytes("b,c"));
            var source = new Utf8StringSequence(first, 0, second, second.Memory.Length);

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// Split(byte) - NUL バイトを区切りとして指定した場合、その位置で分割する (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_NullByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(new byte[] { (byte)'a', 0, (byte)'b' });

            // Act
            var result = ToStringArray(source.Split(0));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(byte) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(byte) - ソースが区切りバイトのみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(byte) - ソースが区切りバイトのみで RemoveEmptyEntries を指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_SourceIsSeparatorOnlyWithRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",,"));

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(byte) - 空白のみのソースに TrimEntries を指定した場合、空エントリを一つ返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("   "));

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// Split(byte) - 空白のみのソースに TrimEntries と RemoveEmptyEntries を指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_WhitespaceOnlySourceWithTrimEntriesAndRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("   "));

            // Act
            var result = ToStringArray(source.Split((byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(byte) - 単一文字のソースに区切りバイトが存在しない場合、その文字を単一エントリとして返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_SingleCharacterSourceWithoutSeparator_ReturnsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a"));

            // Act
            var result = ToStringArray(source.Split((byte)','));

            // Assert
            Assert.Equal(new[] { "a" }, result);
        }

        /// <summary>
        /// Split(byte) - 列挙子を二回列挙しても同じ結果が得られる
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndByteSeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b,c"));
            var split = source.Split((byte)',');

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringCharSplitEnumerable Split(in this Utf8StringSequence source, char separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(char) - 区切り文字が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - 区切り文字が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// Split(char) - 区切り文字が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(char) - ソースの先頭と末尾が区切り文字の場合、両側に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_LeadingAndTrailingSeparators_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,"));

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// Split(char) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,,b,"));

            // Act
            var result = ToStringArray(source.Split(',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - TrimEntries を指定した場合、各エントリの前後の空白を除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a , b "));

            // Act
            var result = ToStringArray(source.Split(',', StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a ,   , b "));

            // Act
            var result = ToStringArray(source.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - UTF-8 でマルチバイトにエンコードされる区切り文字を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_MultiByteCharSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aあb"));

            // Act
            var result = ToStringArray(source.Split('あ'));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - フルワードの区切り文字を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_FullWidthCharSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a，b"));

            // Act
            var result = ToStringArray(source.Split('，'));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(char) - 複数セグメントからなるシーケンスを分割した場合、全セグメントを跨いで分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("a,")));
            var second = first.Append(Encoding.UTF8.GetBytes("b,c"));
            var source = new Utf8StringSequence(first, 0, second, second.Memory.Length);

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// Split(char) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(char) - ソースが区切り文字のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));

            // Act
            var result = ToStringArray(source.Split(','));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(char) - 空白のみのソースに TrimEntries と RemoveEmptyEntries を指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_WhitespaceOnlySourceWithTrimEntriesAndRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("   "));

            // Act
            var result = ToStringArray(source.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(char) - 単独サロゲートを区切り文字として指定した場合、列挙時に EncoderFallbackException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_UnpairedSurrogateSeparator_ThrowsEncoderFallbackExceptionOnEnumeration()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => ToStringArray(source.Split('\uD800')));
        }

        /// <summary>
        /// Split(char) - 列挙子を二回列挙しても同じ結果が得られる
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndCharSeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b,c"));
            var split = source.Split(',');

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringRuneSplitEnumerable Split(in this Utf8StringSequence source, Rune separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(Rune) - 区切り Rune が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - 区切り Rune が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// Split(Rune) - 区切り Rune が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,,b,"));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - TrimEntries を指定した場合、各エントリの前後の空白を除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a , b "));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a ,   , b "));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - UTF-8 で 3 バイトにエンコードされる区切り Rune を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_ThreeByteRuneSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aあb"));
            var separator = new Rune('あ');

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - サロゲートペアを要する非 BMP の区切り Rune を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_NonBmpRuneSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a\U0001F600b"));
            var separator = new Rune(0x1F600);

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - Unicode の最大コードポイントを区切り Rune として指定した場合、正しく分割する (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_MaximumUnicodeRuneSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a\uDBFF\uDFFFb"));
            var separator = new Rune(0x10FFFF);

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Rune) - 複数セグメントからなるシーケンスを分割した場合、全セグメントを跨いで分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("a,")));
            var second = first.Append(Encoding.UTF8.GetBytes("b,c"));
            var source = new Utf8StringSequence(first, 0, second, second.Memory.Length);
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// Split(Rune) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(Rune) - ソースが区切り Rune のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(Rune) - 空白のみのソースに TrimEntries と RemoveEmptyEntries を指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_WhitespaceOnlySourceWithTrimEntriesAndRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("   "));
            var separator = new Rune(',');

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(Rune) - 列挙子を二回列挙しても同じ結果が得られる
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndRuneSeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b,c"));
            var split = source.Split(new Rune(','));

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringStringSplitEnumerable Split(in this Utf8StringSequence source, Utf8StringMemory separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split(Utf8StringMemory) - 区切り文字列が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_SeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXb"));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - 区切り文字列が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - 区切り文字列が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXXXb"));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - ソースの先頭と末尾が区切り文字列の場合、両側に空エントリを返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_LeadingAndTrailingSeparators_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("XXaXX"));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXXXb"));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - TrimEntries を指定した場合、各エントリの前後の空白を除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" aXX b "));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" aXX  XX b "));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - UTF-8 でマルチバイトにエンコードされる区切り文字列を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_MultiByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a日b"));
            var separator = ToUtf8StringMemory("日");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - 複数セグメントからなるシーケンスを分割した場合、全セグメントを跨いで分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("aXX")));
            var second = first.Append(Encoding.UTF8.GetBytes("bXXc"));
            var source = new Utf8StringSequence(first, 0, second, second.Memory.Length);
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - 区切り文字列がセグメント境界を跨ぐ場合、正しく分割する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_SeparatorSpanningSegmentBoundary_ReturnsSubstrings()
        {
            // Arrange
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abX")));
            var second = first.Append(Encoding.UTF8.GetBytes("Xcd"));
            var source = new Utf8StringSequence(first, 0, second, second.Memory.Length);
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "ab", "cd" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - ソースが区切り文字列のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("XX"));
            var separator = ToUtf8StringMemory("XX");

            // Act
            var result = ToStringArray(source.Split(separator));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - 空の区切り文字列を指定した場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_EmptySeparator_ThrowsArgumentException()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXb"));
            var separator = ToUtf8StringMemory(string.Empty);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => source.Split(separator));
            Assert.Equal("separator", exception.ParamName);
        }

        /// <summary>
        /// Split(Utf8StringMemory) - 列挙子を二回列挙しても同じ結果が得られる
        /// </summary>
        [Fact]
        public void Split_Utf8StringSequenceAndUtf8StringMemorySeparator_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXbXXc"));
            var split = source.Split(ToUtf8StringMemory("XX"));

            // Act
            var first = ToStringArray(split);
            var second = ToStringArray(split);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        /// <summary>
        /// 列挙結果を文字列配列として materialize するヘルパー
        /// </summary>
        private static string[] ToStringArray(IEnumerable<Utf8StringSequence> source)
        {
            var result = new List<string>();
            foreach (var item in source)
            {
                result.Add(item.ToString());
            }
            return result.ToArray();
        }

        /// <summary>
        /// 文字列を UTF-8 エンコードして <see cref="Utf8StringMemory"/> を作成するヘルパー
        /// </summary>
        private static Utf8StringMemory ToUtf8StringMemory(string value)
        {
            return new Utf8StringMemory(Encoding.UTF8.GetBytes(value));
        }
    }
}
