// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.SplitAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_SplitAnyTests
    {
        #region Utf8StringBytesSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, ReadOnlyMemory<byte> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 単一の区切りバイトが存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 複数の区切りバイトを指定し、いずれにも一致する場合、全てで区切った結果を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b;c"));
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 区切りバイトが一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 先頭が区切りバイトの場合、先頭に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(",a"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 末尾が区切りバイトの場合、末尾に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 区切りバイトが連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,,b"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,,b,"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - TrimEntries を指定した場合、各エントリの前後の空白を除去して返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" a , b "));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - TrimEntries と RemoveEmptyEntries を同時に指定し、空白のみのエントリが存在する場合、空でないエントリのみを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" , a "));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - マルチバイト UTF-8 内容を含むソースを区切った場合、正しくデコードされたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_MultiByteUtf8Content_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あ,い,う"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - ソースの一部スライスを区切った場合、スライス範囲のみを分割対象とする
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_SlicedSource_ReturnsSubstringsWithinSliceOnly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("x,y,z");
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(bytes, 2, 3));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "y", "z" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 空のメモリを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 区切りバイトが空集合の場合、ソース全体を単一エントリとして返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_EmptySeparators_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = Array.Empty<byte>();

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a,b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - ソースが区切りバイトのみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - ソースが区切りバイトのみで RemoveEmptyEntries を指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_SourceIsSeparatorOnlyWithRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(",,"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 空白のみのソースに TrimEntries を指定した場合、空のエントリを一つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("   "));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 空白のみのソースに TrimEntries と RemoveEmptyEntries を指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_WhitespaceOnlySourceWithTrimEntriesAndRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("   "));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 1 バイトのみのソースに区切りバイトが含まれない場合、その 1 バイトを単一エントリとして返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_SingleByteSourceWithoutSeparator_ReturnsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(new byte[] { (byte)'a' });
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 1 文字の前後が区切りバイトの場合、前後に空エントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_SeparatorBeforeAndAfterSingleCharacter_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(",a,"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 同じ列挙子を二回列挙した場合、同じサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlyMemoryByte_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b,c"));
            var separators = new byte[] { (byte)',' };
            var enumerable = source.SplitAny(separators);

            // Act
            var first = ToStringArray(enumerable);
            var second = ToStringArray(enumerable);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringCharsSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, scoped in ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 単一の区切り文字が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 複数の区切り文字を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b;c"));
            var separators = new[] { ',', ';' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 区切り文字が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - UTF-8 でマルチバイトにエンコードされる区切り文字を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_MultiByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aあb"));
            var separators = new[] { 'あ' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - フルワードの区切り文字を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_FullWidthSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a，b"));
            var separators = new[] { '，' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 区切り文字が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,,b"));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(",a,,b,"));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" a , , b "));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 空白文字を区切り文字として指定した場合、単語ごとに分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_WhiteSpaceSeparator_ReturnsWords()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a b"));
            var separators = new[] { ' ' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 空のメモリを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 区切り文字が空集合の場合、ソース全体を単一エントリとして返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_EmptySeparators_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = Array.Empty<char>();

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a,b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - ソースが区切り文字のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 単独サロゲートを区切り文字として指定した場合、EncoderFallbackException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_UnpairedSurrogateSeparator_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = new[] { '\uD800' };

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => source.SplitAny(separators));
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - ソースが区切り文字で始まる場合、先頭に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(",a,b"));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - ソースが区切り文字で終わる場合、末尾に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b,"));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - TrimEntries を指定した場合、各エントリの前後の空白を除去して返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" a , b "));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 空白のみのソースに TrimEntries を指定した場合、空エントリを一つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("   "));
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 同じ列挙を二回実行した場合、同じサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanChar_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b,c"));
            var separators = new[] { ',' };
            var enumerable = source.SplitAny(separators);

            // Act
            var first = ToStringArray(enumerable);
            var second = ToStringArray(enumerable);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringRunesSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, scoped in ReadOnlySpan<Rune> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 単一の区切り Rune が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 複数の区切り Rune を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b;c"));
            var separators = new[] { new Rune(','), new Rune(';') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 区切り Rune が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - UTF-8 で 3 バイトにエンコードされる区切り Rune を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_ThreeByteSeparatorRune_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aあb"));
            var separators = new[] { new Rune('あ') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - サロゲートペアを要する非 BMP の区切り Rune を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_NonBmpSeparatorRune_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a\U0001F600b\U0001F600c"));
            var separators = new[] { new Rune(0x1F600) };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 区切り Rune が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,,b"));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,,b"));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" a ,   , b "));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 空のメモリを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 区切り Rune が空集合の場合、ソース全体を単一エントリとして返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_EmptySeparators_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = Array.Empty<Rune>();

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a,b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - ソースが区切り Rune のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - ソースの先頭と末尾が区切り Rune の場合、両側に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_LeadingAndTrailingSeparators_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(",a,"));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - TrimEntries を指定した場合、各エントリの前後の空白を除去して返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" a , b "));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 空白のみのソースに TrimEntries を指定した場合、空エントリを一つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("   "));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 同じ列挙を二回実行した場合、同じサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanRune_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b,c"));
            var separators = new[] { new Rune(',') };
            var enumerable = source.SplitAny(separators);

            // Act
            var first = ToStringArray(enumerable);
            var second = ToStringArray(enumerable);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        #endregion

        #region Utf8StringStringsSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, scoped in ReadOnlySpan<Utf8StringMemory> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 単一の区切り文字列が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXb"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 複数の区切り文字列を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXb--c"));
            var separators = new[] { ToUtf8StringMemory("XX"), ToUtf8StringMemory("--") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 区切り文字列が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - UTF-8 でマルチバイトにエンコードされる区切り文字列を指定した場合、正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_MultiByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a日b"));
            var separators = new[] { ToUtf8StringMemory("日") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 区切り文字列が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXXXb"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - ソースの先頭と末尾が区切り文字列の場合、両側に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_LeadingAndTrailingSeparators_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("XXaXX"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "a", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXXXb"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" a , , b "));
            var separators = new[] { ToUtf8StringMemory(",") };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - スライスしたメモリを指定した場合、スライス範囲のみを分割する (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_SlicedSource_ReturnsSubstringsWithinSliceOnly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("zzzaXXbzzz");
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(bytes, 3, 4));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空のメモリを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Array.Empty<byte>());
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - ソースが区切り文字列のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("XX"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 区切り文字列が空集合の場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_EmptySeparators_ThrowsArgumentException()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXb"));
            var separators = Array.Empty<Utf8StringMemory>();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => source.SplitAny(separators));
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空の区切り文字列が含まれる場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndReadOnlySpanUtf8StringMemory_EmptySeparatorElement_ThrowsArgumentException()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXb"));
            var separators = new[] { ToUtf8StringMemory(string.Empty) };

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => source.SplitAny(separators));
            Assert.Equal("separators", exception.ParamName);
        }

        #endregion

        #region Utf8StringSearchValuesSplitEnumerable SplitAny(in this Utf8StringMemory source, Utf8SearchValues separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数の区切り値を含む Utf8SearchValues を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXb--c"));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory("XX"), ToUtf8StringMemory("--") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 単一の区切り値しか含まない Utf8SearchValues を指定した場合、その位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 文字から構築した Utf8SearchValues を指定した場合、その位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_SeparatorBuiltFromChars_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b;c"));
            var separators = new Utf8SearchValues(',', ';');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - Rune から構築した Utf8SearchValues を指定した場合、その位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_SeparatorBuiltFromRunes_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b;c"));
            var separators = new Utf8SearchValues(new Rune[] { new Rune(','), new Rune(';') });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,,b"));
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(",a,,b,"));
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(" a ,   , b "));
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - マルチバイトの区切り値を指定した場合、正しくデコードされたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_MultiByteSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう"));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory("い") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "う" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - スライスしたメモリを指定した場合、スライス範囲のみを分割する (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_SlicedSource_ReturnsSubstringsWithinSliceOnly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("zzza,bzzz");
            var source = new Utf8StringMemory(new ReadOnlyMemory<byte>(bytes, 3, 3));
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 空のメモリを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_EmptySource_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Array.Empty<byte>());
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
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValues_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));
            var separators = new Utf8SearchValues(',');

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        #endregion

        #region SplitAny(in this Utf8StringMemory source, Utf8SearchValues separators - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数の区切り値を含む Utf8SearchValues を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValuesFromMultiSpan_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("aXXb--c"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory("XX"), ToUtf8StringMemory("--")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 単一の区切り値しか含まない Utf8SearchValues を指定した場合、その位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValuesFromMultiSpan_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - マルチバイトの区切り値を指定した場合、正しくデコードされたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndUtf8SearchValuesFromMultiSpan_MultiByteSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = new Utf8StringMemory(Encoding.UTF8.GetBytes("あいう"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory("い")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "う" }, result);
        }

        #endregion

        #region [Obsolete] Utf8StringCharsSplitAnyEnumerable SplitAny(this Utf8StringMemory source, string separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(string) - 廃止されたオーバーロードを呼び出した場合、NotSupportedException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndString_ObsoleteOverload_ThrowsNotSupportedException()
        {
            // Arrange
            Utf8StringMemory source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            dynamic separators = ",";

            // Act & Assert
            Assert.Throws<NotSupportedException>(() => Utf8StringMemoryExpansions.SplitAny(source, separators, StringSplitOptions.None));
        }

        /// <summary>
        /// SplitAny(string) - 廃止されたオーバーロードを StringSplitOptions を指定して呼び出した場合でも、NotSupportedException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMemoryAndStringWithOptions_ObsoleteOverload_ThrowsNotSupportedException()
        {
            // Arrange
            Utf8StringMemory source = new Utf8StringMemory(Encoding.UTF8.GetBytes("a,b"));
            dynamic separators = ",";

            // Act & Assert
            Assert.Throws<NotSupportedException>(() => Utf8StringMemoryExpansions.SplitAny(source, separators, StringSplitOptions.RemoveEmptyEntries));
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
