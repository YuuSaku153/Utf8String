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
    /// Utf8StringMemoryExpansions.SplitEnumerable メソッドの単体テスト
    /// </summary>
    /// <remarks>
    /// 本ファイルは <see cref="IEnumerable{T}"/> を返す列挙可能バリアントを対象とし、
    /// LINQ 拡張メソッドがそのまま適用できることを検証する。
    /// </remarks>
    public class Utf8StringMemoryExpansions_SplitEnumerableTests
    {
        /// <summary>
        /// テスト用の<see cref="Utf8StringMemory"/>を文字列から生成する
        /// </summary>
        private static Utf8StringMemory CreateMemory(string value) => new(Encoding.UTF8.GetBytes(value));

        /// <summary>
        /// 列挙結果を文字列の配列へ変換する
        /// </summary>
        private static string[] ToStrings(IEnumerable<Utf8StringMemory> source) => [.. source.Select(x => x.ToString())];

        #region Utf8StringMemoryByteSplitEnumerable SplitEnumerable(in this Utf8StringMemory source, byte separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - バイト区切り文字とStringSplitOptions.Noneを指定した場合、区切り文字で分割した部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparatorAndStringSplitOptions_None_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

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
            var source = CreateMemory("a,,b");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 空のUtf8StringMemoryを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringMemory.Empty;

            // Act
            var enumerable = source.SplitEnumerable((byte)',');

            // Assert
            Assert.Empty(enumerable);
            Assert.False(enumerable.Any());
            Assert.Empty(enumerable.ToArray());
        }

        /// <summary>
        /// SplitEnumerable - 区切り文字が存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateMemory("abc");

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
            var source = CreateMemory("a,b,,c");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.None));

            // Assert
            Assert.Equal(new[] { "a", "b", string.Empty, "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 区切り文字のみを連続で指定しRemoveEmptyEntriesを適用した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_SeparatorsOnlyWithRemoveEmptyEntries_ReturnsNoElements()
        {
            // Arrange
            var source = CreateMemory(",,,");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - RemoveEmptyEntriesを指定した場合、空のエントリを除いた部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory(",a,,b,");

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
            var source = CreateMemory(" a , ,c ");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - UTF-8マルチバイト文字を含む内容をバイト区切り文字で分割した場合、文字を壊さず分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_MultibyteUtf8Content_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            var source = CreateMemory("あ,い,う");

            // Act
            var results = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, results);
        }

        /// <summary>
        /// SplitEnumerable - マルチバイト文字の途中のバイト値を区切り文字に指定した場合、バイト単位で分割される (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_ByteInsideMultibyteCharacter_SplitsRawBytes()
        {
            // Arrange
            var source = CreateMemory("あ");

            // Act
            var lengths = source.SplitEnumerable((byte)0x81).Select(x => x.Length).ToArray();

            // Assert
            Assert.Equal(new[] { 1, 1 }, lengths);
        }

        /// <summary>
        /// SplitEnumerable - IEnumerableおよびIEnumerable&lt;Utf8StringMemory&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_ValidSource_ImplementsEnumerableInterfaces()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

            // Act
            var enumerable = source.SplitEnumerable((byte)',');

            // Assert
            Assert.IsType<Utf8StringMemoryByteSplitEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringMemory>>(enumerable);
            Assert.IsAssignableFrom<IEnumerable>(enumerable);
        }

        /// <summary>
        /// SplitEnumerable - LINQのSelectで部分文字列を文字列へ射影できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqSelectProjection_ReturnsProjectedStrings()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

            // Act
            var results = source.SplitEnumerable((byte)',').Select(x => x.ToString()).ToArray();

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - LINQのCount・First・Last・ElementAtで要素にアクセスできる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqCountFirstLastElementAt_ReturnsExpectedElements()
        {
            // Arrange
            var source = CreateMemory("a,b,c");
            var enumerable = source.SplitEnumerable((byte)',');

            // Act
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
            var source = CreateMemory("a,bb,ccc,d");
            var enumerable = source.SplitEnumerable((byte)',');

            // Act
            var where = ToStrings(enumerable.Where(x => x.Length > 1));
            var take = ToStrings(enumerable.Take(2));
            var skip = ToStrings(enumerable.Skip(2));
            var reverse = ToStrings(enumerable.Reverse());

            // Assert
            Assert.Equal(new[] { "bb", "ccc" }, where);
            Assert.Equal(new[] { "a", "bb" }, take);
            Assert.Equal(new[] { "ccc", "d" }, skip);
            Assert.Equal(new[] { "d", "ccc", "bb", "a" }, reverse);
        }

        /// <summary>
        /// SplitEnumerable - 非汎用IEnumerable経由でLINQのCastが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_NonGenericEnumerableLinqCast_ReturnsTypedElements()
        {
            // Arrange
            var source = CreateMemory("a,b,c");
            var enumerable = (IEnumerable)source.SplitEnumerable((byte)',');

            // Act
            var results = enumerable.Cast<Utf8StringMemory>().Select(x => x.ToString()).ToArray();

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 独立に生成した2つの結果をLINQのSequenceEqualで比較できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_ByteSeparator_LinqSequenceEqual_ReturnsTrueForSameSource()
        {
            // Arrange
            var first = CreateMemory("a,b,c").SplitEnumerable((byte)',');
            var second = CreateMemory("a,b,c").SplitEnumerable((byte)',');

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
            var enumerable = CreateMemory("a,b,c").SplitEnumerable((byte)',');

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
            var source = CreateMemory("a,b,c");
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
            var enumerable = CreateMemory("a,b,c").SplitEnumerable((byte)',');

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
            var enumerable = (IEnumerable)CreateMemory("a,b,c").SplitEnumerable((byte)',');

            // Act
            var results = new List<string>();
            var enumerator = enumerable.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    results.Add(((Utf8StringMemory)enumerator.Current!).ToString());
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
            var source = CreateMemory("a,b,c");

            // Act
            var joined = source.SplitEnumerable((byte)',').Aggregate(string.Empty, (accumulator, part) => accumulator + part.ToString() + "-");

            // Assert
            Assert.Equal("a-b-c-", joined);
        }

        #endregion

        #region Utf8StringMemoryCharSplitEnumerable SplitEnumerable(in this Utf8StringMemory source, char separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - 文字区切り文字を指定した場合、UTF-8マルチバイト文字を壊さず分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_MultibyteContent_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            var source = CreateMemory("あ,い,う");

            // Act
            var results = ToStrings(source.SplitEnumerable('い'));

            // Assert
            Assert.Equal(new[] { "あ,", ",う" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切り文字でoptionsを省略した場合、StringSplitOptions.Noneとして振る舞う (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateMemory("a,,b");

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切り文字でRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory("a,b,,c");

            // Act
            var results = ToStrings(source.SplitEnumerable(',', StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切り文字でTrimEntriesを指定した場合、各エントリの空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_TrimEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateMemory("  a , b  ");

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
            var source = CreateMemory("abc");

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切り文字で空のUtf8StringMemoryを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringMemory.Empty;

            // Act
            var results = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - サロゲートペア単体の文字を指定してもメソッド呼び出しでは例外が発生しない (異常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_LoneSurrogate_AtMethodCall_DoesNotThrow()
        {
            // Arrange
            var source = CreateMemory("a,b");

            // Act
            var exception = Record.Exception(() => source.SplitEnumerable('\uD83D'));

            // Assert
            Assert.Null(exception);
        }

        /// <summary>
        /// SplitEnumerable - サロゲートペア単体の文字を列挙した場合、EncoderFallbackExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_LoneSurrogate_AtEnumeration_ReturnsEncoderFallbackException()
        {
            // Arrange
            var source = CreateMemory("a,b");
            var enumerable = source.SplitEnumerable('\uD83D');

            // Act & Assert
            var exception = Assert.Throws<EncoderFallbackException>(() => enumerable.Count());
            Assert.Contains("char", exception.Message, StringComparison.Ordinal);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切り文字の結果へLINQのWhere・Select・Anyが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_LinqOperators_ReturnsFilteredProjectedElements()
        {
            // Arrange
            var source = CreateMemory("apple,banana,cherry");

            // Act
            var lengths = source.SplitEnumerable(',').Select(x => x.Length).ToArray();
            var startsWithA = source.SplitEnumerable(',').Any(x => x.ToString().StartsWith("a", StringComparison.Ordinal));
            var filtered = ToStrings(source.SplitEnumerable(',').Where(x => x.Length > 5));

            // Assert
            Assert.Equal(new[] { 5, 6, 6 }, lengths);
            Assert.True(startsWithA);
            Assert.Equal(new[] { "banana", "cherry" }, filtered);
        }

        /// <summary>
        /// SplitEnumerable - 文字区切り文字の結果がIEnumerable&lt;Utf8StringMemory&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_CharSeparator_ValidSource_ImplementsGenericEnumerable()
        {
            // Arrange
            var source = CreateMemory("a,b");

            // Act
            var enumerable = source.SplitEnumerable(',');

            // Assert
            Assert.IsType<Utf8StringMemoryCharSplitEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringMemory>>(enumerable);
        }

        #endregion

        #region Utf8StringMemoryRuneSplitEnumerable SplitEnumerable(in this Utf8StringMemory source, Rune separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - Rune区切り文字を指定した場合、区切り文字で分割した部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_ValidCsv_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(',')));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitEnumerable - サロゲートペアで構成されるRuneを区切り文字に指定した場合、文字単位で分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_SurrogatePairSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a😀b");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(0x1F600)));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - マルチバイト文字のRuneを区切り文字に指定した場合、前後を正しく分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_MultibyteCharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("あ,い,う");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune('い')));

            // Assert
            Assert.Equal(new[] { "あ,", ",う" }, results);
        }

        /// <summary>
        /// SplitEnumerable - Rune区切り文字が存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateMemory("abc");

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
            var source = CreateMemory(",a,,b,");

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(','), StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - Rune区切り文字で空のUtf8StringMemoryを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringMemory.Empty;

            // Act
            var results = ToStrings(source.SplitEnumerable(new Rune(',')));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - Rune区切り文字の結果へLINQのCount・ToList・Allが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_RuneSeparator_LinqOperators_ReturnsExpectedResults()
        {
            // Arrange
            var source = CreateMemory("a,b,c");

            // Act
            var count = source.SplitEnumerable(new Rune(',')).Count();
            var list = source.SplitEnumerable(new Rune(',')).ToList();
            var allNonEmpty = source.SplitEnumerable(new Rune(',')).All(x => x.Length > 0);

            // Assert
            Assert.Equal(3, count);
            Assert.Equal(new[] { "a", "b", "c" }, list.Select(x => x.ToString()).ToArray());
            Assert.True(allNonEmpty);
        }

        #endregion

        #region Utf8StringMemoryStringSplitEnumerable SplitEnumerable(in this Utf8StringMemory source, Utf8StringMemory separator, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitEnumerable - 複数文字のUtf8StringMemoryを区切り文字に指定した場合、区切り文字で分割した部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_MulticharacterSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMemory("a::b::c");
            var separator = CreateMemory("::");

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
            var source = CreateMemory("a,b,c");
            var separator = CreateMemory(",");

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
            var source = CreateMemory("a,b,c");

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
            var source = CreateMemory("a");
            var separator = CreateMemory("::");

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
            var source = CreateMemory("::");
            var separator = CreateMemory("::");

            // Act
            var results = ToStrings(source.SplitEnumerable(separator));

            // Assert
            Assert.Equal(new[] { string.Empty, string.Empty }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切り文字でRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateMemory("::a::::b::");
            var separator = CreateMemory("::");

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
            var source = CreateMemory(" a :: b ");
            var separator = CreateMemory("::");

            // Act
            var results = ToStrings(source.SplitEnumerable(separator, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切り文字で空のUtf8StringMemoryを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var separator = CreateMemory("::");

            // Act
            var results = ToStrings(Utf8StringMemory.Empty.SplitEnumerable(separator));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切り文字の結果へLINQのSelect・FirstOrDefault・ToDictionaryが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_LinqOperators_ReturnsExpectedResults()
        {
            // Arrange
            var source = CreateMemory("key1=value1::key2=value2");
            var separator = CreateMemory("::");

            // Act
            var pairs = source.SplitEnumerable(separator)
                .Select(x => x.ToString().Split('='))
                .ToDictionary(x => x[0], x => x[1]);
            var firstOrNull = source.SplitEnumerable(separator).FirstOrDefault().ToString();

            // Assert
            Assert.Equal(2, pairs.Count);
            Assert.Equal("value1", pairs["key1"]);
            Assert.Equal("value2", pairs["key2"]);
            Assert.Equal("key1=value1", firstOrNull);
        }

        /// <summary>
        /// SplitEnumerable - 文字列区切り文字の結果がIEnumerable&lt;Utf8StringMemory&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitEnumerable_MemorySeparator_ValidSource_ImplementsGenericEnumerable()
        {
            // Arrange
            var source = CreateMemory("a::b");
            var separator = CreateMemory("::");

            // Act
            var enumerable = source.SplitEnumerable(separator);

            // Assert
            Assert.IsType<Utf8StringMemoryStringSplitEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringMemory>>(enumerable);
        }

        #endregion
    }
}
