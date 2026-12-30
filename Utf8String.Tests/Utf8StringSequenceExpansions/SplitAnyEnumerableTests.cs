// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.SplitAnyEnumerable メソッドの単体テスト
    /// </summary>
    /// <remarks>
    /// 本ファイルは <see cref="IEnumerable{T}"/> を返す列挙可能バリアントを対象とし、
    /// LINQ 拡張メソッドがそのまま適用できることを検証する。
    /// </remarks>
    public class Utf8StringSequenceExpansions_SplitAnyEnumerableTests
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
        /// 列挙結果を文字列の配列へ変換する
        /// </summary>
        private static string[] ToStrings(IEnumerable<Utf8StringSequence> source) => [.. source.Select(x => x.ToString())];

        /// <summary>
        /// テスト用の<see cref="Utf8StringMemory"/>を文字列から生成する
        /// </summary>
        private static Utf8StringMemory CreateMemory(string value) => new(Encoding.UTF8.GetBytes(value));

        /// <summary>
        /// 初期化されていない<see cref="Utf8StringMultiSpan"/>で列挙する
        /// </summary>
        /// <remarks>ref struct はラムダ式で捕捉できないため、ヘルパーメソッド内で生成する。</remarks>
        private static int EnumerateWithDefaultSeparators(Utf8StringSequence source)
        {
            Utf8StringMultiSpan separators = default;
            return source.SplitAnyEnumerable(separators).Count();
        }

        #region Utf8StringSequenceBytesSplitAnyEnumerable SplitAnyEnumerable(in this Utf8StringSequence source, scoped ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAnyEnumerable - 複数の区切りバイトを指定した場合、いずれかを区切りとして部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b;c");
            var separators = new byte[] { (byte)',', (byte)';' };

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - optionsを省略した場合、StringSplitOptions.Noneとして振る舞う (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_OmittedOptions_BehavesAsNone()
        {
            // Arrange
            var source = CreateSequence("a,,b");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',' }));

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 区切りバイトが空の場合、ArgumentExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_EmptySeparators_ReturnsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Assert.Throws<ArgumentException>(() => source.SplitAnyEnumerable(Array.Empty<byte>()));

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAnyEnumerable - 区切りバイトが1件の場合、単一区切り文字と同じ結果になる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_SingleSeparator_ReturnsSameAsSplit()
        {
            // Arrange
            var source = CreateSequence("a,b,c");

            // Act
            var any = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',' }));
            var split = ToStrings(source.SplitEnumerable((byte)','));

            // Assert
            Assert.Equal(split, any);
        }

        /// <summary>
        /// SplitAnyEnumerable - いずれの区切りバイトも存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' }));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 区切りバイトが連続する場合、StringSplitOptions.Noneでは空のエントリを返す (境界値)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_ConsecutiveSeparatorsWithNone_ReturnsEmptyEntries()
        {
            // Arrange
            var source = CreateSequence("a,,b;c");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' }, StringSplitOptions.None));

            // Assert
            Assert.Equal(new[] { "a", string.Empty, "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - RemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence(",a,,b;");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' }, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - TrimEntriesとRemoveEmptyEntriesを指定した場合、空白を除去した部分文字列のみを返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_TrimEntriesAndRemoveEmptyEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , b ,, c ");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',' }, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 複数セグメントに区切りバイトが分散する場合、いずれかを区切りとして部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_MultiSegmentSource_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a:", "b,c", ";d");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',', (byte)';', (byte)':' }));

            // Assert
            Assert.Equal(new[] { "a", "b", "c", "d" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - UTF-8マルチバイト文字を含む内容を区切りバイトで分割した場合、文字を壊さず分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_MultibyteUtf8Content_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            var source = CreateSequence("あ,い;う");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' }));

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - IEnumerableおよびIEnumerable&lt;Utf8StringSequence&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_ValidSource_ImplementsEnumerableInterfaces()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var enumerable = source.SplitAnyEnumerable(new byte[] { (byte)',' });

            // Assert
            Assert.IsType<Utf8StringSequenceBytesSplitAnyEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringSequence>>(enumerable);
            Assert.IsAssignableFrom<IEnumerable>(enumerable);
        }

        /// <summary>
        /// SplitAnyEnumerable - LINQのSelect・Count・Where・Reverseが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_LinqOperators_ReturnsExpectedResults()
        {
            // Arrange
            var source = CreateSequence("a,bb;c,ddd");
            var enumerable = source.SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' });

            // Act
            var lengths = enumerable.Select(x => x.Length).ToArray();
            var longOnes = ToStrings(enumerable.Where(x => x.Length > 1));
            var reverse = ToStrings(enumerable.Reverse());
            var count = enumerable.Count();

            // Assert
            Assert.Equal(new long[] { 1, 2, 1, 3 }, lengths);
            Assert.Equal(new[] { "bb", "ddd" }, longOnes);
            Assert.Equal(new[] { "ddd", "c", "bb", "a" }, reverse);
            Assert.Equal(4, count);
        }

        /// <summary>
        /// SplitAnyEnumerable - 同一の列挙可能オブジェクトを複数回列挙しても同一の結果を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_MultipleEnumeration_ReturnsSameResults()
        {
            // Arrange
            var enumerable = CreateSequence("a,b;c").SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' });

            // Act
            var first = ToStrings(enumerable);
            var second = ToStrings(enumerable);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        /// <summary>
        /// SplitAnyEnumerable - 列挙子のResetで先頭から再列挙できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_EnumeratorReset_RestartsEnumeration()
        {
            // Arrange
            var enumerable = CreateSequence("a,b;c").SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' });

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
        /// SplitAnyEnumerable - 非汎用IEnumerable経由でLINQのCastが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_ByteArraySeparators_NonGenericEnumerableLinqCast_ReturnsTypedElements()
        {
            // Arrange
            var enumerable = (IEnumerable)CreateSequence("a,b;c").SplitAnyEnumerable(new byte[] { (byte)',', (byte)';' });

            // Act
            var results = enumerable.Cast<Utf8StringSequence>().Select(x => x.ToString()).ToArray();

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        #endregion

        #region Utf8StringSequenceCharsSplitAnyEnumerable SplitAnyEnumerable(in this Utf8StringSequence source, scoped ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAnyEnumerable - 複数の区切り文字を指定した場合、UTF-8マルチバイト文字を壊さず分割できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_MultibyteContent_ReturnsSubstringsPreservingCharacters()
        {
            // Arrange
            var source = CreateSequence("あ,い;う");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { ',', ';' }));

            // Assert
            Assert.Equal(new[] { "あ", "い", "う" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 区切り文字が空の場合、ArgumentExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_EmptySeparators_ReturnsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Assert.Throws<ArgumentException>(() => source.SplitAnyEnumerable(Array.Empty<char>()));

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAnyEnumerable - いずれの区切り文字も存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { ',', ';' }));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字区切りでRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b;");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字区切りでTrimEntriesを指定した場合、各エントリの空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_TrimEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , b ;c ");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { ',', ';' }, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字区切りで空のUtf8StringSequenceを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { ',', ';' }));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitAnyEnumerable - サロゲートペア単体の文字を区切り文字に指定した場合、EncoderFallbackExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_LoneSurrogate_ReturnsEncoderFallbackException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act & Assert
            Assert.Throws<EncoderFallbackException>(() => source.SplitAnyEnumerable(new[] { '\uD83D' }).Count());
        }

        /// <summary>
        /// SplitAnyEnumerable - 複数セグメントに区切り文字が分散する場合、いずれかを区切りとして部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_MultiSegmentSource_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a,", "b;", "c");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { ',', ';' }));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字区切りの結果へLINQのSum・Any・All・Selectが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_LinqOperators_ReturnsExpectedResults()
        {
            // Arrange
            var source = CreateSequence("apple,banana;cherry");
            var enumerable = source.SplitAnyEnumerable(new[] { ',', ';' });

            // Act
            var total = enumerable.Sum(x => x.Length);
            var anyLong = enumerable.Any(x => x.Length > 5);
            var allNonEmpty = enumerable.All(x => x.Length > 0);
            var joined = string.Join("+", enumerable.Select(x => x.ToString()));

            // Assert
            Assert.Equal(17L, total);
            Assert.True(anyLong);
            Assert.True(allNonEmpty);
            Assert.Equal("apple+banana+cherry", joined);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字区切りの結果がIEnumerable&lt;Utf8StringSequence&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_CharArraySeparators_ValidSource_ImplementsGenericEnumerable()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var enumerable = source.SplitAnyEnumerable(new[] { ',' });

            // Assert
            Assert.IsType<Utf8StringSequenceCharsSplitAnyEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringSequence>>(enumerable);
        }

        #endregion

        #region Utf8StringSequenceRunesSplitAnyEnumerable SplitAnyEnumerable(in this Utf8StringSequence source, scoped ReadOnlySpan<Rune> separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAnyEnumerable - 複数のRune区切り文字を指定した場合、区切り文字で分割した部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_RuneArraySeparators_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b;c");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { new Rune(','), new Rune(';') }));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - サロゲートペアで構成されるRuneを区切り文字に含められる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_RuneArraySeparators_SurrogatePairSeparator_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a😀b,c");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { new Rune(0x1F600), new Rune(',') }));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Rune区切り文字が空の場合、ArgumentExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_RuneArraySeparators_EmptySeparators_ReturnsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Assert.Throws<ArgumentException>(() => source.SplitAnyEnumerable(Array.Empty<Rune>()));

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAnyEnumerable - いずれのRune区切り文字も存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_RuneArraySeparators_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { new Rune(','), new Rune(';') }));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Rune区切り文字でRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_RuneArraySeparators_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence(",a,,b;");

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { new Rune(','), new Rune(';') }, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Rune区切り文字で空のUtf8StringSequenceを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_RuneArraySeparators_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var source = Utf8StringSequence.Empty;

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(new[] { new Rune(',') }));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Rune区切り文字の結果へLINQのGroupByが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_RuneArraySeparators_LinqGroupBy_ReturnsGroupedResults()
        {
            // Arrange
            var source = CreateSequence("a,b;a");

            // Act
            var groups = source.SplitAnyEnumerable(new[] { new Rune(','), new Rune(';') })
                .GroupBy(x => x.ToString())
                .ToDictionary(g => g.Key, g => g.Count());

            // Assert
            Assert.Equal(2, groups.Count);
            Assert.Equal(2, groups["a"]);
            Assert.Equal(1, groups["b"]);
        }

        #endregion

        #region Utf8StringSequenceStringsSplitAnyEnumerable SplitAnyEnumerable(in this Utf8StringSequence source, scoped Utf8StringMultiSpan separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAnyEnumerable - 複数の文字列区切りを指定した場合、いずれかを区切りとして部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_MultipleSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a::b,c");
            Utf8StringMultiSpan separators = new(CreateMemory("::"), CreateMemory(","));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 先頭が一致する複数の文字列区切りを指定した場合、長い区切りが優先される (境界値)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_OverlappingSeparators_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a::b:c");
            Utf8StringMultiSpan separators = new(CreateMemory("::"), CreateMemory(":"));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 初期化されていない文字列区切り集合を指定した場合、ArgumentExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_DefaultSeparators_ReturnsArgumentException()
        {
            // Arrange
            var source = CreateSequence("a,b");

            // Act
            var exception = Assert.Throws<ArgumentException>(() => EnumerateWithDefaultSeparators(source));

            // Assert
            Assert.Equal("separators", exception.ParamName);
        }

        /// <summary>
        /// SplitAnyEnumerable - いずれの文字列区切りも存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");
            Utf8StringMultiSpan separators = new(CreateMemory("::"), CreateMemory(","));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字列区切りでRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,,,b");
            Utf8StringMultiSpan separators = new(CreateMemory(","));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字列区切りでTrimEntriesを指定した場合、各エントリの空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_TrimEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a :: b ");
            Utf8StringMultiSpan separators = new(CreateMemory("::"));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 複数セグメントにまたがる文字列区切りを指定した場合、正しく分割できる (境界値)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_SeparatorSpanningSegments_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateMultiSegmentSequence("a:", ":b", ",c");
            Utf8StringMultiSpan separators = new(CreateMemory("::"), CreateMemory(","));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字列区切りの結果へLINQのCount・First・Lastが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_LinqOperators_ReturnsExpectedResults()
        {
            // Arrange
            var source = CreateSequence("a::b,c");
            Utf8StringMultiSpan separators = new(CreateMemory("::"), CreateMemory(","));
            var enumerable = source.SplitAnyEnumerable(separators);

            // Act
            var count = enumerable.Count();
            var first = enumerable.First().ToString();
            var last = enumerable.Last().ToString();

            // Assert
            Assert.Equal(3, count);
            Assert.Equal("a", first);
            Assert.Equal("c", last);
        }

        /// <summary>
        /// SplitAnyEnumerable - 文字列区切りの結果がIEnumerable&lt;Utf8StringSequence&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_MultiSpanSeparators_ValidSource_ImplementsGenericEnumerable()
        {
            // Arrange
            var source = CreateSequence("a,b");
            Utf8StringMultiSpan separators = new(CreateMemory(","));

            // Act
            var enumerable = source.SplitAnyEnumerable(separators);

            // Assert
            Assert.IsType<Utf8StringSequenceStringsSplitAnyEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringSequence>>(enumerable);
        }

        #endregion

        #region Utf8StringSequenceSearchValuesSplitEnumerable SplitAnyEnumerable(in this Utf8StringSequence source, Utf8SearchValues separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesを指定した場合、いずれかを区切りとして部分文字列を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_MultipleValues_ReturnsSubstrings()
        {
            // Arrange
            var source = CreateSequence("a,b::c");
            var separators = new Utf8SearchValues(CreateMemory(","), CreateMemory("::"));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - 単一の値のみを含むUtf8SearchValuesを指定した場合、単一区切り文字と同じ結果になる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_SingleValue_ReturnsSameAsSplit()
        {
            // Arrange
            var source = CreateSequence("a,b,c");
            var separators = new Utf8SearchValues(CreateMemory(","));

            // Act
            var any = ToStrings(source.SplitAnyEnumerable(separators));
            var split = ToStrings(source.SplitEnumerable(','));

            // Assert
            Assert.Equal(split, any);
        }

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesのいずれの値も存在しない場合、元の文字列全体を単一の要素として返す (否定系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_SeparatorNotFound_ReturnsWholeSourceAsSingleEntry()
        {
            // Arrange
            var source = CreateSequence("abc");
            var separators = new Utf8SearchValues(CreateMemory(","), CreateMemory("::"));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators));

            // Assert
            Assert.Equal(new[] { "abc" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesでRemoveEmptyEntriesを指定した場合、空のエントリを除外する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_RemoveEmptyEntries_ReturnsNonEmptySubstrings()
        {
            // Arrange
            var source = CreateSequence("a,,b::c");
            var separators = new Utf8SearchValues(CreateMemory(","), CreateMemory("::"));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators, StringSplitOptions.RemoveEmptyEntries));

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesでTrimEntriesを指定した場合、各エントリの空白が除去される (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_TrimEntries_ReturnsTrimmedSubstrings()
        {
            // Arrange
            var source = CreateSequence(" a , b ");
            var separators = new Utf8SearchValues(CreateMemory(","));

            // Act
            var results = ToStrings(source.SplitAnyEnumerable(separators, StringSplitOptions.TrimEntries));

            // Assert
            Assert.Equal(new[] { "a", "b" }, results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesで空のUtf8StringSequenceを指定した場合、要素を返さない (境界値)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_EmptySource_ReturnsNoElements()
        {
            // Arrange
            var separators = new Utf8SearchValues(CreateMemory(","));

            // Act
            var results = ToStrings(Utf8StringSequence.Empty.SplitAnyEnumerable(separators));

            // Assert
            Assert.Empty(results);
        }

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesの結果へLINQのZipが適用できる (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_LinqZip_ReturnsPairedElements()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var separators = new Utf8SearchValues(CreateMemory(","));

            // Act
            var zipped = string.Join("|", source.SplitAnyEnumerable(separators).Zip(new[] { 1, 2 }, (part, index) => $"{part}{index}"));

            // Assert
            Assert.Equal("a1|b2", zipped);
        }

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesの同一の列挙可能オブジェクトを複数回列挙しても同一の結果を返す (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_MultipleEnumeration_ReturnsSameResults()
        {
            // Arrange
            var separators = new Utf8SearchValues(CreateMemory(","), CreateMemory("::"));
            var enumerable = CreateSequence("a,b::c").SplitAnyEnumerable(separators);

            // Act
            var first = ToStrings(enumerable);
            var second = ToStrings(enumerable);

            // Assert
            Assert.Equal(new[] { "a", "b", "c" }, first);
            Assert.Equal(first, second);
        }

        /// <summary>
        /// SplitAnyEnumerable - Utf8SearchValuesの結果がIEnumerable&lt;Utf8StringSequence&gt;を実装する (正常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_SearchValuesSeparators_ValidSource_ImplementsGenericEnumerable()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var separators = new Utf8SearchValues(CreateMemory(","));

            // Act
            var enumerable = source.SplitAnyEnumerable(separators);

            // Assert
            Assert.IsType<Utf8StringSequenceSearchValuesSplitEnumerable>(enumerable);
            Assert.IsAssignableFrom<IEnumerable<Utf8StringSequence>>(enumerable);
        }

        #endregion

        #region [Obsolete] Utf8StringSequenceCharsSplitAnyEnumerable SplitAnyEnumerable(this Utf8StringSequence source, string separators, StringSplitOptions options = StringSplitOptions.None)

        /// <summary>
        /// SplitAnyEnumerable - 廃止されたstringオーバーロードを呼び出すとNotSupportedExceptionが発生する (異常系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_StringSeparators_ObsoleteOverload_ReturnsNotSupportedException()
        {
            // Arrange
            var source = CreateSequence("a,b");
            var method = typeof(Utf8StringSequenceExpansions).GetMethod("SplitAnyEnumerable", [typeof(Utf8StringSequence), typeof(string), typeof(StringSplitOptions)]);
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
        /// SplitAnyEnumerable - 廃止されたstringオーバーロードはエラーレベルのObsolete属性が付与されているため、直接呼び出せない (否定系)
        /// </summary>
        [Fact]
        public void SplitAnyEnumerable_StringSeparators_ObsoleteOverload_IsMarkedAsError()
        {
            // Arrange
            var method = typeof(Utf8StringSequenceExpansions).GetMethod("SplitAnyEnumerable", [typeof(Utf8StringSequence), typeof(string), typeof(StringSplitOptions)]);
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
