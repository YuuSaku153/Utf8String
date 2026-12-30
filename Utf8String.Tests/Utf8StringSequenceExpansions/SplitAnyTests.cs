// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Reflection;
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
        /// <summary>
        /// テスト用の<see cref="Utf8StringSequence"/>を文字列から生成する
        /// </summary>
        private static Utf8StringSequence CreateSequence(string value) => new(Encoding.UTF8.GetBytes(value));

        /// <summary>
        /// 複数のセグメントで構成される<see cref="Utf8StringSequence"/>を文字列配列から生成する
        /// </summary>
        private static Utf8StringSequence CreateMultiSegmentSequence(params string[] values)
        {
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(Encoding.UTF8.GetBytes(values[0])));
            var last = first;
            for (var i = 1; i < values.Length; i++)
            {
                last = last.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes(values[i])));
            }

            return new Utf8StringSequence(first, 0, last, last.Memory.Length);
        }

        #region Utf8StringSequenceBytesSplitAnyRefEnumerable SplitAny(in this Utf8StringSequence source, ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny - 複数のバイト区切り文字とStringSplitOptions.Noneを指定した場合、いずれかの区切り文字で分割する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByteAndStringSplitOptions_None_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b;c");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 区切り文字が1つの場合、バイト指定のSplitと同じ結果になる
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_SingleSeparator_BehavesLikeByteSplit()
        {
            // Arrange
            var source = CreateSequence("a,b,c");
            var separators = new byte[] { (byte)',' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 区切り文字が複数あり混在する場合、出現順に全て分割される
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_SeparatorsInterleavedInSource_SplitsAtEveryMatch()
        {
            // Arrange
            var source = CreateSequence("a,b;c,d");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c", "d" }, results);
        }

        /// <summary>
        /// SplitAny - いずれの区切り文字も存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_NoSeparatorFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// SplitAny - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;
            var separators = new byte[] { (byte)',' };

            // Act
            var count = 0;
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// SplitAny - 区切り文字のみのシーケンスを指定した場合、空の部分文字列を返す（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_OnlySeparators_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence(",;,");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[]", "[]", "[]" }, results);
        }

        /// <summary>
        /// SplitAny - RemoveEmptyEntriesを指定した場合、空の部分文字列を除外する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_RemoveEmptyEntries_ExcludesEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b");
            var separators = new byte[] { (byte)',' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitAny - TrimEntriesとRemoveEmptyEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , ;c ");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// SplitAny - マルチバイト文字の内部バイトを区切り文字に指定した場合、UTF-8の文字境界を考慮せずに分割される
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_ByteInsideMultibyteSequence_SplitsWithoutUtf8BoundaryAwareness()
        {
            // Arrange
            // 「あ」は E3 81 82 のため、0x81 は文字内部の継続バイトである
            var source = CreateSequence("あ");
            var separators = new byte[] { (byte)0x81 };

            // Act
            var results = new List<Utf8StringSequence>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part);
            }

            // Assert
            Assert.Equal(2, results.Count);
            Assert.Equal(1, results[0].Length);
            Assert.Equal(1, results[1].Length);
        }

        /// <summary>
        /// SplitAny - 複数セグメントのシーケンスをバイト区切り文字集合で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b;", "c");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 区切り文字のみで構成された複数セグメントのシーケンスを指定した場合、空の部分文字列を返す（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_MultiSegmentSequenceOfOnlySeparators_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence(",", ",,");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[]", "[]", "[]" }, results);
        }

        /// <summary>
        /// SplitAny - 空の区切り文字集合を指定した場合、ArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_EmptySeparators_ThrowsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Record.Exception(() => source.SplitAny(ReadOnlySpan<byte>.Empty, StringSplitOptions.None));

            // Assert
            var argumentException = Assert.IsType<ArgumentException>(exception);
            Assert.Equal("separators", argumentException.ParamName);
        }

        /// <summary>
        /// SplitAny - 空の区切り文字集合を指定した場合、列挙開始前（SplitAnyの呼び出し時）にArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_EmptySeparators_ThrowsOnSplitAnyCallBeforeEnumeration()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
            {
                foreach (var part in source.SplitAny(ReadOnlySpan<byte>.Empty, StringSplitOptions.None))
                {
                    _ = part;
                }
            });
        }

        /// <summary>
        /// SplitAny - Resetを呼び出した場合、列挙を先頭からやり直す
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_Reset_RestartsEnumeration()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var separators = new byte[] { (byte)',' };
            var enumerator = source.SplitAny(separators, StringSplitOptions.None).GetEnumerator();

            // Act
            var firstPass = new List<string>();
            while (enumerator.MoveNext())
            {
                firstPass.Add(enumerator.Current.ToString());
            }

            enumerator.Reset();

            var secondPass = new List<string>();
            while (enumerator.MoveNext())
            {
                secondPass.Add(enumerator.Current.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, secondPass);
        }

        /// <summary>
        /// SplitAny - 列挙完了後にDisposeを呼び出しても例外が発生しない
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanByte_DisposeAfterEnumeration_DoesNotThrow()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var separators = new byte[] { (byte)',' };
            var enumerator = source.SplitAny(separators, StringSplitOptions.None).GetEnumerator();

            // Act
            Exception? caught = null;
            try
            {
                while (enumerator.MoveNext())
                {
                }

                enumerator.Dispose();
            }
            catch (Exception ex)
            {
                caught = ex;
            }

            // Assert
            Assert.Null(caught);
        }

        #endregion

        #region Utf8StringSequenceCharsSplitAnyRefEnumerable SplitAny(in this Utf8StringSequence source, ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny - 複数の文字区切り文字とStringSplitOptions.Noneを指定した場合、いずれかの区切り文字で分割する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanCharAndStringSplitOptions_None_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b;c");
            var separators = new[] { ',', ';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - マルチバイト文字を区切り文字に含めた場合、そのUTF-8バイト列の位置でも分割される
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanChar_MultibyteCharacterSeparator_SplitsOnEncodedBytes()
        {
            // Arrange
            var source = CreateSequence("あ,い;う");
            var separators = new[] { ',', 'い' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[あ]", "[]", "[;う]" }, results);
        }

        /// <summary>
        /// SplitAny - いずれの区切り文字も存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanChar_NoSeparatorFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");
            var separators = new[] { ',', ';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// SplitAny - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanChar_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;
            var separators = new[] { ',', ';' };

            // Act
            var count = 0;
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// SplitAny - TrimEntriesとRemoveEmptyEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanChar_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , ;c ");
            var separators = new[] { ',', ';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// SplitAny - 複数セグメントのシーケンスを文字区切り文字集合で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanChar_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b;", "c");
            var separators = new[] { ',', ';' };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 空の区切り文字集合を指定した場合、ArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanChar_EmptySeparators_ThrowsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Record.Exception(() => source.SplitAny(ReadOnlySpan<char>.Empty, StringSplitOptions.None));

            // Assert
            var argumentException = Assert.IsType<ArgumentException>(exception);
            Assert.Equal("separators", argumentException.ParamName);
        }

        /// <summary>
        /// SplitAny - UTF-8へエンコードできない単独サロゲートを区切り文字に含めた場合、EncoderFallbackExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanChar_LoneSurrogateSeparator_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = CreateSequence("a😀b");
            var separators = new[] { ',', '\uD83D' };

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() =>
            {
                foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
                {
                    _ = part;
                }
            });
        }

        #endregion

        #region Utf8StringSequenceRunesSplitAnyRefEnumerable SplitAny(in this Utf8StringSequence source, ReadOnlySpan<Rune> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny - 複数のRune区切り文字とStringSplitOptions.Noneを指定した場合、いずれかの区切り文字で分割する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRuneAndStringSplitOptions_None_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b;c");
            var separators = new[] { new Rune(','), new Rune(';') };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - マルチバイト文字と4バイトの絵文字を区切り文字に指定した場合、正しく分割される
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRune_MultibyteAndFourByteRuneSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a😀b,c");
            var separators = new[] { new Rune(0x1F600), new Rune(',') };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]", "[c]" }, results);
        }

        /// <summary>
        /// SplitAny - マルチバイト文字のRuneを区切り文字に指定した場合、そのUTF-8バイト列の位置で分割される
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRune_MultibyteRuneSeparator_SplitsOnEncodedBytes()
        {
            // Arrange
            var source = CreateSequence("あ,い;う");
            var separators = new[] { new Rune(','), new Rune('い') };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "あ", "", ";う" }, results);
        }

        /// <summary>
        /// SplitAny - いずれの区切り文字も存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRune_NoSeparatorFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");
            var separators = new[] { new Rune(','), new Rune(';') };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// SplitAny - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRune_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;
            var separators = new[] { new Rune(',') };

            // Act
            var count = 0;
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// SplitAny - RemoveEmptyEntriesとTrimEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRune_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , ;c ");
            var separators = new[] { new Rune(','), new Rune(';') };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// SplitAny - 複数セグメントのシーケンスをRune区切り文字集合で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRune_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b;", "c");
            var separators = new[] { new Rune(','), new Rune(';') };

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 空の区切り文字集合を指定した場合、ArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_ReadOnlySpanRune_EmptySeparators_ThrowsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Record.Exception(() => source.SplitAny(ReadOnlySpan<Rune>.Empty, StringSplitOptions.None));

            // Assert
            var argumentException = Assert.IsType<ArgumentException>(exception);
            Assert.Equal("separators", argumentException.ParamName);
        }

        #endregion

        #region Utf8StringSequenceStringsSplitAnyRefEnumerable SplitAny(in this Utf8StringSequence source, in Utf8StringMultiSpan separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny - 複数の区切り文字列とStringSplitOptions.Noneを指定した場合、いずれかの区切り文字列で分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpanAndStringSplitOptions_None_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b::c");
            Utf8StringMultiSpan separators = new(","u8, "::"u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 同じ位置で複数の区切り文字列が一致する場合、先に列挙された区切り文字列が優先される
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_SeparatorsMatchingSamePosition_FirstListedSeparatorWins()
        {
            // Arrange
            // "::" を ":" より先に指定することで "a::b:c" が "a|b|c" になる
            var source = CreateSequence("a::b:c");
            Utf8StringMultiSpan separators = new("::"u8, ":"u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 区切り文字列が1つの場合、Utf8StringSpan指定のSplitと同じ結果になる
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_SingleSeparator_BehavesLikeStringSplit()
        {
            // Arrange
            var source = CreateSequence("a::b::c");
            Utf8StringMultiSpan separators = new("::"u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - いずれの区切り文字列も存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_NoSeparatorFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("a,b,c");
            Utf8StringMultiSpan separators = new("::"u8, "--"u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("a,b,c", results[0]);
        }

        /// <summary>
        /// SplitAny - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;
            Utf8StringMultiSpan separators = new(","u8);

            // Act
            var count = 0;
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// SplitAny - RemoveEmptyEntriesを指定した場合、空の部分文字列を除外する（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_RemoveEmptyEntries_ExcludesEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,,b::c");
            Utf8StringMultiSpan separators = new(","u8, "::"u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]", "[c]" }, results);
        }

        /// <summary>
        /// SplitAny - TrimEntriesとRemoveEmptyEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , :: c ");
            Utf8StringMultiSpan separators = new(","u8, "::"u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// SplitAny - 区切り文字列の数が上限16の場合でも分割できる（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_MaximumSixteenSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a-b_c.d");
            Utf8StringMultiSpan separators = new("-"u8, "_"u8, "."u8, ","u8, ";"u8, ":"u8, "!"u8, "?"u8, "@"u8, "#"u8, "$"u8, "%"u8, "^"u8, "&"u8, "*"u8, "+"u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c", "d" }, results);
        }

        /// <summary>
        /// SplitAny - 複数セグメントのシーケンスを区切り文字列集合で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a:", ":b", ",c");
            Utf8StringMultiSpan separators = new("::"u8, ","u8);

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 区切り文字列が空（Lengthが0）の場合、ArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_EmptySeparators_ThrowsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Record.Exception(() => source.SplitAny(default(Utf8StringMultiSpan), StringSplitOptions.None));

            // Assert
            var argumentException = Assert.IsType<ArgumentException>(exception);
            Assert.Equal("separators", argumentException.ParamName);
        }

        /// <summary>
        /// SplitAny - 空の区切り文字列を含むUtf8StringMultiSpanは構築時にArgumentOutOfRangeExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8StringMultiSpan_EmptySeparatorEntry_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Utf8StringMultiSpan separators = new(","u8, default(Utf8StringSpan));
                foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
                {
                    _ = part;
                }
            });
        }

        #endregion

        #region Utf8StringSequenceSearchValuesSplitRefEnumerable SplitAny(in this Utf8StringSequence source, Utf8SearchValues separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny - Utf8SearchValuesとStringSplitOptions.Noneを指定した場合、いずれかの検索値で分割する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8SearchValuesAndStringSplitOptions_None_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b::c");
            var separators = new Utf8SearchValues(new Utf8StringMemory(","u8.ToArray()), new Utf8StringMemory("::"u8.ToArray()));

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 検索値が1つの場合、その検索値のみで分割される
        /// </summary>
        [Fact]
        public void SplitAny_Utf8SearchValues_SingleSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");
            var separators = new Utf8SearchValues(new Utf8StringMemory(","u8.ToArray()));

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - いずれの検索値も存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void SplitAny_Utf8SearchValues_NoSeparatorFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");
            var separators = new Utf8SearchValues(new Utf8StringMemory(","u8.ToArray()));

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// SplitAny - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void SplitAny_Utf8SearchValues_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;
            var separators = new Utf8SearchValues(new Utf8StringMemory(","u8.ToArray()));

            // Act
            var count = 0;
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// SplitAny - RemoveEmptyEntriesとTrimEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8SearchValues_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a ,,:: c ");
            var separators = new Utf8SearchValues(new Utf8StringMemory(","u8.ToArray()), new Utf8StringMemory("::"u8.ToArray()));

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// SplitAny - 複数セグメントのシーケンスをUtf8SearchValuesで分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void SplitAny_Utf8SearchValues_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b::", "c");
            var separators = new Utf8SearchValues(new Utf8StringMemory(","u8.ToArray()), new Utf8StringMemory("::"u8.ToArray()));

            // Act
            var results = new List<string>();
            foreach (var part in source.SplitAny(separators, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAny - 空の検索値集合はUtf8SearchValuesの構築時にArgumentOutOfRangeExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_Utf8SearchValues_EmptySeparators_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<Utf8StringMemory>()));
        }

        #endregion

        #region [Obsolete] Utf8StringSequenceCharsSplitAnyRefEnumerable SplitAny(this Utf8StringSequence source, string separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAny - 廃止されたstringオーバーロードを呼び出すとNotSupportedExceptionが発生する
        /// </summary>
        [Fact]
        public void SplitAny_StringSeparators_ObsoleteOverload_ThrowsNotSupportedException()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var method = typeof(Utf8StringSequenceExpansions).GetMethod("SplitAny", [typeof(Utf8StringSequence), typeof(string), typeof(StringSplitOptions)]);
            Assert.NotNull(method);

            // Act
            var exception = Record.Exception(() => method!.Invoke(null, [source, ",", StringSplitOptions.None]));

            // Assert
            if (exception is TargetInvocationException invocationException)
            {
                exception = invocationException.InnerException;
            }

            Assert.IsType<NotSupportedException>(exception);
        }

        /// <summary>
        /// SplitAny - 廃止されたstringオーバーロードはエラーレベルのObsolete属性が付与されているため、直接呼び出せない
        /// </summary>
        [Fact]
        public void SplitAny_StringSeparators_ObsoleteOverload_IsMarkedAsError()
        {
            // Arrange
            var method = typeof(Utf8StringSequenceExpansions).GetMethod("SplitAny", [typeof(Utf8StringSequence), typeof(string), typeof(StringSplitOptions)]);
            Assert.NotNull(method);

            // Act
            var attribute = method!.GetCustomAttribute<ObsoleteAttribute>();

            // Assert
            Assert.NotNull(attribute);
            Assert.True(attribute!.IsError);
        }

        #endregion
    }
}
