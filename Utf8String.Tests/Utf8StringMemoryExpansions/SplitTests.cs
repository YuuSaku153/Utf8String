// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.Split メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_SplitTests
    {
        /// <summary>
        /// テスト用の<see cref="Utf8StringMemory"/>を文字列から生成する
        /// </summary>
        private static Utf8StringMemory CreateMemory(string value) => new(Encoding.UTF8.GetBytes(value));

        #region Utf8StringMemoryByteSplitRefEnumerable Split(in this Utf8StringMemory source, byte separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - バイト区切り文字とStringSplitOptions.Noneを指定した場合、区切り文字で分割した部分文字列を順に返す
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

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
            var source = CreateMemory("a,,b");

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
            var source = CreateMemory("あ,い,う");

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
            var source = CreateMemory("abc");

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
        /// Split - 区切り文字を含まない1バイトのソースを指定した場合、その1バイトのみを返す（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_SingleByteSourceWithoutSeparator_ReturnsSingleByteSubstring()
        {
            // Arrange
            var source = CreateMemory("a");

            // Act
            var results = new List<Utf8StringMemory>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add(part);
            }

            // Assert
            Assert.Single(results);
            Assert.Equal(1, results[0].Length);
        }

        /// <summary>
        /// Split - 空のソースを指定した場合、要素を返さない（string.Splitと異なり空文字列1件にはならない）（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_EmptySource_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringMemory.Empty;

            // Act
            var count = 0;
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - 区切り文字のみのソースを指定した場合、空の部分文字列を（区切り文字数+1）件返す（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_OnlySeparators_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory(",,,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[]", "[]", "[]" }, results);
        }

        /// <summary>
        /// Split - 先頭と末尾が区切り文字の場合、空の部分文字列が先頭と末尾に追加される（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_LeadingAndTrailingSeparators_ReturnsEmptyEdgeSubstrings()
        {
            // Arrange
            var source = CreateMemory(",a,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split((byte)',', StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[a]", "[]" }, results);
        }

        /// <summary>
        /// Split - StringSplitOptions.RemoveEmptyEntriesを指定した場合、空の部分文字列を除外する
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_RemoveEmptyEntries_ExcludesEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory("a,,b");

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
        /// Split - RemoveEmptyEntriesを指定し区切り文字のみのソースの場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_RemoveEmptyEntriesWithOnlySeparators_ReturnsNoSubstrings()
        {
            // Arrange
            var source = CreateMemory(",,,");

            // Act
            var count = 0;
            foreach (var part in source.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - StringSplitOptions.TrimEntriesを指定した場合、各部分文字列の前後の空白を除去する
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_TrimEntries_TrimsWhitespaceFromEachSubstring()
        {
            // Arrange
            var source = CreateMemory("  a , b  ");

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
        /// Split - TrimEntriesとRemoveEmptyEntriesを同時に指定した場合、空白のみだった部分文字列も除外される
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateMemory(" a , ,c ");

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
        /// Split - TrimEntriesとRemoveEmptyEntriesを指定し、全ての項目が空白のみだった場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_TrimEntriesAndRemoveEmptyEntriesWithWhitespaceOnlyEntries_ReturnsNoSubstrings()
        {
            // Arrange
            var source = CreateMemory(" , , ");

            // Act
            var count = 0;
            foreach (var part in source.Split((byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - マルチバイト文字の内部バイトを区切り文字に指定した場合、UTF-8の文字境界を考慮せずに分割される
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_ByteInsideMultibyteSequence_SplitsWithoutUtf8BoundaryAwareness()
        {
            // Arrange
            // 「あ」は E3 81 82 のため、0x81 は文字内部の継続バイトである
            var source = CreateMemory("あ");

            // Act
            var results = new List<Utf8StringMemory>();
            foreach (var part in source.Split((byte)0x81, StringSplitOptions.None))
            {
                results.Add(part);
            }

            // Assert
            Assert.Equal(2, results.Count);
            Assert.Equal(1, results[0].Length);
            Assert.Equal(1, results[1].Length);
        }

        /// <summary>
        /// Split - Resetを呼び出した後、再度先頭から列挙できる
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_ResetAfterEnumeration_RestartsFromFirstSubstring()
        {
            // Arrange
            var source = CreateMemory("a,b");
            using var enumerator = source.Split((byte)',', StringSplitOptions.None).GetEnumerator();

            // Act
            enumerator.MoveNext();
            var first = enumerator.Current.ToString();
            enumerator.Reset();
            enumerator.MoveNext();
            var afterReset = enumerator.Current.ToString();

            // Assert
            Assert.Equal("a", first);
            Assert.Equal(first, afterReset);
        }

        /// <summary>
        /// Split - 列挙完了後にDisposeを呼び出しても例外が発生しない
        /// </summary>
        [Fact]
        public void Split_ByteArraySeparator_DisposeAfterEnumeration_DoesNotThrow()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

            // Act
            var exception = Record.Exception(() =>
            {
                var enumerator = source.Split((byte)',', StringSplitOptions.None).GetEnumerator();
                while (enumerator.MoveNext())
                {
                }

                enumerator.Dispose();
            });

            // Assert
            Assert.Null(exception);
        }

        #endregion

        #region Utf8StringMemoryCharSplitRefEnumerable Split(in this Utf8StringMemory source, char separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - 文字区切り文字とStringSplitOptions.Noneを指定した場合、UTF-8エンコードしたバイト列を区切りとして分割する
        /// </summary>
        [Fact]
        public void Split_CharSeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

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
        /// Split - マルチバイト文字を区切り文字に指定した場合、そのUTF-8バイト列の位置で分割される
        /// </summary>
        [Fact]
        public void Split_CharSeparator_MultibyteCharacterSeparator_SplitsOnEncodedBytes()
        {
            // Arrange
            var source = CreateMemory("あ,い,う");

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
        /// Split - 文字区切り文字が存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void Split_CharSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateMemory("abc");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split('-', StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("abc", results[0]);
        }

        /// <summary>
        /// Split - 空のソースを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_CharSeparator_EmptySource_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringMemory.Empty;

            // Act
            var count = 0;
            foreach (var part in source.Split(',', StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - 区切り文字のみのソースを指定した場合、空の部分文字列を返す（境界値）
        /// </summary>
        [Fact]
        public void Split_CharSeparator_OnlySeparators_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory(",,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(',', StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[]", "[]" }, results);
        }

        /// <summary>
        /// Split - TrimEntriesとRemoveEmptyEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void Split_CharSeparator_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateMemory(" a ,, c ");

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
        /// Split - UTF-8へエンコードできない単独サロゲートを区切り文字に指定した場合、EncoderFallbackExceptionが発生する
        /// </summary>
        [Fact]
        public void Split_CharSeparator_LoneSurrogateSeparator_ThrowsEncoderFallbackException()
        {
            // Arrange
            var source = CreateMemory("a😀b");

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
            var source = CreateMemory("a😀b");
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

        #endregion

        #region Utf8StringMemoryRuneSplitRefEnumerable Split(in this Utf8StringMemory source, Rune separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - Rune区切り文字とStringSplitOptions.Noneを指定した場合、区切り文字で分割した部分文字列を順に返す
        /// </summary>
        [Fact]
        public void Split_RuneSeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a,b,c");
            var separator = new Rune(',');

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
        /// Split - マルチバイト文字のRuneを区切り文字に指定した場合、そのUTF-8バイト列の位置で分割される
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_MultibyteRuneSeparator_SplitsOnEncodedBytes()
        {
            // Arrange
            var source = CreateMemory("あ,い,う");
            var separator = new Rune('い');

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Equal(new[] { "あ,", ",う" }, results);
        }

        /// <summary>
        /// Split - 4バイトのRune（絵文字）を区切り文字に指定した場合、正しく分割される
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_FourByteRuneSeparator_SplitsEmojiSeparatedText()
        {
            // Arrange
            var source = CreateMemory("a😀b");
            var separator = new Rune(0x1F600);

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[b]" }, results);
        }

        /// <summary>
        /// Split - Rune区切り文字が存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateMemory("abc");
            var separator = new Rune('-');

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
        /// Split - 空のソースを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_EmptySource_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringMemory.Empty;

            // Act
            var count = 0;
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - 区切り文字のみのソースを指定した場合、空の部分文字列を返す（境界値）
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_OnlySeparators_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory(",,,");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[]", "[]", "[]" }, results);
        }

        /// <summary>
        /// Split - TrimEntriesとRemoveEmptyEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateMemory(" a ,, c ");

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(new Rune(','), StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// Split - 有効なRune（U+10FFFF）を区切り文字に指定した場合、エンコード例外は発生しない
        /// </summary>
        [Fact]
        public void Split_RuneSeparator_MaximumCodePointRuneSeparator_DoesNotThrow()
        {
            // Arrange
            var source = CreateMemory("a,b,c");
            var separator = new Rune(0x10FFFF);

            // Act
            var exception = Record.Exception(() =>
            {
                foreach (var part in source.Split(separator, StringSplitOptions.None))
                {
                    _ = part;
                }
            });

            // Assert
            Assert.Null(exception);
        }

        #endregion

        #region Utf8StringMemoryStringSplitRefEnumerable Split(in this Utf8StringMemory source, Utf8StringSpan separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// Split - 複数文字の区切り文字列とStringSplitOptions.Noneを指定した場合、区切り文字列で分割した部分文字列を順に返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparatorAndStringSplitOptions_None_MultiCharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a::b::c");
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
        /// Split - 1バイトの区切り文字列を指定した場合、バイト指定のオーバーロードと同じ結果になる
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SingleByteSeparator_BehavesLikeByteOverload()
        {
            // Arrange
            var source = CreateMemory("a,b,c");
            Utf8StringSpan separator = ","u8;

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
        /// Split - マルチバイト文字の区切り文字列を指定した場合、そのUTF-8バイト列の位置で分割される
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_MultibyteSeparator_SplitsOnEncodedBytes()
        {
            // Arrange
            var source = CreateMemory("あいうえお");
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
        /// Split - 空の区切り文字列を指定した場合、ArgumentExceptionが発生する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_EmptySeparator_ThrowsArgumentException()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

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
            var source = CreateMemory("a,b,c");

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
        /// Split - 区切り文字列がソースより長い場合、ソース全体を1要素として返す（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SeparatorLongerThanSource_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateMemory("ab");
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
        /// Split - 区切り文字列がソースと完全に一致する場合、空の部分文字列を2件返す（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SeparatorEqualsWholeSource_ReturnsTwoEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory("a");
            Utf8StringSpan separator = "a"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[]" }, results);
        }

        /// <summary>
        /// Split - 空のソースを指定した場合、要素を返さない（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_EmptySource_ReturnsNoSubstrings()
        {
            // Arrange
            var source = Utf8StringMemory.Empty;
            Utf8StringSpan separator = "::"u8;

            // Act
            var count = 0;
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                _ = part;
                count++;
            }

            // Assert
            Assert.Equal(0, count);
        }

        /// <summary>
        /// Split - 区切り文字列が存在しない場合、ソース全体を1要素として返す
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleSubstring()
        {
            // Arrange
            var source = CreateMemory("a,b,c");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add(part.ToString());
            }

            // Assert
            Assert.Single(results);
            Assert.Equal("a,b,c", results[0]);
        }

        /// <summary>
        /// Split - RemoveEmptyEntriesとTrimEntriesを指定した場合、空項目を除外し前後の空白を除去する
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_TrimEntriesAndRemoveEmptyEntries_ExcludesBlankSubstrings()
        {
            // Arrange
            var source = CreateMemory(" a ::  :: c ");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[a]", "[c]" }, results);
        }

        /// <summary>
        /// Split - 区切り文字列のみのソースを指定した場合、空の部分文字列を返す（境界値）
        /// </summary>
        [Fact]
        public void Split_Utf8StringSpanSeparator_OnlySeparators_ReturnsEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory("::::");
            Utf8StringSpan separator = "::"u8;

            // Act
            var results = new List<string>();
            foreach (var part in source.Split(separator, StringSplitOptions.None))
            {
                results.Add("[" + part.ToString() + "]");
            }

            // Assert
            Assert.Equal(new[] { "[]", "[]", "[]" }, results);
        }

        #endregion
    }
}
