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

        /// <summary>
        /// 複数のセグメントで構成される<see cref="Utf8StringSequence"/>をバイト配列から生成する
        /// </summary>
        private static Utf8StringSequence CreateMultiSegmentSequence(params byte[][] values)
        {
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(values[0]));
            var last = first;
            for (var i = 1; i < values.Length; i++)
            {
                last = last.Append(new Utf8StringMemory(values[i]));
            }

            return new Utf8StringSequence(first, 0, last, last.Memory.Length);
        }

        #region Utf8StringSequenceByteSplitRefEnumerable Split(in this Utf8StringSequence source, byte separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - バイト区切り文字とStringSplitOptions.Noneを指定した場合、区切り文字で分割した部分文字列を順に返す
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - optionsを省略した場合、StringSplitOptions.Noneとして振る舞う
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)','))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// Split - UTF-8マルチバイト文字を含む内容をバイト区切り文字で分割した場合、マルチバイト文字を壊さず分割できる
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_MultibyteUtf8Content_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            var source = CreateSequence("あ,い,う");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, results);
        }

        /// <summary>
        /// Split - 区切り文字が存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// Split - 空のシーケンスを指定した場合、要素を返さない（string.Splitと異なり空文字列1件にはならない）（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var count = 0;
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - 区切り文字を含まない1バイトのシーケンスを指定した場合、その1バイトのみを返す（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_SingleByteSequenceWithoutSeparator_ReturnsSingleByteSubstring()
        {
            // Arrange
            var source = CreateSequence("a");

            // Act
            var results = new List<Utf8StringSequence>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add(part);
            }

            // Assert
            Assert.Single(results);
            Assert.Equal(1, results[0].Length);
        }

        /// <summary>
        /// Split - StringSplitOptions.RemoveEmptyEntriesを指定した場合、空の部分文字列が除外される
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparatorAndStringSplitOptions_RemoveEmptyEntries_ExcludesEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - 区切り文字のみで構成されたシーケンスをStringSplitOptions.Noneで分割した場合、空の部分文字列を返す（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_OnlySeparatorsAndNone_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence(",,,");

            // Act
            var count = 0;
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                Assert.Equal(0, part.Length);
                count++;
            }

            // Assert
            Assert.Equal(4, count);
        }

        /// <summary>
        /// Split - 区切り文字のみで構成されたシーケンスをRemoveEmptyEntriesで分割した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_OnlySeparatorsAndRemoveEmptyEntries_ReturnsNoSubstrings()
        {
            // Arrange
            var source = CreateSequence(",,,");

            // Act
            var count = 0;
            foreach (var part in source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
            {
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - 先頭と末尾が区切り文字でRemoveEmptyEntriesを指定した場合、空の部分文字列のみが除外される
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_LeadingAndTrailingSeparatorsWithRemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence(",a,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a" }, results);
        }

        /// <summary>
        /// Split - StringSplitOptions.TrimEntriesを指定した場合、各部分文字列の前後の空白が除去される
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparatorAndStringSplitOptions_TrimEntries_RemovesSurroundingWhitespace()
        {
            // Arrange
            var source = CreateSequence("  a , b  ");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.TrimEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]" }, results);
        }

        /// <summary>
        /// Split - TrimEntriesとRemoveEmptyEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , ,c ");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// Split - 複数セグメントにまたがるシーケンスをバイト区切り文字で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b,", "c");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - 区切り文字がセグメント境界に位置する場合も正しく分割できる（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_SeparatorAtSegmentBoundary_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", ",b");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[]", "[b]" }, results);
        }

        /// <summary>
        /// Split - 複数セグメントのシーケンスで区切り文字が末尾セグメントにのみ存在する場合、先頭セグメントの内容がまとまって返る
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_SeparatorOnlyInLastSegment_ReturnsLeadingSegmentsAsSingleSubstring()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a", "b", ",c");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "ab", "c" }, results);
        }

        /// <summary>
        /// Split - 複数セグメントのシーケンスでTrimEntriesを指定した場合、セグメント境界を跨いだ部分文字列も前後の空白が除去される
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_MultiSegmentSequenceWithTrimEntries_RemovesSurroundingWhitespace()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("  a ", " , b  ");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.TrimEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]" }, results);
        }

        /// <summary>
        /// Split - 区切り文字としてマルチバイト文字の一部のバイトを指定した場合、UTF-8の境界を無視してバイト単位で分割される
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_ByteInsideMultibyteCharacter_SplitsAtRawByteBoundary()
        {
            // Arrange
            var source = CreateSequence("あ");
            var separator = (byte)0x81;

            // Act
            var results = new List<Utf8StringSequence>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part);
            }

            // Assert
            Assert.Equal(2, results.Count);
            Assert.Equal(1, results[0].Length);
            Assert.Equal(1, results[1].Length);
        }

        /// <summary>
        /// Split - Resetを呼び出した場合、列挙を先頭からやり直す
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_Reset_RestartsEnumeration()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var enumerator = source.Split((byte)',', StringSplitOptions.None).GetEnumerator();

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
            Assert.Equal(firstPass, secondPass);
            Assert.Equal(new[] { "a", "b" }, secondPass);
        }

        /// <summary>
        /// Split - 列挙完了後にDisposeを呼び出しても例外が発生しない
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_DisposeAfterEnumeration_DoesNotThrow()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var enumerator = source.Split((byte)',', StringSplitOptions.None).GetEnumerator();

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

        #region Utf8StringSequenceCharSplitRefEnumerable Split(in this Utf8StringSequence source, char separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - 文字区切り文字とStringSplitOptions.Noneを指定した場合、区切り文字で分割した部分文字列を順に返す
        /// </summary>
        [Fact]
        public void Split_CharArraySeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - optionsを省略した場合、StringSplitOptions.Noneとして振る舞う
        /// </summary>
        [Fact]
        public void Split_CharSeparator_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(','))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// Split - マルチバイト文字を区切り文字に指定した場合、その文字のUTF-8表現で分割される
        /// </summary>
        [Fact]
        public void Split_CharSeparator_MultibyteCharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("あ,い,う");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split('い', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "あ,", ",う" }, results);
        }

        /// <summary>
        /// Split - 区切り文字が存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void Split_CharSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// Split - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_CharSeparator_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var count = 0;
            foreach (var part in source.Split(',', StringSplitOptions.None))
            {
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - StringSplitOptions.RemoveEmptyEntriesを指定した場合、空の部分文字列が除外される
        /// </summary>
        [Fact]
        public void Split_CharSeparatorAndStringSplitOptions_RemoveEmptyEntries_ExcludesEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - StringSplitOptions.TrimEntriesを指定した場合、各部分文字列の前後の空白が除去される
        /// </summary>
        [Fact]
        public void Split_CharSeparatorAndStringSplitOptions_TrimEntries_RemovesSurroundingWhitespace()
        {
            // Arrange
            var source = CreateSequence("  a , b  ");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(',', StringSplitOptions.TrimEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]" }, results);
        }

        /// <summary>
        /// Split - TrimEntriesとRemoveEmptyEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void Split_CharSeparator_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , ,c ");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// Split - マルチバイト文字の区切り文字がセグメント境界に位置する場合、セグメントを跨いで正しく分割できる
        /// </summary>
        [Fact]
        public void Split_CharSeparator_SeparatorSpanningSegmentBoundary_ReturnsSubstrings()
        {
            // Arrange
            // 'い' (E3 81 84) のUTF-8バイト列を意図的にセグメント境界で分断する
            var source = CreateMultiSegmentSequence(
                new byte[] { 0xE3, 0x81, 0x82, 0xE3, 0x81 },
                new byte[] { 0x84, 0x2C, 0xE3, 0x81, 0x86 });

            // Act
            var results = new List<string>();
            foreach (var part in source.Split('い', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "あ", ",う" }, results);
        }

        /// <summary>
        /// Split - 複数セグメントのシーケンスを文字区切り文字で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void Split_CharSeparator_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b,c");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(',', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - 単独サロゲートを区切り文字に指定した場合、EncoderFallbackExceptionが発生する
        /// </summary>
        [Fact]
        public void Split_CharSeparator_LoneSurrogateSeparator_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = CreateSequence("a😀b");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() =>
            {
                foreach (var part in source.Split('\uD83D', StringSplitOptions.None))
                {
                    _ = part;
                }
            });
        }

        /// <summary>
        /// Split - 単独サロゲートを指定した場合、Splitの呼び出し時ではなく列挙開始時にEncoderFallbackExceptionが発生する
        /// </summary>
        [Fact]
        public void Split_CharSeparator_LoneSurrogateSeparator_ThrowsOnEnumerationNotOnSplitCall()
        {
            // Arrange
            var source = CreateSequence("a😀b");
            Exception? splitCallException = null;
            Exception? enumerationException = null;

            // Act
            try
            {
                var enumerable = source.Split('\uD83D', StringSplitOptions.None);
                try
                {
                    foreach (var part in enumerable)
                    {
                        _ = part;
                    }
                }
                catch (Exception ex)
                {
                    enumerationException = ex;
                }
            }
            catch (Exception ex)
            {
                splitCallException = ex;
            }

            // Assert
            Assert.Null(splitCallException);
            Assert.IsType<EncoderFallbackException>(enumerationException);
        }

        /// <summary>
        /// Split - Resetを呼び出した場合、列挙を先頭からやり直す
        /// </summary>
        [Fact]
        public void Split_CharSeparator_Reset_RestartsEnumeration()
        {
            // Arrange
            var source = CreateSequence("a:b");
            var enumerator = source.Split(':', StringSplitOptions.None).GetEnumerator();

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

        #endregion

        #region Utf8StringSequenceRuneSplitRefEnumerable Split(in this Utf8StringSequence source, Rune separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - Rune区切り文字とStringSplitOptions.Noneを指定した場合、区切り文字で分割した部分文字列を順に返す
        /// </summary>
        [Fact]
        public void Split_RuneSeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - optionsを省略した場合、StringSplitOptions.Noneとして振る舞う
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(',')))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// Split - サロゲートペアで構成される文字をRune区切り文字に指定した場合、正しく分割できる
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_SurrogatePairSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a😀b");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(0x1F600), StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - マルチバイト文字をRune区切り文字に指定した場合、その文字のUTF-8表現で分割される
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_MultibyteCharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("あ,い,う");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune('い'), StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "あ,", ",う" }, results);
        }

        /// <summary>
        /// Split - 区切り文字が存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// Split - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var count = 0;
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.None))
            {
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - StringSplitOptions.RemoveEmptyEntriesを指定した場合、空の部分文字列が除外される
        /// </summary>
        [Fact]
        public void Split_RuneSeparatorAndStringSplitOptions_RemoveEmptyEntries_ExcludesEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - StringSplitOptions.TrimEntriesを指定した場合、各部分文字列の前後の空白が除去される
        /// </summary>
        [Fact]
        public void Split_RuneSeparatorAndStringSplitOptions_TrimEntries_RemovesSurroundingWhitespace()
        {
            // Arrange
            var source = CreateSequence("  a , b  ");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.TrimEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]" }, results);
        }

        /// <summary>
        /// Split - サロゲートペアの区切り文字がセグメント境界に位置する場合、セグメントを跨いで正しく分割できる
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_SurrogatePairSeparatorSpanningSegmentBoundary_ReturnsSubstrings()
        {
            // Arrange
            // U+1F600 (F0 9F 98 80) のUTF-8バイト列を意図的にセグメント境界で分断する
            var source = CreateMultiSegmentSequence(
                new byte[] { (byte)'a', 0xF0, 0x9F },
                new byte[] { 0x98, 0x80, (byte)'b' });

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(0x1F600), StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - 複数セグメントのシーケンスをRune区切り文字で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b,c");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - Resetを呼び出した場合、列挙を先頭からやり直す
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_Reset_RestartsEnumeration()
        {
            // Arrange
            var source = CreateSequence("a:b");
            var enumerator = source.Split(new Rune(':'), StringSplitOptions.None).GetEnumerator();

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
        /// Split - 列挙完了後にDisposeを呼び出しても例外が発生しない
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_DisposeAfterEnumeration_DoesNotThrow()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var enumerator = source.Split(new Rune(','), StringSplitOptions.None).GetEnumerator();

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

        #region Utf8StringSequenceStringSplitRefEnumerable Split(in this Utf8StringSequence source, Utf8StringSpan separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - 区切り文字列とStringSplitOptions.Noneを指定した場合、区切り文字列で分割した部分文字列を順に返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparatorAndStringSplitOptions_None_ValidInput_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a::b::c");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - optionsを省略した場合、StringSplitOptions.Noneとして振る舞う
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateSequence("a::b");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - マルチバイト文字の区切り文字列を指定した場合、そのUTF-8表現で分割される
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_MultibyteSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("あいうえお");
            Utf8StringSpan separator = "う"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "あい", "えお" }, results);
        }

        /// <summary>
        /// Split - 区切り文字列が存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("abc");
            Utf8StringSpan separator = ","u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// Split - 空のシーケンスを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_EmptySequence_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;
            Utf8StringSpan separator = ","u8;

            // Act
            var count = 0;
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - 空の区切り文字列を指定した場合、ArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_EmptySeparator_ThrowsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var exception = Record.Exception(() => source.Split(default(Utf8StringSpan), StringSplitOptions.None));

            // Assert
            var argumentException = Assert.IsType<ArgumentException>(exception);
            Assert.Equal("separator", argumentException.ParamName);
        }

        /// <summary>
        /// Split - 空の区切り文字列を指定した場合、列挙開始前（Splitの呼び出し時）にArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_EmptySeparator_ThrowsOnSplitCallBeforeEnumeration()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
            {
                foreach (var part in source.Split(default(Utf8StringSpan), StringSplitOptions.None))
                {
                    _ = part;
                }
            });
        }

        /// <summary>
        /// Split - StringSplitOptions.RemoveEmptyEntriesを指定した場合、空の部分文字列が除外される
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparatorAndStringSplitOptions_RemoveEmptyEntries_ExcludesEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a::::b::");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - 区切り文字列のみで構成されたシーケンスをStringSplitOptions.Noneで分割した場合、空の部分文字列を返す（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_OnlySeparatorsAndNone_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("::::");
            Utf8StringSpan separator = "::"u8;

            // Act
            var count = 0;
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                Assert.Equal(0, part.Length);
                count++;
            }

            // Assert
            Assert.Equal(3, count);
        }

        /// <summary>
        /// Split - シーケンスと同一の区切り文字列を指定した場合、空の部分文字列が2件返る（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SeparatorEqualToSource_ReturnsTwoEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a");
            Utf8StringSpan separator = "a"u8;

            // Act
            var count = 0;
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                Assert.Equal(0, part.Length);
                count++;
            }

            // Assert
            Assert.Equal(2, count);
        }

        /// <summary>
        /// Split - 区切り文字列がシーケンスより長い場合、シーケンス全体を1要素として返す（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SeparatorLongerThanSequence_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateSequence("ab");
            Utf8StringSpan separator = "abcdef"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("ab", results[0]);
        }

        /// <summary>
        /// Split - StringSplitOptions.TrimEntriesを指定した場合、各部分文字列の前後の空白が除去される
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparatorAndStringSplitOptions_TrimEntries_RemovesSurroundingWhitespace()
        {
            // Arrange
            var source = CreateSequence("  a :: b  ");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.TrimEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]" }, results);
        }

        /// <summary>
        /// Split - 複数セグメントのシーケンスを区切り文字列で分割した場合、セグメント境界を跨いで分割できる
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_MultiSegmentSequence_ReturnsSubstringsAcrossSegments()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a::", "b::", "c");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// Split - 複数文字の区切り文字列がセグメント境界に位置する場合、セグメントを跨いで正しく分割できる（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SeparatorSpanningSegmentBoundary_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a:", ":b");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// Split - Resetを呼び出した場合、列挙を先頭からやり直す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_Reset_RestartsEnumeration()
        {
            // Arrange
            var source = CreateSequence("a::b");
            Utf8StringSpan separator = "::"u8;
            var enumerator = source.Split(separator, StringSplitOptions.None).GetEnumerator();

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
        /// Split - 列挙完了後にDisposeを呼び出しても例外が発生しない
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_DisposeAfterEnumeration_DoesNotThrow()
        {
            // Arrange
            var source = CreateSequence("a::b");
            Utf8StringSpan separator = "::"u8;
            var enumerator = source.Split(separator, StringSplitOptions.None).GetEnumerator();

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
    }
}
