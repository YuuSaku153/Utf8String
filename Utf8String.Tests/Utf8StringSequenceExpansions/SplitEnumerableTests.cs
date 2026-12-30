// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.SplitEnumerable メソッドの単体テスト
    /// </summary>
    /// <remarks>
    /// 本ファイルは <see cref="IEnumerable{T}"/> を返す列挙可能バリアントを対象とし、
    /// LINQ 拡張メソッドがそのまま適用できることを検証する。
    /// </remarks>
    public class Utf8StringSequenceExpansions_SplitEnumerableTests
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

        /// <summary>
        /// 列挙結果を文字列の配列へ変換する
        /// </summary>
        private static string[] ToStrings(IEnumerable<Utf8StringSequence> source) => [.. source.Select(x => x.ToString())];

        #region Utf8StringSequenceByteSplitEnumerable SplitEnumerable(in this Utf8StringSequence source, byte separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - バイト区切り文字とStringSplitOptions.Noneを指定した場合、区切り文字で分割した部分文字列を順に返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.None));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - optionsを省略した場合、StringSplitOptions.Noneとして振る舞う (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 空のUtf8StringSequenceを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - 区切り文字が存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 区切り文字が連続する場合、StringSplitOptions.Noneでは空のエントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_ConsecutiveSeparatorsWithNone_ReturnsEmptyEntries()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.None));

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 区切り文字のみの内容でRemoveEmptyEntriesを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_SeparatorsOnlyWithRemoveEmptyEntries_ReturnsNoElements()
        {
            // Arrange
            var source = CreateSequence(",,,");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - RemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence(",a,,b,");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - TrimEntriesとRemoveEmptyEntriesを指定した場合、空白を除去した部分文字列のみを返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_TrimEntriesAndRemoveEmptyEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , ,c ");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - UTF-8マルチバイト文字を含む内容を区切りバイトで分割した場合、文字を壊さず分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_MultibyteUtf8Content_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            var source = CreateSequence("あ,い");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(new[] { "あ", "い" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 複数セグメントで構成され、区切り文字がセグメント境界に位置する場合、正しく分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_MultiSegmentSourceWithBoundarySeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b", ",c");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 複数セグメントにまたがるマルチバイト文字を区切りバイトで分割した場合、文字を壊さず分割できる (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_MultiSegmentMultibyteCharacterSpanningSegments_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            // "あ,い" のUTF-8バイト列 (E3 81 82 2C E3 81 84) をセグメントへ分断する
            var source = CreateMultiSegmentSequence([0xE3, 0x81], [0x82, 0x2C, 0xE3], [0x81, 0x84]);

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(new[] { "あ", "い" }, results);
        }

        /// <summary>
        /// SplitEnumerable - IEnumerableおよびIEnumerable&lt;Utf8StringSequence&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_ValidSource_ImplementsEnumerableInterfaces()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var enumerable = source.SplitEnumerable((byte)',');

            // Assert
            Assert.IsType<Utf8StringSequenceByteSplitEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringSequence>>(enumerable);
            Assert.IsAssignableFrom<IEnumerable>(enumerable);
        }

        /// <summary>
        /// SplitEnumerable - LINQのSelectで部分文字列を文字列へ射影できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqSelectProjection_ReturnsProjectedStrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var results = source.SplitEnumerable((byte)',').Select(x => x.ToString().ToUpperInvariant()).ToArray();

            // Assert
            Assert.Equal(new[] { "A", "B", "C" }, results);
        }

        /// <summary>
        /// SplitEnumerable - LINQのCount・First・Last・ElementAtが期待通りの要素を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqCountFirstLastElementAt_ReturnsExpectedElements()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var enumerable = source.SplitEnumerable((byte)',');
            var count = enumerable.Count();
            var first = enumerable.First().ToString();
            var last = enumerable.Last().ToString();
            var second = enumerable.ElementAt(1).ToString();

            // Assert
            Assert.Equal(3, count);
            Assert.Equal("a", first);
            Assert.Equal("c", last);
            Assert.Equal("b", second);
        }

        /// <summary>
        /// SplitEnumerable - LINQのWhere・Take・Skip・Reverseが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqWhereTakeSkipReverse_ReturnsFilteredAndReorderedElements()
        {
            // Arrange
            var source = CreateSequence("a,bb,,ccc");

            // Act
            var filtered = ToStrings(source.SplitEnumerable((byte)',').Where(x => x.Length > 1));
            var taken = ToStrings(source.SplitEnumerable((byte)',').Take(2));
            var skipped = ToStrings(source.SplitEnumerable((byte)',').Skip(2));
            var reversed = ToStrings(source.SplitEnumerable((byte)',').Reverse());

            // Assert
            Assert.Equal(new[] { "bb", "ccc" }, filtered);
            Assert.Equal(new[] { "a", "bb" }, taken);
            Assert.Equal(new[] { string.Empty, "ccc" }, skipped);
            Assert.Equal(new[] { "ccc", string.Empty, "bb", "a" }, reversed);
        }

        /// <summary>
        /// SplitEnumerable - 非汎用IEnumerable経由でLINQのCastが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_NonGenericEnumerableLinqCast_ReturnsTypedElements()
        {
            // Arrange
            var enumerable = (IEnumerable)CreateSequence("a,b,c").SplitEnumerable((byte)',');

            // Act
            var results = enumerable.Cast<Utf8StringSequence>().Select(x => x.ToString()).ToArray();

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - LINQのSequenceEqualで同一内容の分割結果を比較できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqSequenceEqual_ReturnsTrueForSameSource()
        {
            // Arrange
            var first = CreateSequence("a,b,c").SplitEnumerable((byte)',');
            var second = CreateSequence("a,b,c").SplitEnumerable((byte)',');

            // Act
            var equals = first.SequenceEqual(second);

            // Assert
            Assert.True(equals);
        }

        /// <summary>
        /// SplitEnumerable - 同一の列挙可能オブジェクトを複数回列挙しても同一の結果を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_MultipleEnumeration_ReturnsSameResults()
        {
            // Arrange
            var enumerable = CreateSequence("a,b,c").SplitEnumerable((byte)',');

            // Act
            var first = ToStrings(enumerable);
            var second = ToStrings(enumerable);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        /// <summary>
        /// SplitEnumerable - LINQクエリは遅延評価され、列挙を開始するまで本体は実行されない (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqDeferredExecution_EvaluatesOnlyOnEnumeration()
        {
            // Arrange
            var source = CreateSequence("a,b,c");
            var enumerated = 0;

            // Act
            var query = source.SplitEnumerable((byte)',').Select(x =>
            {
                enumerated++;
                return x.ToString();
            });
            var beforeEnumeration = enumerated;
            using var enumerator = query.GetEnumerator();
            enumerator.MoveNext();
            var afterFirstMoveNext = enumerated;

            // Assert
            Assert.Equal(0, beforeEnumeration);
            Assert.Equal(1, afterFirstMoveNext);
        }

        /// <summary>
        /// SplitEnumerable - 列挙子のResetで先頭から再列挙でき、Disposeは例外を投げない (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_EnumeratorResetAndDispose_RestartsEnumeration()
        {
            // Arrange
            var enumerable = CreateSequence("a,b,c").SplitEnumerable((byte)',');

            // Act
            var forward = new List<string>();
            var repeated = new List<string>();
            using (var enumerator = enumerable.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    forward.Add(enumerator.Current.ToString());
                }

                enumerator.Reset();

                while (enumerator.MoveNext())
                {
                    repeated.Add(enumerator.Current.ToString());
                }
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, forward);
            Assert.Equal(forward, repeated);
        }

        /// <summary>
        /// SplitEnumerable - 非汎用IEnumerableの列挙子でもCurrent経由で要素を取得できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_NonGenericEnumerator_ReturnsElements()
        {
            // Arrange
            var enumerable = (IEnumerable)CreateSequence("a,b,c").SplitEnumerable((byte)',');

            // Act
            var results = new List<string>();
            var enumerator = enumerable.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    results.Add(((Utf8StringSequence)enumerator.Current!).ToString());
                }
            }
            finally
            {
                ((IDisposable)enumerator).Dispose();
            }

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - LINQのAggregateで分割結果を連結できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqAggregate_ReturnsConcatenatedResult()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var joined = source.SplitEnumerable((byte)',').Aggregate(string.Empty, (accumulator, part) => accumulator + part.ToString() + "-");

            // Assert
            Assert.Equal("a-b-c-", joined);
        }

        #endregion

        #region Utf8StringSequenceCharSplitEnumerable SplitEnumerable(in this Utf8StringSequence source, char separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - 文字区切り文字を指定した場合、UTF-8マルチバイト文字を壊さず分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_MultibyteContent_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            var source = CreateSequence("あ,い");

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Equal(new[] { "あ", "い" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切りでoptionsを省略した場合、StringSplitOptions.Noneとして振る舞う (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切りでRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b,");

            // Act
            var results = ToStrings(source.SplitEnumerable(',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切りでTrimEntriesを指定した場合、各エントリの空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_TrimEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , b ");

            // Act
            var results = ToStrings(source.SplitEnumerable(',', StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切り文字が存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切りで空のUtf8StringSequenceを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - サロゲートペア単体の文字を区切り文字に指定した場合、列挙時にEncoderFallbackExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_LoneSurrogate_ReturnsEncoderFallbackException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => source.SplitEnumerable('\uD83D').Count());
        }

        /// <summary>
        /// SplitEnumerable - 複数セグメントに区切り文字が分散する場合でも文字区切りで分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_MultiSegmentSource_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b,c");

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切りの結果へLINQのWhere・Selectが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_LinqOperators_ReturnsFilteredProjectedElements()
        {
            // Arrange
            var source = CreateSequence("apple,banana,fig");

            // Act
            var results = source.SplitEnumerable(',').Where(x => x.Length > 3).Select(x => x.ToString()).ToArray();

            // Assert
            Assert.Equal(new[] { "apple", "banana" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切りの結果がIEnumerable&lt;Utf8StringSequence&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_ValidSource_ImplementsGenericEnumerable()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var enumerable = source.SplitEnumerable(',');

            // Assert
            Assert.IsType<Utf8StringSequenceCharSplitEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringSequence>>(enumerable);
        }

        #endregion

        #region Utf8StringSequenceRuneSplitEnumerable SplitEnumerable(in this Utf8StringSequence source, Rune separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - Rune区切り文字を指定した場合、区切り文字で分割した部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(',')));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - サロゲートペアで構成されるRuneを区切り文字に指定した場合、正しく分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_SurrogatePairSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a😀b");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(0x1F600)));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - マルチバイト文字のRuneを区切り文字に指定した場合、正しく分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_MultibyteCharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("あいう");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune('い')));

            // Assert
            Assert.Equal(new[] { "あ", "う" }, results);
        }

        /// <summary>
        /// SplitEnumerable - Rune区切り文字が存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(',')));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitEnumerable - Rune区切り文字でRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(','), StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - Rune区切り文字で空のUtf8StringSequenceを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(',')));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - Rune区切りの結果へLINQのToList・Distinctが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_LinqOperators_ReturnsExpectedResults()
        {
            // Arrange
            var source = CreateSequence("a,b,a");

            // Act
            var list = source.SplitEnumerable(new Rune(',')).Select(x => x.ToString()).ToList();
            var distinct = source.SplitEnumerable(new Rune(',')).DistinctBy(x => x.ToString()).Select(x => x.ToString()).ToArray();

            // Assert
            Assert.Equal(new[] { "a", "b", "a" }, list);
            Assert.Equal(new[] { "a", "b" }, distinct);
        }

        #endregion

        #region Utf8StringSequenceStringSplitEnumerable SplitEnumerable(in this Utf8StringSequence source, Utf8StringMemory separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - 複数文字のUtf8StringMemoryを区切り文字に指定した場合、区切り文字で分割した部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_MulticharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a::b::c");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes("::"));

            // Act
            var results = ToStrings(source.SplitEnumerable(separator));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 単一文字のUtf8StringMemoryを区切り文字に指定した場合、区切り文字で分割した部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_SingleCharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b,c");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var results = ToStrings(source.SplitEnumerable(separator));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 空のUtf8StringMemoryを区切り文字に指定した場合、ArgumentExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_EmptySeparator_ReturnsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var exception = Assert.Throws<ArgumentException>(() => source.SplitEnumerable(Utf8StringMemory.Empty));

            // Assert
            Assert.Equal("separator", exception.ParamName);
        }

        /// <summary>
        /// SplitEnumerable - 区切り文字が部分文字列より長い場合、元の文字列全体を単一の要素として返す (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_SeparatorLongerThanSource_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("a");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes("::"));

            // Act
            var results = ToStrings(source.SplitEnumerable(separator));

            // Assert
            Assert.Equal(new[] { "a" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 区切り文字と完全に一致する場合、空のエントリを2件返す (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_SourceEqualsSeparator_ReturnsTwoEmptyEntries()
        {
            // Arrange
            var source = CreateSequence("::");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes("::"));

            // Act
            var results = ToStrings(source.SplitEnumerable(separator));

            // Assert
            Assert.Equal(new[] { string.Empty, string.Empty }, results);
        }

        /// <summary>
        /// SplitEnumerable - 複数セグメントにまたがる区切り文字を指定した場合、正しく分割できる (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_SeparatorSpanningSegments_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a:", ":b::c");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes("::"));

            // Act
            var results = ToStrings(source.SplitEnumerable(separator));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切り文字でRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a::::b");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(":"));

            // Act
            var results = ToStrings(source.SplitEnumerable(separator, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切り文字でTrimEntriesを指定した場合、各エントリの空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_TrimEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a :: b ");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes("::"));

            // Act
            var results = ToStrings(source.SplitEnumerable(separator, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切り文字で空のUtf8StringSequenceを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var results = ToStrings(Utf8StringSequence.Empty.SplitEnumerable(separator));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切りの結果へLINQのToDictionary・FirstOrDefaultが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_LinqOperators_ReturnsExpectedResults()
        {
            // Arrange
            var source = CreateSequence("a=1::b=2");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes("::"));

            // Act
            var pairs = source.SplitEnumerable(separator).ToDictionary(x => x.ToString().Split('=')[0], x => x.ToString().Split('=')[1]);
            var first = source.SplitEnumerable(separator).FirstOrDefault().ToString();

            // Assert
            Assert.Equal(2, pairs.Count);
            Assert.Equal("1", pairs["a"]);
            Assert.Equal("2", pairs["b"]);
            Assert.Equal("a=1", first);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切りの結果がIEnumerable&lt;Utf8StringSequence&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_ValidSource_ImplementsGenericEnumerable()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var separator = new Utf8StringMemory(Encoding.UTF8.GetBytes(","));

            // Act
            var enumerable = source.SplitEnumerable(separator);

            // Assert
            Assert.IsType<Utf8StringSequenceStringSplitEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringSequence>>(enumerable);
        }

        #endregion
    }
}
