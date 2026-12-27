// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.SplitAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_SplitAnyTests
    {
        #region Utf8StringBytesSplitAnyEnumerable SplitAny(in this Utf8StringSequence source, ReadOnlyMemory<byte> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 単一の区切りバイトが存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b;c"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_LeadingSeparator_ReturnsLeadingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_TrailingSeparator_ReturnsTrailingEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b,"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_TrimEntriesWithWhitespaceAroundEntries_ReturnsTrimmedEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a , b "));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" , a "));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_MultiByteUtf8Content_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("あ,い,う"));
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 複数セグメントからなるシーケンスを区切った場合、セグメント境界を跨いで正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ab,")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cd,")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ef")));
            var source = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var separators = new byte[] { (byte)',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "ab", "cd", "ef" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlyMemory&lt;byte&gt;) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_EmptySeparators_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_SourceIsSeparatorOnlyWithRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",,"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_WhitespaceOnlySourceWithTrimEntries_ReturnsSingleEmptyEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("   "));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_WhitespaceOnlySourceWithTrimEntriesAndRemoveEmptyEntries_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("   "));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_SingleByteSourceWithoutSeparator_ReturnsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(new byte[] { (byte)'a' });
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_SeparatorBeforeAndAfterSingleCharacter_ReturnsEmptyEntriesOnBothSides()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlyMemoryByte_EnumerateTwice_ReturnsSameSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b,c"));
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

        #region Utf8StringCharsSplitAnyEnumerable SplitAny(in this Utf8StringSequence source, scoped in ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 単一の区切り文字が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b;c"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_MultiByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aあb"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_FullWidthSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a，b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,,b,"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a , , b "));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_WhiteSpaceSeparator_ReturnsWords()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a b"));
            var separators = new[] { ' ' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 複数セグメントからなるシーケンスを区切った場合、セグメント境界を跨いで正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ab,")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cd,")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ef")));
            var source = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var separators = new[] { ',' };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "ab", "cd", "ef" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;char&gt;) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_EmptySeparators_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanChar_UnpairedSurrogateSeparator_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
            var separators = new[] { '\uD800' };

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => source.SplitAny(separators));
        }

        #endregion

        #region Utf8StringRunesSplitAnyEnumerable SplitAny(in this Utf8StringSequence source, scoped in ReadOnlySpan<Rune> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 単一の区切り Rune が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b;c"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_ThreeByteSeparatorRune_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aあb"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_NonBmpSeparatorRune_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a\U0001F600b\U0001F600c"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a ,   , b "));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 複数セグメントからなるシーケンスを区切った場合、セグメント境界を跨いで正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ab,")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cd,")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ef")));
            var source = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "ab", "cd", "ef" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Rune&gt;) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_EmptySeparators_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanRune_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));
            var separators = new[] { new Rune(',') };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        #endregion

        #region Utf8StringStringsSplitAnyEnumerable SplitAny(in this Utf8StringSequence source, scoped in ReadOnlySpan<Utf8StringMemory> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 単一の区切り文字列が存在する場合、区切られたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXbXXc"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 複数の区切り文字列を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXb--c"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_MultiByteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a日b日c"));
            var separators = new[] { ToUtf8StringMemory("日") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 区切り文字列が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXXXb"));
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXXXb"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a , , b "));
            var separators = new[] { ToUtf8StringMemory(",") };

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 複数セグメントからなるシーケンスを区切った場合、セグメント境界を跨いで正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ab,")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cd,")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ef")));
            var source = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var separators = new[] { ToUtf8StringMemory(",") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "ab", "cd", "ef" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 区切り文字列がセグメント境界を跨いで存在する場合、正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_SeparatorSpanningSegmentBoundary_ReturnsSubstrings()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("abX")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("Xcd")));
            var source = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var separators = new[] { ToUtf8StringMemory("XX") };

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "ab", "cd" }, result);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("XX"));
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
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_EmptySeparators_ThrowsArgumentException()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
            var separators = Array.Empty<Utf8StringMemory>();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => source.SplitAny(separators));

            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAny(ReadOnlySpan&lt;Utf8StringMemory&gt;) - 区切り文字列の中に空の要素が含まれる場合、ArgumentException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndReadOnlySpanUtf8StringMemory_EmptySeparatorElement_ThrowsArgumentException()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
            var separators = new[] { ToUtf8StringMemory(","), new Utf8StringMemory(Array.Empty<byte>()) };

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => source.SplitAny(separators));

            Assert.Equal("separators", exception.ParamName);
        }

        #endregion

        #region Utf8StringSearchValuesSplitEnumerable SplitAny(in this Utf8StringSequence source, Utf8SearchValues separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数の区切り値を含む Utf8SearchValues を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXb--c"));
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
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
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
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_SeparatorBuiltFromChars_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b;c"));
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
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_SeparatorBuiltFromRunes_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b;c"));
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
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,,b,"));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a ,   , b "));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - マルチバイト UTF-8 内容を含むソースを区切った場合、正しくデコードされたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_MultiByteSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a日b日c"));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory("日") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数セグメントからなるシーケンスを区切った場合、セグメント境界を跨いで正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ab,")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cd,")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ef")));
            var source = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "ab", "cd", "ef" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - ソースが区切り値のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValues_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));
            var separators = new Utf8SearchValues(new[] { ToUtf8StringMemory(",") });

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        #endregion

        #region SplitAny(in this Utf8StringSequence source, Utf8SearchValues separators - Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数の区切り値を含む Utf8SearchValues を指定した場合、いずれにも一致する位置で区切る
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_MultipleSeparatorsPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("aXXb--c"));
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
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_SingleSeparatorPresent_ReturnsSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値が一つも存在しない場合、ソース全体を単一エントリとして返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 区切り値が連続する場合、間に空エントリを返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_ConsecutiveSeparators_ReturnsEmptyEntryBetween()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,,b"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - RemoveEmptyEntries を指定した場合、空エントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_RemoveEmptyEntriesWithConsecutiveSeparators_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(",a,,b,"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - TrimEntries と RemoveEmptyEntries を同時に指定した場合、空白のみのエントリを除いて返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntry_ReturnsNonEmptyEntriesOnly()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(" a ,   , b "));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - マルチバイト UTF-8 内容を含むソースを区切った場合、正しくデコードされたサブ文字列を返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_MultiByteSeparator_ReturnsCorrectlyDecodedSubstrings()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a日b日c"));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory("日")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 複数セグメントからなるシーケンスを区切った場合、セグメント境界を跨いで正しく分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_MultiSegmentSequence_ReturnsSubstrings()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes("ab,")));
            var segment2 = segment1.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("cd,")));
            var segment3 = segment2.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("ef")));
            var source = new Utf8StringSequence(segment1, 0, segment3, segment3.Memory.Length);
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "ab", "cd", "ef" }, result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - 空のシーケンスを指定した場合、何も生成しない (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_EmptySequence_ReturnsNoEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Array.Empty<byte>());
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// SplitAny(Utf8SearchValues) - ソースが区切り値のみの場合、空エントリを二つ返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndUtf8SearchValuesFromMultiSpan_SourceIsSeparatorOnly_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes(","));
            var separators = new Utf8SearchValues(new Utf8StringMultiSpan(ToUtf8StringMemory(",")));

            // Act
            var result = ToStringArray(source.SplitAny(separators));

            // Assert
            Assert.Equal(new[] { "", "" }, result);
        }

        #endregion

        #region [Obsolete] Utf8StringCharsSplitAnyEnumerable SplitAny(this Utf8StringSequence source, string separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny(string) - 廃止されたオーバーロードを呼び出した場合、NotSupportedException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndString_ObsoleteOverload_ThrowsNotSupportedException()
        {
            // Arrange
            Utf8StringSequence source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
            dynamic separators = ",";

            // Act & Assert
            Assert.Throws<NotSupportedException>(() => Utf8StringSequenceExpansions.SplitAny(source, separators, StringSplitOptions.None));
        }

        /// <summary>
        /// SplitAny(string) - 廃止されたオーバーロードを StringSplitOptions を指定して呼び出した場合でも、NotSupportedException がスローされる (異常系)
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringSequenceAndStringWithOptions_ObsoleteOverload_ThrowsNotSupportedException()
        {
            // Arrange
            Utf8StringSequence source = new Utf8StringSequence(Encoding.UTF8.GetBytes("a,b"));
            dynamic separators = ",";

            // Act & Assert
            Assert.Throws<NotSupportedException>(() => Utf8StringSequenceExpansions.SplitAny(source, separators, StringSplitOptions.RemoveEmptyEntries));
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
