// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringComparer をコレクションで使用した際の動作確認テスト
    /// </summary>
    public class Utf8StringComparerCollectionTests
    {
        #region Dictionary<Utf8StringSpan, int>

        /// <summary>
        /// Dictionary&lt;Utf8StringSpan, int&gt; - Ordinal 比較子で追加と検索が正しく動作するか
        /// </summary>
        [Fact]
        public void Dictionary_Utf8StringSpan_Ordinal_AddAndRetrieve_Correctly()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var key1 = Encoding.UTF8.GetBytes("hello");
            var key2 = Encoding.UTF8.GetBytes("world");
            dict.Add(key1, 1);
            dict.Add(key2, 2);

            // Act
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();
            var result1 = lookup[new Utf8StringSpan(key1)];
            var result2 = lookup[new Utf8StringSpan(key2)];

            // Assert
            Assert.Equal(1, result1);
            Assert.Equal(2, result2);
        }

        /// <summary>
        /// Dictionary&lt;Utf8StringSpan, int&gt; - Ordinal 比較子で大文字小文字を区別して追加
        /// </summary>
        [Fact]
        public void Dictionary_Utf8StringSpan_Ordinal_CaseSensitive_AddsSeparateEntries()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringSequence, int>(Utf8StringComparer.Ordinal);
            var keyLower = Encoding.UTF8.GetBytes("hello");
            var keyUpper = Encoding.UTF8.GetBytes("HELLO");

            // Act
            dict.Add(keyLower, 1);
            dict.Add(keyUpper, 2);

            // Assert
            Assert.Equal(2, dict.Count);
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();
            Assert.Equal(1, lookup[new Utf8StringSpan(keyLower)]);
            Assert.Equal(2, lookup[new Utf8StringSpan(keyUpper)]);
        }

        /// <summary>
        /// Dictionary&lt;Utf8StringSpan, int&gt; - CurrentCultureIgnoreCase 比較子で大文字小文字を無視
        /// </summary>
        [Fact]
        public void Dictionary_Utf8StringSpan_CurrentCultureIgnoreCase_IgnoresCase()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.CurrentCultureIgnoreCase);
            var keyLower = Encoding.UTF8.GetBytes("hello");
            var keyUpper = Encoding.UTF8.GetBytes("HELLO");

            // Act
            dict.Add(keyLower, 1);

            // 大文字で検索しても同じエントリが返される
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();
            var result = lookup[new Utf8StringSpan(keyUpper)];

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// Dictionary&lt;Utf8StringSpan, int&gt; - CurrentCultureIgnoreCase 比較子で追加と検索
        /// </summary>
        [Fact]
        public void Dictionary_Utf8StringSpan_CurrentCultureIgnoreCase_AddAndRetrieve_Correctly()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.CurrentCultureIgnoreCase);
            var key1 = Encoding.UTF8.GetBytes("hello");
            var key2 = Encoding.UTF8.GetBytes("world");
            dict.Add(key1, 1);
            dict.Add(key2, 2);

            // Act
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();
            var result1 = lookup[new Utf8StringSpan(key1)];
            var result2 = lookup[new Utf8StringSpan(key2)];

            // Assert
            Assert.Equal(1, result1);
            Assert.Equal(2, result2);
        }

        #endregion

        #region SortedDictionary<Utf8StringMemory, int>

        /// <summary>
        /// SortedDictionary&lt;Utf8StringMemory, int&gt; - Ordinal 比較子で追加と検索が正しく動作するか
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringMemory_Ordinal_AddAndRetrieve_Correctly()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var key1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("apple"));
            var key2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("banana"));
            var key3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cherry"));
            dict.Add(key1, 1);
            dict.Add(key2, 2);
            dict.Add(key3, 3);

            // Act
            var result1 = dict[key1];
            var result2 = dict[key2];
            var result3 = dict[key3];

            // Assert
            Assert.Equal(1, result1);
            Assert.Equal(2, result2);
            Assert.Equal(3, result3);
        }

        /// <summary>
        /// SortedDictionary&lt;Utf8StringMemory, int&gt; - Ordinal 比較子で順序が保たれる
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringMemory_Ordinal_MaintainsOrder()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var key3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("cherry"));
            var key1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("apple"));
            var key2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("banana"));
            dict.Add(key3, 3);
            dict.Add(key1, 1);
            dict.Add(key2, 2);

            // Act
            var keys = dict.Keys.ToList();

            // Assert
            Assert.Equal(3, keys.Count);
            Assert.Equal("apple", Encoding.UTF8.GetString(keys[0]._source.Span));
            Assert.Equal("banana", Encoding.UTF8.GetString(keys[1]._source.Span));
            Assert.Equal("cherry", Encoding.UTF8.GetString(keys[2]._source.Span));
        }

        /// <summary>
        /// SortedDictionary&lt;Utf8StringMemory, int&gt; - CurrentCultureIgnoreCase 比較子で大文字小文字を無視
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringMemory_CurrentCultureIgnoreCase_IgnoresCase()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.CurrentCultureIgnoreCase);
            var keyLower = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            var keyUpper = new Utf8StringMemory(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            dict.Add(keyLower, 1);

            // 大文字で検索しても同じエントリが返される
            var result = dict[keyUpper];

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// SortedDictionary&lt;Utf8StringMemory, int&gt; - CurrentCultureIgnoreCase 比較子で追加と検索
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringMemory_CurrentCultureIgnoreCase_AddAndRetrieve_Correctly()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.CurrentCultureIgnoreCase);
            var key1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("apple"));
            var key2 = new Utf8StringMemory(Encoding.UTF8.GetBytes("banana"));
            dict.Add(key1, 1);
            dict.Add(key2, 2);

            // Act
            var result1 = dict[key1];
            var result2 = dict[key2];

            // Assert
            Assert.Equal(1, result1);
            Assert.Equal(2, result2);
        }

        #endregion

        #region SortedDictionary<Utf8StringSequence, int>

        /// <summary>
        /// SortedDictionary&lt;Utf8StringSequence, int&gt; - Ordinal 比較子で追加と検索が正しく動作するか
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringSequence_Ordinal_AddAndRetrieve_Correctly()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringSequence, int>(Utf8StringComparer.Ordinal);
            var key1 = new Utf8StringSequence(Encoding.UTF8.GetBytes("apple"), 0, 5);
            var key2 = new Utf8StringSequence(Encoding.UTF8.GetBytes("banana"), 0, 6);
            var key3 = new Utf8StringSequence(Encoding.UTF8.GetBytes("cherry"), 0, 6);
            dict.Add(key1, 1);
            dict.Add(key2, 2);
            dict.Add(key3, 3);

            // Act
            var result1 = dict[key1];
            var result2 = dict[key2];
            var result3 = dict[key3];

            // Assert
            Assert.Equal(1, result1);
            Assert.Equal(2, result2);
            Assert.Equal(3, result3);
        }

        /// <summary>
        /// SortedDictionary&lt;Utf8StringSequence, int&gt; - Ordinal 比較子で順序が保たれる
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringSequence_Ordinal_MaintainsOrder()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringSequence, int>(Utf8StringComparer.Ordinal);
            var key3 = new Utf8StringSequence(Encoding.UTF8.GetBytes("cherry"), 0, 6);
            var key1 = new Utf8StringSequence(Encoding.UTF8.GetBytes("apple"), 0, 5);
            var key2 = new Utf8StringSequence(Encoding.UTF8.GetBytes("banana"), 0, 6);
            dict.Add(key3, 3);
            dict.Add(key1, 1);
            dict.Add(key2, 2);

            // Act
            var keys = dict.Keys.ToList();

            // Assert
            Assert.Equal(3, keys.Count);
            Assert.Equal("apple", Encoding.UTF8.GetString(keys[0]._source.FirstSpan));
            Assert.Equal("banana", Encoding.UTF8.GetString(keys[1]._source.FirstSpan));
            Assert.Equal("cherry", Encoding.UTF8.GetString(keys[2]._source.FirstSpan));
        }

        /// <summary>
        /// SortedDictionary&lt;Utf8StringSequence, int&gt; - CurrentCultureIgnoreCase 比較子で大文字小文字を無視
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringSequence_CurrentCultureIgnoreCase_IgnoresCase()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringSequence, int>(Utf8StringComparer.CurrentCultureIgnoreCase);
            var keyLower = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"), 0, 5);
            var keyUpper = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"), 0, 5);

            // Act
            dict.Add(keyLower, 1);

            // 大文字で検索しても同じエントリが返される
            var result = dict[keyUpper];

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// SortedDictionary&lt;Utf8StringSequence, int&gt; - CurrentCultureIgnoreCase 比較子で追加と検索
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringSequence_CurrentCultureIgnoreCase_AddAndRetrieve_Correctly()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringSequence, int>(Utf8StringComparer.CurrentCultureIgnoreCase);
            var key1 = new Utf8StringSequence(Encoding.UTF8.GetBytes("apple"), 0, 5);
            var key2 = new Utf8StringSequence(Encoding.UTF8.GetBytes("banana"), 0, 6);
            dict.Add(key1, 1);
            dict.Add(key2, 2);

            // Act
            var result1 = dict[key1];
            var result2 = dict[key2];

            // Assert
            Assert.Equal(1, result1);
            Assert.Equal(2, result2);
        }

        #endregion

        #region Edge Cases

        /// <summary>
        /// Dictionary - 空のキーで追加と検索
        /// </summary>
        [Fact]
        public void Dictionary_Utf8StringSpan_Ordinal_EmptyKey_AddAndRetrieve()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);

            // Act
            dict.Add(""u8.ToArray(), 42);
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();
            var result = lookup[Utf8StringSpan.Empty];

            // Assert
            Assert.Equal(42, result);
        }

        /// <summary>
        /// SortedDictionary - 空のキーで追加と検索
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringMemory_Ordinal_EmptyKey_AddAndRetrieve()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var emptyKey = Utf8StringMemory.Empty;

            // Act
            dict.Add(emptyKey, 42);
            var result = dict[emptyKey];

            // Assert
            Assert.Equal(42, result);
        }

        /// <summary>
        /// Dictionary - 複数のキーで追加と検索
        /// </summary>
        [Fact]
        public void Dictionary_Utf8StringSpan_Ordinal_MultipleKeys_AddAndRetrieve()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var keys = new[] { "alpha", "beta", "gamma", "delta", "epsilon" };
            for (int i = 0; i < keys.Length; i++)
            {
                dict.Add(Encoding.UTF8.GetBytes(keys[i]), i + 1);
            }

            // Act
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();
            var results = keys.Select(k => lookup[new Utf8StringSpan(Encoding.UTF8.GetBytes(k))]).ToList();

            // Assert
            Assert.Equal(keys.Length, results.Count);
            for (int i = 0; i < keys.Length; i++)
            {
                Assert.Equal(i + 1, results[i]);
            }
        }

        /// <summary>
        /// SortedDictionary - 複数のキーで追加と検索
        /// </summary>
        [Fact]
        public void SortedDictionary_Utf8StringMemory_Ordinal_MultipleKeys_AddAndRetrieve()
        {
            // Arrange
            var dict = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var keys = new[] { "alpha", "beta", "gamma", "delta", "epsilon" };
            for (int i = 0; i < keys.Length; i++)
            {
                dict.Add(new Utf8StringMemory(Encoding.UTF8.GetBytes(keys[i])), i + 1);
            }

            // Act
            var results = keys.Select(k => dict[new Utf8StringMemory(Encoding.UTF8.GetBytes(k))]).ToList();

            // Assert
            Assert.Equal(keys.Length, results.Count);
            for (int i = 0; i < keys.Length; i++)
            {
                Assert.Equal(i + 1, results[i]);
            }
        }

        #endregion

        // ==================================================================================
        // 以降は「プロダクションメソッドのシグネチャ単位」で領域を区切った
        // コレクション連携の複雑系テストです。
        // ==================================================================================

        #region テストヘルパー

        private static Utf8StringMemory Mem(string value) => new(Encoding.UTF8.GetBytes(value));

        private static Utf8StringSequence Seq(string value) => new(Encoding.UTF8.GetBytes(value));

        private static Utf8StringSpan SpanOf(string value) => new(Encoding.UTF8.GetBytes(value));

        private static string[] Names(IEnumerable<Utf8StringMemory> values) => [.. values.Select(v => v.ToString())];

        private static string[] NamesOfSequence(IEnumerable<Utf8StringSequence> values) => [.. values.Select(v => v.ToString())];

        /// <summary>
        /// 複数のセグメントに分割された Utf8StringSequence を生成します。
        /// </summary>
        private static Utf8StringSequence MultiSeq(params string[] parts)
        {
            Utf8StringSequenceSegment? first = null;
            Utf8StringSequenceSegment? last = null;
            foreach (var part in parts)
            {
                Utf8StringSequenceSegment segment = first is null ? new Utf8StringSequenceSegment(Mem(part)) : last!.Append(Mem(part));
                first ??= segment;
                last = segment;
            }

            return first is null ? Utf8StringSequence.Empty : new Utf8StringSequence(first, 0, last!, last!.Memory.Length);
        }

        #endregion

        #region public static Utf8StringComparer Ordinal { get; }

        /// <summary>
        /// Ordinal プロパティ - 2 回取得した比較子を同一のキー集合で使い回した場合、結果が一致する
        /// （概要コメントの「内部状態を持たず自由に共有できる」の意図の確認）
        /// </summary>
        [Fact]
        public void Ordinal_GetTwoInstances_UsedWithSameKeySet_ReturnsIdenticalResults()
        {
            // Arrange
            var first = Utf8StringComparer.Ordinal;
            var second = Utf8StringComparer.Ordinal;
            var keys = new[] { "", "a", "A", "ab", "hello", "HELLO", "\u3042", "z" };

            // Act & Assert
            Assert.NotSame(first, second);
            foreach (var x in keys)
            {
                foreach (var y in keys)
                {
                    Assert.Equal(Math.Sign(first.Compare(Mem(x), Mem(y))), Math.Sign(second.Compare(Mem(x), Mem(y))));
                    Assert.Equal(first.Equals(Mem(x), Mem(y)), second.Equals(Mem(x), Mem(y)));
                }
                Assert.Equal(first.GetHashCode(Mem(x)), second.GetHashCode(Mem(x)));
            }
        }

        /// <summary>
        /// Ordinal 比較子 - 同一インスタンスを 2 つの Dictionary で共有し、追加と参照を交互に行なった場合、各辞書が正しい値を保持する
        /// </summary>
        [Fact]
        public void Ordinal_SharedByTwoDictionaries_InterleavedAddAndLookup_ReturnsEachValue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var left = new Dictionary<Utf8StringMemory, int>(comparer);
            var right = new Dictionary<Utf8StringMemory, int>(comparer);

            // Act
            left.Add(Mem("left"), 1);
            right.Add(Mem("right"), 2);
            left[Mem("LEFT")] = 3;
            right[Mem("RIGHT")] = 4;

            // Assert
            Assert.Equal(2, left.Count);
            Assert.Equal(2, right.Count);
            Assert.Equal(1, left[Mem("left")]);
            Assert.Equal(3, left[Mem("LEFT")]);
            Assert.Equal(2, right[Mem("right")]);
            Assert.Equal(4, right[Mem("RIGHT")]);
        }

        /// <summary>
        /// Ordinal 比較子 - マルチバイト UTF-8 をキーにした Dictionary で、完全一致でのみ取得できる
        /// </summary>
        [Fact]
        public void Ordinal_DictionaryWithMultiByteUtf8Keys_RetrievesOnlyByExactByteSequence()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, string>(Utf8StringComparer.Ordinal)
            {
                [Mem("\u3042\u3044\u3046")] = "hiragana",
                [Mem("\u6F22\u5B57")] = "kanji",
                [Mem("\U0001F600")] = "emoji"
            };

            // Act & Assert
            Assert.Equal(3, dict.Count);
            Assert.Equal("hiragana", dict[Mem("\u3042\u3044\u3046")]);
            Assert.Equal("kanji", dict[Mem("\u6F22\u5B57")]);
            Assert.Equal("emoji", dict[Mem("\U0001F600")]);
            Assert.False(dict.ContainsKey(Mem("\u3042\u3044")));
            Assert.False(dict.ContainsKey(Mem("\u3042\u3046")));
        }

        /// <summary>
        /// Ordinal 比較子 - 大文字・小文字・全角が混在するキーを SortedDictionary でバイト順に並べた場合、カルチャ順と異なる順序になる
        /// </summary>
        [Fact]
        public void Ordinal_SortedDictionaryWithMixedCaseAndFullWidthKeys_OrdersByRawUtf8Bytes()
        {
            // Arrange
            var sorted = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var keys = new[] { "apple", "\uFF21", "zoo", "Banana", "Zebra" };
            for (int i = 0; i < keys.Length; i++)
            {
                sorted.Add(Mem(keys[i]), i);
            }

            // Act
            var actual = Names(sorted.Keys);

            // Assert
            Assert.Equal(new[] { "Banana", "Zebra", "apple", "zoo", "\uFF21" }, actual);
            Assert.NotEqual(new[] { "\uFF21", "apple", "Banana", "zoo", "Zebra" }, actual);
        }

        #endregion

        #region public static Utf8StringComparer OrdinalIgnoreCase { get; }

        /// <summary>
        /// OrdinalIgnoreCase 比較子 - 大文字小文字のみ異なる ASCII キーを HashSet に追加した場合、1 件に集約される
        /// </summary>
        [Fact]
        public void OrdinalIgnoreCase_HashSetWithAsciiCaseVariants_KeepsSingleEntry()
        {
            // Arrange
            var set = new HashSet<Utf8StringMemory>(Utf8StringComparer.OrdinalIgnoreCase);

            // Act
            var added = new[] { "hello", "HELLO", "Hello", "hElLo" }.Select(k => set.Add(Mem(k))).ToList();

            // Assert
            Assert.Single(set);
            Assert.Equal(new[] { true, false, false, false }, added);
            Assert.Contains(Mem("HELLO"), set);
        }

        /// <summary>
        /// OrdinalIgnoreCase 比較子 - Dictionary の代替ルックアップで大文字小文字が異なるスパンを指定した場合、登録値を取得できる
        /// </summary>
        [Fact]
        public void OrdinalIgnoreCase_DictionaryAlternateLookupWithDifferentCase_ReturnsRegisteredValue()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.OrdinalIgnoreCase) { [Mem("Alpha")] = 1 };
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();

            // Act
            var upper = lookup[SpanOf("ALPHA")];
            var mixed = lookup[SpanOf("aLpHa")];
            var found = lookup.TryGetValue(SpanOf("alpha"), out int value);
            var missing = lookup.ContainsKey(SpanOf("beta"));

            // Assert
            Assert.Equal(1, upper);
            Assert.Equal(1, mixed);
            Assert.True(found);
            Assert.Equal(1, value);
            Assert.False(missing);
        }

        /// <summary>
        /// OrdinalIgnoreCase 比較子 - SortedDictionary に大文字小文字のみ異なるキーを追加した場合、同一キーとして 1 件になる
        /// </summary>
        [Fact]
        public void OrdinalIgnoreCase_SortedDictionaryWithCaseVariants_CollapsesIntoSingleKey()
        {
            // Arrange
            var sorted = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.OrdinalIgnoreCase);

            // Act
            sorted.Add(Mem("Apple"), 1);
            sorted[Mem("APPLE")] = 2;
            sorted[Mem("apple")] = 3;
            sorted.Add(Mem("banana"), 4);

            // Assert
            Assert.Equal(2, sorted.Count);
            Assert.Equal(3, sorted[Mem("Apple")]);
            Assert.Equal(new[] { "Apple", "banana" }, Names(sorted.Keys));
        }

        /// <summary>
        /// OrdinalIgnoreCase 比較子 - 大文字小文字のみ異なるキーのハッシュコードが一致する
        /// </summary>
        [Fact]
        public void OrdinalIgnoreCase_GetHashCodeForCaseVariants_ReturnsSameHash()
        {
            // Arrange
            var comparer = Utf8StringComparer.OrdinalIgnoreCase;
            var pairs = new[] { ("hello", "HELLO"), ("a", "A"), ("Key", "KEY"), ("Status200", "STATUS200") };

            // Act & Assert
            foreach (var (lower, upper) in pairs)
            {
                Assert.Equal(comparer.GetHashCode(Mem(lower)), comparer.GetHashCode(Mem(upper)));
                Assert.True(comparer.Equals(Mem(lower), Mem(upper)));
                Assert.Equal(0, comparer.Compare(Mem(lower), Mem(upper)));
            }
        }

        /// <summary>
        /// OrdinalIgnoreCase 比較子 - 前半が同一で後半のみ異なる文字列を比較した場合、0 以外を返す
        /// </summary>
        /// <remarks>
        /// Utf8StringComparerOrdinalIgnoreCase.CreateSortKey は ToUpperInvariant の戻り値を
        /// そのままソートキーのバイト数として返すと、キーが半分 truncated され
        /// "ab" と "ac" が等しくなってしまう回帰を防止するテスト。
        /// </remarks>
        [Fact]
        public void OrdinalIgnoreCase_CompareStringsDifferingInSecondHalf_ReturnsNonZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.OrdinalIgnoreCase;
            var sorted = new SortedDictionary<Utf8StringMemory, int>(comparer);

            // Act
            sorted.Add(Mem("ab"), 1);
            sorted.Add(Mem("ac"), 2);
            var compare = comparer.Compare(Mem("hello"), Mem("help!"));
            var equals = comparer.Equals(Mem("ab"), Mem("ac"));

            // Assert
            Assert.True(compare < 0);
            Assert.False(equals);
            Assert.Equal(2, sorted.Count);
            Assert.Equal(new[] { "ab", "ac" }, Names(sorted.Keys));
        }

        #endregion

        #region public static Utf8StringComparer InvariantCulture { get; }

        /// <summary>
        /// InvariantCulture 比較子 -ウムラウト付き文字と ASCII が混在するキーを SortedDictionary で文化順に並べた場合、バイト順とは異なる順序になる
        /// </summary>
        [Fact]
        public void InvariantCulture_SortedDictionaryWithUmlautAndAsciiKeys_OrdersCultureSensitively()
        {
            // Arrange
            var sorted = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.InvariantCulture);
            var keys = new[] { "zebra", "apple", "\u00E4pple", "Banana" };
            for (int i = 0; i < keys.Length; i++)
            {
                sorted.Add(Mem(keys[i]), i);
            }

            // Act
            var actual = Names(sorted.Keys);

            // Assert
            Assert.Equal(new[] { "apple", "\u00E4pple", "Banana", "zebra" }, actual);
            Assert.NotEqual(new[] { "Banana", "apple", "zebra", "\u00E4pple" }, actual);
        }

        /// <summary>
        /// InvariantCulture 比較子 - 大文字小文字のみ異なるキーを Dictionary に追加した場合、別々のエントリとして保持される
        /// </summary>
        [Fact]
        public void InvariantCulture_DictionaryWithDifferentCaseKeys_KeepsSeparateEntries()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.InvariantCulture);

            // Act
            dict.Add(Mem("Key"), 1);
            dict.Add(Mem("KEY"), 2);
            dict.Add(Mem("kEy"), 3);

            // Assert
            Assert.Equal(3, dict.Count);
            Assert.Equal(1, dict[Mem("Key")]);
            Assert.Equal(2, dict[Mem("KEY")]);
            Assert.Equal(3, dict[Mem("kEy")]);
            Assert.False(dict.ContainsKey(Mem("key")));
        }

        /// <summary>
        /// InvariantCulture 比較子 - Unicode 正規化形式が異なるキーと大文字小文字が異なるキーを HashSet に追加した場合、正規化差は集約し大小文字差は別要素となる
        /// </summary>
        [Fact]
        public void InvariantCulture_HashSetWithNormalizedAndCaseVariantKeys_CollapsesNormalizationDifferenceOnly()
        {
            // Arrange
            var set = new HashSet<Utf8StringMemory>(Utf8StringComparer.InvariantCulture);

            // Act
            var composed = set.Add(Mem("caf\u00E9"));
            var decomposed = set.Add(Mem("cafe\u0301"));
            var upper = set.Add(Mem("CAFE"));

            // Assert
            Assert.True(composed);
            Assert.False(decomposed);
            Assert.True(upper);
            Assert.Equal(2, set.Count);
            Assert.Contains(Mem("cafe\u0301"), set, Utf8StringComparer.InvariantCulture);
            Assert.DoesNotContain(Mem("cafe"), set, Utf8StringComparer.InvariantCulture);
        }

        /// <summary>
        /// InvariantCulture 比較子 - 空キーと空でないキーを SortedDictionary に追加した場合、空キーが最初に並ぶ (境界値)
        /// </summary>
        [Fact]
        public void InvariantCulture_SortedDictionaryWithEmptyKeyAndNonEmptyKey_EmptyKeySortsFirst()
        {
            // Arrange
            var sorted = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.InvariantCulture);

            // Act
            sorted.Add(Mem("b"), 1);
            sorted.Add(Mem("a"), 2);
            sorted.Add(Utf8StringMemory.Empty, 3);

            // Assert
            Assert.Equal(3, sorted.Count);
            Assert.Equal(new[] { "", "a", "b" }, Names(sorted.Keys));
            Assert.Equal(3, sorted[Utf8StringMemory.Empty]);
            Assert.Equal(-1, Utf8StringComparer.InvariantCulture.Compare(Utf8StringMemory.Empty, Mem("a")));
            Assert.Equal(1, Utf8StringComparer.InvariantCulture.Compare(Mem("a"), Utf8StringMemory.Empty));
        }

        #endregion

        #region public static Utf8StringComparer InvariantCultureIgnoreCase { get; }

        /// <summary>
        /// InvariantCultureIgnoreCase 比較子 - 大文字小文字が異なるキーで Dictionary に登録・取得を繰り返した場合、常に同一エントリに到達する
        /// </summary>
        [Fact]
        public void InvariantCultureIgnoreCase_DictionaryWithCaseVariants_RetrievesSameEntryAcrossCase()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.InvariantCultureIgnoreCase);

            // Act
            dict.Add(Mem("ContentType"), 1);
            dict[Mem("CONTENTTYPE")] = 2;
            dict[Mem("contentType")] = 3;

            // Assert
            Assert.Single(dict);
            Assert.True(dict.ContainsKey(Mem("CONTENTTYPE")));
            Assert.Equal(3, dict[Mem("contenttype")]);
            Assert.False(dict.ContainsKey(Mem("content")));
        }

        /// <summary>
        /// InvariantCultureIgnoreCase 比較子 - 記号の有無だけが異なるキーは文化順でも別キーとなるため、SortedDictionary で 2 エントリ保持される
        /// </summary>
        [Fact]
        public void InvariantCultureIgnoreCase_SortedDictionaryWithSymbolDifference_KeepsTwoEntries()
        {
            // Arrange
            var sorted = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.InvariantCultureIgnoreCase);

            // Act
            sorted.Add(Mem("x-y"), 1);
            sorted.Add(Mem("xy"), 2);

            // Assert
            Assert.Equal(2, sorted.Count);
            Assert.False(Utf8StringComparer.InvariantCultureIgnoreCase.Equals(Mem("x-y"), Mem("xy")));
            Assert.NotEqual(Utf8StringComparer.InvariantCultureIgnoreCase.GetHashCode(Mem("x-y")), Utf8StringComparer.InvariantCultureIgnoreCase.GetHashCode(Mem("xy")));
        }

        /// <summary>
        /// InvariantCultureIgnoreCase 比較子 - キー総当りの比較結果が StringComparer.InvariantCultureIgnoreCase と一致する
        /// </summary>
        [Fact]
        public void InvariantCultureIgnoreCase_CompareOverKeyCorpus_MatchesStringComparerInvariantCultureIgnoreCase()
        {
            // Arrange
            var comparer = Utf8StringComparer.InvariantCultureIgnoreCase;
            var reference = StringComparer.FromComparison(StringComparison.InvariantCultureIgnoreCase);
            var keys = new[] { "", "a", "A", "ab", "AB", "abc", "hello", "HELLO", "z", "apple", "Apple", "\u00E4", "\u00C4", "9", "10" };

            // Act & Assert
            foreach (var x in keys)
            {
                foreach (var y in keys)
                {
                    Assert.Equal(Math.Sign(reference.Compare(x, y)), Math.Sign(comparer.Compare(Mem(x), Mem(y))));
                    Assert.Equal(reference.Equals(x, y), comparer.Equals(Mem(x), Mem(y)));
                }
            }
        }

        /// <summary>
        /// InvariantCultureIgnoreCase 比較子 - SortedSet に大小文字違いと重複を混在させて追加した場合、順序付きで重複除去される
        /// </summary>
        [Fact]
        public void InvariantCultureIgnoreCase_SortedSetWithCaseVariantDuplicates_RemovesDuplicatesAndSorts()
        {
            // Arrange
            var set = new SortedSet<Utf8StringMemory>(Utf8StringComparer.InvariantCultureIgnoreCase);

            // Act
            foreach (var key in new[] { "Banana", "apple", "CHERRY", "apple", "BANANA", "cherry", "apple" })
            {
                set.Add(Mem(key));
            }

            // Assert
            Assert.Equal(new[] { "apple", "Banana", "CHERRY" }, Names(set));
        }

        #endregion

        #region public static Utf8StringComparer CurrentCulture { get; }

        /// <summary>
        /// CurrentCulture 比較子 - ASCII キーを Dictionary に追加し、完全一致でのみ取得できる (実行環境のカルチャに依存しない範囲で検証)
        /// </summary>
        [Fact]
        public void CurrentCulture_DictionaryWithAsciiKeys_AddRetrieveAndMiss()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, string>(Utf8StringComparer.CurrentCulture);

            // Act
            dict.Add(Mem("GET"), "read");
            dict.Add(Mem("POST"), "write");

            // Assert
            Assert.Equal(2, dict.Count);
            Assert.Equal("read", dict[Mem("GET")]);
            Assert.Equal("write", dict[Mem("POST")]);
            Assert.False(dict.ContainsKey(Mem("get")));
            Assert.False(dict.ContainsKey(Mem("PUT")));
        }

        /// <summary>
        /// CurrentCulture 比較子 - ASCII キーの SortedDictionary での順序が StringComparer.CurrentCulture と一致する
        /// </summary>
        [Fact]
        public void CurrentCulture_SortedDictionaryWithAsciiKeys_OrdersLikeStringComparer()
        {
            // Arrange
            var sorted = new SortedDictionary<Utf8StringMemory, int>(Utf8StringComparer.CurrentCulture);
            var keys = new[] { "delta", "Alpha", "charlie", "bravo", "ALPHA" };
            for (int i = 0; i < keys.Length; i++)
            {
                sorted.Add(Mem(keys[i]), i);
            }

            // Act
            var actual = Names(sorted.Keys);
            var expected = keys.OrderBy(k => k, StringComparer.CurrentCulture).ToArray();

            // Assert
            Assert.Equal(expected, actual);
            Assert.Equal(5, sorted.Count);
        }

        #endregion

        #region public static Utf8StringComparer CurrentCultureIgnoreCase { get; }

        /// <summary>
        /// CurrentCultureIgnoreCase 比較子 - 大文字小文字のみ異なる ASCII キーを HashSet に追加した場合、1 件に集約される
        /// </summary>
        [Fact]
        public void CurrentCultureIgnoreCase_HashSetWithAsciiCaseVariants_KeepsSingleEntry()
        {
            // Arrange
            var set = new HashSet<Utf8StringMemory>(Utf8StringComparer.CurrentCultureIgnoreCase);

            // Act
            var results = new[] { "status", "STATUS", "Status" }.Select(k => set.Add(Mem(k))).ToList();

            // Assert
            Assert.Single(set);
            Assert.Equal(new[] { true, false, false }, results);
            Assert.Contains(Mem("STATUS"), set, Utf8StringComparer.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// CurrentCultureIgnoreCase 比較子 - 同一インスタンスを Dictionary と SortedDictionary で共有し、両方で同一の判定が得られる
        /// </summary>
        [Fact]
        public void CurrentCultureIgnoreCase_SharedByDictionaryAndSortedDictionary_ReturnsConsistentResults()
        {
            // Arrange
            var comparer = Utf8StringComparer.CurrentCultureIgnoreCase;
            var dict = new Dictionary<Utf8StringMemory, int>(comparer);
            var sorted = new SortedDictionary<Utf8StringMemory, int>(comparer);

            // Act
            dict.Add(Mem("Alpha"), 1);
            sorted.Add(Mem("ALPHA"), 2);
            dict.Add(Mem("beta"), 3);
            sorted.Add(Mem("Beta"), 4);

            // Assert
            Assert.Equal(1, dict[Mem("alpha")]);
            Assert.Equal(2, sorted[Mem("alpha")]);
            Assert.Equal(3, dict[Mem("BETA")]);
            Assert.Equal(4, sorted[Mem("bEtA")]);
            Assert.Equal(0, comparer.Compare(Mem("Alpha"), Mem("ALPHA")));
            Assert.True(comparer.Equals(Mem("Alpha"), Mem("ALPHA")));
        }

        #endregion

        #region public static Utf8StringComparer Create(CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - Ordinal オプションを指定した場合、カルチャに依存しないバイト順で比較する
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndOrdinalOptions_ReturnsComparerWithoutCultureBehavior()
        {
            // Arrange
            var comparer = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, CompareOptions.Ordinal);
            var sorted = new SortedDictionary<Utf8StringMemory, int>(comparer);
            var keys = new[] { "apple", "Banana", "\u00E4pple", "Zebra" };
            for (int i = 0; i < keys.Length; i++)
            {
                sorted.Add(Mem(keys[i]), i);
            }

            // Act
            var actual = Names(sorted.Keys);

            // Assert
            Assert.Equal(new[] { "Banana", "Zebra", "apple", "\u00E4pple" }, actual);
            Assert.True(comparer.Compare(Mem("a"), Mem("B")) > 0);
            Assert.False(comparer.Equals(Mem("a"), Mem("A")));
        }

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - OrdinalIgnoreCase オプションを指定した場合、大文字小文字を無視したバイト順で比較する
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndOrdinalIgnoreCaseOptions_ReturnsComparerIgnoringCase()
        {
            // Arrange
            var comparer = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, CompareOptions.OrdinalIgnoreCase);
            var set = new HashSet<Utf8StringMemory>(comparer);

            // Act
            var results = new[] { "key", "KEY", "Key", "value" }.Select(k => set.Add(Mem(k))).ToList();

            // Assert
            Assert.Equal(2, set.Count);
            Assert.Equal(new[] { true, false, false, true }, results);
            Assert.Equal(0, comparer.Compare(Mem("key"), Mem("KEY")));
        }

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - IgnoreSymbols を指定した場合、記号の有無だけが異なるキーが Dictionary で同一キーになる
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndIgnoreSymbolsOptions_DictionaryTreatsHyphenAsIgnorable()
        {
            // Arrange
            var comparer = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, CompareOptions.IgnoreSymbols);
            var dict = new Dictionary<Utf8StringMemory, int>(comparer);

            // Act
            dict.Add(Mem("a-b"), 1);
            dict[Mem("ab")] = 2;

            // Assert
            Assert.Single(dict);
            Assert.Equal(2, dict[Mem("a-b")]);
            Assert.True(comparer.Equals(Mem("a-b"), Mem("ab")));
            Assert.Equal(comparer.GetHashCode(Mem("a-b")), comparer.GetHashCode(Mem("ab")));
        }

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - IgnoreWidth を指定した場合、全角と半角が HashSet で同一要素になる
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndIgnoreWidthOptions_HashSetTreatsFullWidthAndHalfWidthAsEqual()
        {
            // Arrange
            var comparer = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, CompareOptions.IgnoreWidth);
            var set = new HashSet<Utf8StringMemory>(comparer);

            // Act
            var fullWidth = set.Add(Mem("\uFF21\uFF22"));
            var halfWidth = set.Add(Mem("AB"));
            var katakanaHalf = set.Add(Mem("\uFF76"));
            var katakanaFull = set.Add(Mem("\u30AB"));

            // Assert
            Assert.True(fullWidth);
            Assert.False(halfWidth);
            Assert.True(katakanaHalf);
            Assert.False(katakanaFull);
            Assert.Equal(2, set.Count);
        }

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - NumericOrdering を指定した場合、数字を含むキーが数値順で並ぶ
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndNumericOrderingOptions_SortedDictionaryOrdersEmbeddedNumbersNumerically()
        {
            // Arrange
            var numeric = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, CompareOptions.NumericOrdering);
            var plain = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, CompareOptions.None);
            var sorted = new SortedDictionary<Utf8StringMemory, int>(numeric);

            // Act
            foreach (var key in new[] { "item10", "item9", "item1" })
            {
                sorted.Add(Mem(key), 0);
            }

            // Assert
            Assert.Equal(new[] { "item1", "item9", "item10" }, Names(sorted.Keys));
            Assert.True(numeric.Compare(Mem("item9"), Mem("item10")) < 0);
            Assert.True(plain.Compare(Mem("item9"), Mem("item10")) > 0);
        }

        #endregion

        #region public static Utf8StringComparer Create(CompareInfo compareInfo, bool ignoreCase)

        /// <summary>
        /// Create(CompareInfo, bool) - ignoreCase に true を指定した場合、Dictionary のキーが大文字小文字を無視して一致する
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndTrue_DictionaryIgnoresCase()
        {
            // Arrange
            var comparer = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, true);
            var dict = new Dictionary<Utf8StringMemory, int>(comparer);

            // Act
            dict.Add(Mem("Accept"), 1);
            dict[Mem("ACCEPT")] = 2;

            // Assert
            Assert.Single(dict);
            Assert.Equal(2, dict[Mem("accept")]);
        }

        /// <summary>
        /// Create(CompareInfo, bool) - ignoreCase に false を指定した場合、Dictionary のキーが大文字小文字を区別して別エントリになる
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndFalse_DictionaryRespectsCase()
        {
            // Arrange
            var comparer = Utf8StringComparer.Create(CultureInfo.InvariantCulture.CompareInfo, false);
            var dict = new Dictionary<Utf8StringMemory, int>(comparer);

            // Act
            dict.Add(Mem("Accept"), 1);
            dict.Add(Mem("ACCEPT"), 2);

            // Assert
            Assert.Equal(2, dict.Count);
            Assert.Equal(1, dict[Mem("Accept")]);
            Assert.Equal(2, dict[Mem("ACCEPT")]);
        }

        /// <summary>
        /// Create(CompareInfo, bool) - 真偽値で生成した比較子が CompareOptions 版と同一の判定結果を返す
        /// </summary>
        [Fact]
        public void Create_CompareInfoAndBool_ReturnsSameResultsAsOptionsOverload()
        {
            // Arrange
            var info = CultureInfo.InvariantCulture.CompareInfo;
            var keys = new[] { "", "a", "A", "ab", "AB", "z", "\u00E4", "9" };
            var cases = new[] { (Flag: true, Options: CompareOptions.IgnoreCase), (Flag: false, Options: CompareOptions.None) };

            // Act & Assert
            foreach (var (flag, options) in cases)
            {
                var boolComparer = Utf8StringComparer.Create(info, flag);
                var optionComparer = Utf8StringComparer.Create(info, options);
                foreach (var x in keys)
                {
                    Assert.Equal(optionComparer.GetHashCode(Mem(x)), boolComparer.GetHashCode(Mem(x)));
                    foreach (var y in keys)
                    {
                        Assert.Equal(Math.Sign(optionComparer.Compare(Mem(x), Mem(y))), Math.Sign(boolComparer.Compare(Mem(x), Mem(y))));
                        Assert.Equal(optionComparer.Equals(Mem(x), Mem(y)), boolComparer.Equals(Mem(x), Mem(y)));
                    }
                }
            }
        }

        #endregion

        #region public static Utf8StringComparer FromComparison(StringComparison comparisonType)

        /// <summary>
        /// FromComparison(StringComparison) - 定義済みの全値で生成した比較子が StringComparer と同じ順序・同一判定を返す
        /// </summary>
        [Fact]
        public void FromComparison_AllDefinedValues_ReturnsComparerMatchingStringComparer()
        {
            // Arrange
            var comparisons = new[]
            {
                StringComparison.Ordinal,
                StringComparison.OrdinalIgnoreCase,
                StringComparison.InvariantCulture,
                StringComparison.InvariantCultureIgnoreCase,
                StringComparison.CurrentCulture,
                StringComparison.CurrentCultureIgnoreCase
            };
            var keys = new[] { "", "a", "A", "ab", "AB", "abc", "hello", "HELLO", "z", "apple", "Apple", "\u00E4", "9", "10" };

            // Act & Assert
            foreach (var comparison in comparisons)
            {
                var comparer = Utf8StringComparer.FromComparison(comparison);
                var reference = StringComparer.FromComparison(comparison);
                foreach (var x in keys)
                {
                    foreach (var y in keys)
                    {
                        Assert.Equal(Math.Sign(reference.Compare(x, y)), Math.Sign(comparer.Compare(Mem(x), Mem(y))));
                        Assert.Equal(reference.Equals(x, y), comparer.Equals(Mem(x), Mem(y)));
                    }
                }
            }
        }

        /// <summary>
        /// FromComparison(StringComparison) - 定義されていない値を指定した場合、ArgumentOutOfRangeException が発生する
        /// </summary>
        [Fact]
        public void FromComparison_UndefinedValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var unsupported = (StringComparison)99;

            // Act & Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Utf8StringComparer.FromComparison(unsupported));
            Assert.Equal("comparison", exception.ParamName);
        }

        /// <summary>
        /// FromComparison(StringComparison) - OrdinalIgnoreCase で生成した比較子を SortedSet で使用した場合、大文字小文字違いが重複除去される
        /// </summary>
        [Fact]
        public void FromComparison_OrdinalIgnoreCase_SortedSetRemovesCaseVariantDuplicates()
        {
            // Arrange
            var set = new SortedSet<Utf8StringMemory>(Utf8StringComparer.FromComparison(StringComparison.OrdinalIgnoreCase));

            // Act
            foreach (var key in new[] { "Zulu", "alpha", "ALPHA", "Mike", "zulu" })
            {
                set.Add(Mem(key));
            }

            // Assert
            Assert.Equal(new[] { "alpha", "Mike", "Zulu" }, Names(set));
        }

        #endregion

        #region public int Compare(object? x, object? y)

        /// <summary>
        /// Compare(object, object) - ボックス化された Utf8StringMemory をキーにした SortedList がカルチャ順でキーを並べる
        /// </summary>
        [Fact]
        public void Compare_BoxedUtf8StringMemory_SortedListOrdersKeysCultureSensitively()
        {
            // Arrange
            var list = new SortedList(Utf8StringComparer.InvariantCultureIgnoreCase);

            // Act
            list.Add(Mem("Banana"), 1);
            list.Add(Mem("apple"), 2);
            list.Add(Mem("CHERRY"), 3);

            // Assert
            Assert.Equal(new[] { "apple", "Banana", "CHERRY" }, list.Keys.Cast<object>().Select(k => ((Utf8StringMemory)k).ToString()).ToArray());
            Assert.Equal(2, list[Mem("APPLE")]);
        }

        /// <summary>
        /// Compare(object, object) - 大文字小文字のみ異なるボックス化済みキーを SortedList に追加した場合、ArgumentException が発生する
        /// </summary>
        [Fact]
        public void Compare_BoxedUtf8StringMemoryWithCaseVariantKey_SortedListThrowsArgumentException()
        {
            // Arrange
            var list = new SortedList(Utf8StringComparer.InvariantCultureIgnoreCase);
            list.Add(Mem("apple"), 1);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => list.Add(Mem("APPLE"), 2));
            Assert.Single(list);
        }

        /// <summary>
        /// Compare(object, object) - ボックス化された Utf8StringSequence の配列を Array.Sort でバイト順に並べ替える
        /// </summary>
        [Fact]
        public void Compare_BoxedUtf8StringSequence_ArraySortOrdersSequences()
        {
            // Arrange
            object[] items = [Seq("delta"), Seq("Alpha"), Seq("charlie"), Seq("bravo")];

            // Act
            Array.Sort(items, Utf8StringComparer.Ordinal);

            // Assert
            Assert.Equal(new[] { "Alpha", "bravo", "charlie", "delta" }, items.Select(item => item.ToString()!).ToArray());
        }

        /// <summary>
        /// Compare(object, object) - 両方の引数が null の場合、0 を返す
        /// </summary>
        [Fact]
        public void Compare_BothNull_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object? first = null;
            object? second = null;

            // Act
            var result = comparer.Compare(first, second);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Compare(object, object) - 片方だけが null の場合、ArgumentException が発生する
        /// </summary>
        [Fact]
        public void Compare_OneNullAndSupportedType_ThrowsArgumentException()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object memory = Mem("key");

            // Act & Assert
            Assert.Equal("x", Assert.Throws<ArgumentException>(() => comparer.Compare(null, memory)).ParamName);
            Assert.Throws<ArgumentException>(() => comparer.Compare(memory, null));
        }

        /// <summary>
        /// Compare(object, object) - 型が一致しないサポート型 (Memory と Sequence) を指定した場合、ArgumentException が発生する
        /// </summary>
        [Fact]
        public void Compare_BoxedMismatchedSupportedTypes_ThrowsArgumentException()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object memory = Mem("key");
            object sequence = Seq("key");

            // Act & Assert
            Assert.Equal("x", Assert.Throws<ArgumentException>(() => comparer.Compare(memory, sequence)).ParamName);
            Assert.Equal("x", Assert.Throws<ArgumentException>(() => comparer.Compare(sequence, memory)).ParamName);
        }

        /// <summary>
        /// Compare(object, object) - サポートされていない型を指定した場合、ArgumentException が発生する
        /// </summary>
        [Fact]
        public void Compare_UnsupportedBoxedTypes_ThrowsArgumentException()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object text = string.Concat("a", "b");
            object otherText = string.Concat("a", "c");
            object unsupported = new();
            object otherUnsupported = new();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => comparer.Compare(text, otherText));
            Assert.Throws<ArgumentException>(() => comparer.Compare(unsupported, otherUnsupported));
        }

        #endregion

        #region public new bool Equals(object? x, object? y)

        /// <summary>
        /// Equals(object, object) - Hashtable で大文字小文字のみ異なるボックス化済みキーが同一キーとして扱われる
        /// </summary>
        [Fact]
        public void Equals_BoxedUtf8StringMemory_HashtableTreatsCaseVariantsAsSameKey()
        {
            // Arrange
            var table = new Hashtable(Utf8StringComparer.OrdinalIgnoreCase);

            // Act
            table.Add(Mem("Key"), 1);
            table[Mem("KEY")] = 2;
            table[Mem("kEy")] = 3;

            // Assert
            Assert.Single(table);
            Assert.Equal(3, table[Mem("key")]);
        }

        /// <summary>
        /// Equals(object, object) - 内容が同じでも型が異なるボックス化済みキーは一致しない
        /// </summary>
        [Fact]
        public void Equals_BoxedMemoryAndSequenceWithSameContent_ReturnsFalse()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object memory = Mem("key");
            object sequence = Seq("key");

            // Act
            var result = comparer.Equals(memory, sequence);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Equals(object, object) - 両方が null のときは true、片方だけ null のときは false を返す
        /// </summary>
        [Fact]
        public void Equals_NullCombinations_ReturnsExpectedResult()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object memory = Mem("key");
            object? nothing = null;

            // Act & Assert
            Assert.True(comparer.Equals(nothing, nothing));
            Assert.False(comparer.Equals(nothing, memory));
            Assert.False(comparer.Equals(memory, nothing));
        }

        /// <summary>
        /// Equals(object, object) - サポートされていない型は例外ではなく false を返す
        /// </summary>
        [Fact]
        public void Equals_UnsupportedBoxedTypes_ReturnsFalse()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object first = string.Concat("a", "b");
            object second = string.Concat("a", "b");
            object unsupported = new();

            // Act & Assert
            Assert.False(ReferenceEquals(first, second));
            Assert.False(comparer.Equals(first, second));
            Assert.False(comparer.Equals(unsupported, new object()));
        }

        #endregion

        #region public int GetHashCode(object obj)

        /// <summary>
        /// GetHashCode(object) - Hashtable で Unicode 正規化形式が異なるボックス化済みキーが同一エントリに格納される
        /// </summary>
        [Fact]
        public void GetHashCode_BoxedEquivalentKeys_HashtableStoresSingleEntry()
        {
            // Arrange
            var table = new Hashtable(Utf8StringComparer.InvariantCulture);

            // Act
            table.Add(Mem("caf\u00E9"), 1);
            table[Mem("cafe\u0301")] = 2;

            // Assert
            Assert.Single(table);
            Assert.Equal(2, table[Mem("caf\u00E9")]);
        }

        /// <summary>
        /// GetHashCode(object) - 同一内容のボックス化済み Utf8StringMemory と Utf8StringSequence で同じハッシュコードが得られる
        /// </summary>
        [Fact]
        public void GetHashCode_BoxedMemoryAndSequenceWithSameContent_ReturnsSameHash()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.OrdinalIgnoreCase,
                Utf8StringComparer.InvariantCulture,
                Utf8StringComparer.InvariantCultureIgnoreCase
            };
            var keys = new[] { "", "key", "\u3042\u3044\u3046", "mixed CASE" };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                foreach (var key in keys)
                {
                    Assert.Equal(comparer.GetHashCode((object)Mem(key)), comparer.GetHashCode((object)Seq(key)));
                }
            }
        }

        /// <summary>
        /// GetHashCode(object) - 多数のキーを Hashtable に登録した場合、全キーから値を取得できる
        /// </summary>
        [Fact]
        public void GetHashCode_ManyBoxedKeys_HashtableResolvesEveryKey()
        {
            // Arrange
            var table = new Hashtable(Utf8StringComparer.InvariantCultureIgnoreCase);
            var expected = new Dictionary<string, int>();
            for (int i = 0; i < 200; i++)
            {
                var key = $"Item-{i}";
                table.Add(Mem(key), i);
                expected[key] = i;
            }

            // Act & Assert
            Assert.Equal(200, table.Count);
            foreach (var pair in expected)
            {
                Assert.Equal(pair.Value, table[Mem(pair.Key.ToUpperInvariant())]);
            }
            Assert.Null(table[Mem("Item-200")]);
        }

        /// <summary>
        /// GetHashCode(object) - サポートされていない型を指定した場合、ArgumentException が発生する
        /// </summary>
        [Fact]
        public void GetHashCode_UnsupportedBoxedType_ThrowsArgumentException()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            object text = string.Concat("a", "b");
            object unsupported = new();

            // Act & Assert
            Assert.Equal("obj", Assert.Throws<ArgumentException>(() => comparer.GetHashCode(text)).ParamName);
            Assert.Throws<ArgumentException>(() => comparer.GetHashCode(unsupported));
        }

        #endregion

        #region public abstract int Compare(Utf8StringMemory x, Utf8StringMemory y)

        /// <summary>
        /// Compare(Utf8StringMemory, Utf8StringMemory) - List.Sort に使用した場合、キーがバイト順に並ぶ
        /// </summary>
        [Fact]
        public void Compare_Utf8StringMemoryPairs_ListSortProducesOrdinalOrder()
        {
            // Arrange
            var list = new List<Utf8StringMemory> { Mem("delta"), Mem("Alpha"), Mem("charlie"), Mem("bravo") };

            // Act
            list.Sort(Utf8StringComparer.Ordinal);

            // Assert
            Assert.Equal(new[] { "Alpha", "bravo", "charlie", "delta" }, Names(list));
        }

        /// <summary>
        /// Compare(Utf8StringMemory, Utf8StringMemory) - 前関係にあるキーと空キーを比較した場合、短い方が先になる (境界値)
        /// </summary>
        [Fact]
        public void Compare_PrefixRelatedUtf8StringMemory_ShorterKeySortsFirst()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;

            // Act & Assert
            Assert.True(comparer.Compare(Mem("abc"), Mem("abcd")) < 0);
            Assert.True(comparer.Compare(Mem("abcd"), Mem("abc")) > 0);
            Assert.Equal(0, comparer.Compare(Mem("abc"), Mem("abc")));
            Assert.True(comparer.Compare(Utf8StringMemory.Empty, Mem("a")) < 0);
            Assert.Equal(0, comparer.Compare(Utf8StringMemory.Empty, Utf8StringMemory.Empty));
        }

        /// <summary>
        /// Compare(Utf8StringMemory, Utf8StringMemory) - キーの組を入れ替えた場合、符号が反転する反対称性を満たす
        /// </summary>
        [Fact]
        public void Compare_Utf8StringMemoryPairs_AntisymmetricOverKeyCorpus()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.OrdinalIgnoreCase,
                Utf8StringComparer.InvariantCulture,
                Utf8StringComparer.InvariantCultureIgnoreCase
            };
            var keys = new[] { "", "a", "A", "ab", "hello", "z", "\u3042", "9" };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                foreach (var x in keys)
                {
                    foreach (var y in keys)
                    {
                        Assert.Equal(-Math.Sign(comparer.Compare(Mem(x), Mem(y))), Math.Sign(comparer.Compare(Mem(y), Mem(x))));
                    }
                }
            }
        }

        /// <summary>
        /// Compare(Utf8StringMemory, Utf8StringMemory) - 内容が同一で裏付け配列が異なるキーを比較した場合、0 を返す
        /// </summary>
        [Fact]
        public void Compare_SameContentInDifferentBackingArrays_ReturnsZero()
        {
            // Arrange
            var first = new Utf8StringMemory(Encoding.UTF8.GetBytes("xxkeyyy"), 2, 3);
            var second = new Utf8StringMemory(Encoding.UTF8.GetBytes("key"));

            // Act
            var result = Utf8StringComparer.Ordinal.Compare(first, second);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Compare(Utf8StringMemory, Utf8StringMemory) - NUL 文字を含むキーは Ordinal では別キー、カルチャでは同一キーとして扱われる (境界値)
        /// </summary>
        [Fact]
        public void Compare_KeyWithEmbeddedNull_OrdinalDistinguishesButCultureDoesNot()
        {
            // Arrange
            var withNull = new Utf8StringMemory([0x61, 0x00, 0x62]);
            var withoutNull = Mem("ab");

            // Act
            var ordinal = Utf8StringComparer.Ordinal.Compare(withNull, withoutNull);
            var culture = Utf8StringComparer.InvariantCulture.Compare(withNull, withoutNull);

            // Assert
            Assert.True(ordinal < 0);
            Assert.False(Utf8StringComparer.Ordinal.Equals(withNull, withoutNull));
            Assert.Equal(0, culture);
            Assert.True(Utf8StringComparer.InvariantCulture.Equals(withNull, withoutNull));
        }

        #endregion

        #region public abstract bool Equals(Utf8StringMemory x, Utf8StringMemory y)

        /// <summary>
        /// Equals(Utf8StringMemory, Utf8StringMemory) - 裏付け配列が異なる同一内容のキーを HashSet に追加した場合、1 件に集約される
        /// </summary>
        [Fact]
        public void Equals_Utf8StringMemoryPairs_HashSetDeduplicatesAcrossBackingArrays()
        {
            // Arrange
            var set = new HashSet<Utf8StringMemory>(Utf8StringComparer.Ordinal);

            // Act
            var first = set.Add(new Utf8StringMemory(Encoding.UTF8.GetBytes("--key--"), 2, 3));
            var second = set.Add(Mem("key"));
            var third = set.Add(Mem("other"));

            // Assert
            Assert.True(first);
            Assert.False(second);
            Assert.True(third);
            Assert.Equal(2, set.Count);
        }

        /// <summary>
        /// Equals(Utf8StringMemory, Utf8StringMemory) - 空キー同士の比較は true、空と空でないキーの比較は false を返す (境界値)
        /// </summary>
        [Fact]
        public void Equals_EmptyUtf8StringMemoryCombinations_ReturnsExpectedResult()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.OrdinalIgnoreCase,
                Utf8StringComparer.InvariantCulture,
                Utf8StringComparer.InvariantCultureIgnoreCase
            };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                Assert.True(comparer.Equals(Utf8StringMemory.Empty, Utf8StringMemory.Empty));
                Assert.True(comparer.Equals(Utf8StringMemory.Empty, Mem("")));
                Assert.False(comparer.Equals(Utf8StringMemory.Empty, Mem("a")));
                Assert.False(comparer.Equals(Mem("a"), Utf8StringMemory.Empty));
            }
        }

        /// <summary>
        /// Equals(Utf8StringMemory, Utf8StringMemory) - 共通の接頭辞を持つが長さが異なるキーは一致しない
        /// </summary>
        [Fact]
        public void Equals_KeysSharingPrefixButDifferentLength_ReturnsFalse()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;

            // Act & Assert
            Assert.False(comparer.Equals(Mem("abc"), Mem("abcd")));
            Assert.False(comparer.Equals(Mem("abcd"), Mem("abc")));
            Assert.True(comparer.Equals(Mem("abcd"), Mem("abcd")));
            Assert.False(comparer.Equals(Mem("\u3042"), Mem("\u3043")));
        }

        /// <summary>
        /// Equals(Utf8StringMemory, Utf8StringMemory) - 重複を含むキー列を HashSet に追加した場合、要素数が同値なキーの組数と一致する
        /// </summary>
        [Fact]
        public void Equals_KeyListWithDuplicates_HashSetCountMatchesDistinctGroupCount()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var keys = new[] { "a", "A", "a", "ab", "AB", "b", "", "", "z" };
            var expectedGroups = keys.Distinct(StringComparer.Ordinal).Count();

            // Act
            var set = new HashSet<Utf8StringMemory>(comparer);
            foreach (var key in keys)
            {
                set.Add(Mem(key));
            }

            // Assert
            Assert.Equal(expectedGroups, set.Count);
            Assert.Equal(7, set.Count);
        }

        #endregion

        #region public abstract int GetHashCode(Utf8StringMemory obj)

        /// <summary>
        /// GetHashCode(Utf8StringMemory) - 裏付け配列が異なるキーで Dictionary に登録・取得を繰り返した場合、常に正しい値が得られる
        /// </summary>
        [Fact]
        public void GetHashCode_Utf8StringMemory_DictionaryResolvesKeysAcrossBackingArrays()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
            var keys = new[] { "alpha", "beta", "\u6F22\u5B57", "gamma" };
            for (int i = 0; i < keys.Length; i++)
            {
                var padded = Encoding.UTF8.GetBytes("--" + keys[i] + "--");
                dict.Add(new Utf8StringMemory(padded, 2, Encoding.UTF8.GetByteCount(keys[i])), i);
            }

            // Act & Assert
            Assert.Equal(4, dict.Count);
            for (int i = 0; i < keys.Length; i++)
            {
                Assert.Equal(i, dict[Mem(keys[i])]);
                Assert.Equal(dict[Mem(keys[i])], dict[new Utf8StringMemory(Encoding.UTF8.GetBytes(keys[i]))]);
            }
        }

        /// <summary>
        /// GetHashCode(Utf8StringMemory) - 空キーのハッシュコードがインスタンスや比較子種別で安定している (境界値)
        /// </summary>
        [Fact]
        public void GetHashCode_EmptyUtf8StringMemory_ReturnsStableValue()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.OrdinalIgnoreCase,
                Utf8StringComparer.InvariantCulture,
                Utf8StringComparer.InvariantCultureIgnoreCase
            };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                var hash = comparer.GetHashCode(Utf8StringMemory.Empty);
                Assert.Equal(hash, comparer.GetHashCode(Mem("")));
                Assert.Equal(hash, comparer.GetHashCode(new Utf8StringMemory(Array.Empty<byte>())));
                Assert.Equal(hash, comparer.GetHashCode(Utf8StringSequence.Empty));
                Assert.Equal(hash, comparer.GetHashCode(SpanOf(string.Empty)));
            }
        }

        /// <summary>
        /// GetHashCode(Utf8StringMemory) - 多数の異なるキーを HashSet に追加した場合、重複なく全て保持され検索できる
        /// </summary>
        [Fact]
        public void GetHashCode_ManyDistinctUtf8StringMemoryKeys_AllResolveInHashSet()
        {
            // Arrange
            var set = new HashSet<Utf8StringMemory>(Utf8StringComparer.Ordinal);

            // Act
            for (int i = 0; i < 1000; i++)
            {
                Assert.True(set.Add(Mem($"key-{i}-{i * i}")));
            }

            // Assert
            Assert.Equal(1000, set.Count);
            Assert.Contains(Mem("key-999-998001"), set, Utf8StringComparer.Ordinal);
            Assert.DoesNotContain(Mem("key-1000-1000000"), set, Utf8StringComparer.Ordinal);
        }

        #endregion

        #region public abstract int Compare(Utf8StringSequence x, Utf8StringSequence y)

        /// <summary>
        /// Compare(Utf8StringSequence, Utf8StringSequence) - 複数セグメントのキーを SortedDictionary で並べた場合、セグメント境界を跨いでバイト順に並ぶ
        /// </summary>
        [Fact]
        public void Compare_MultiSegmentSequences_SortedDictionaryOrdersAcrossSegmentBoundaries()
        {
            // Arrange
            var sorted = new SortedDictionary<Utf8StringSequence, int>(Utf8StringComparer.Ordinal);

            // Act
            sorted.Add(MultiSeq("delta", "1"), 1);
            sorted.Add(MultiSeq("alpha", "2"), 2);
            sorted.Add(MultiSeq("charlie", "3"), 3);

            // Assert
            Assert.Equal(new[] { "alpha2", "charlie3", "delta1" }, NamesOfSequence(sorted.Keys));
        }

        /// <summary>
        /// Compare(Utf8StringSequence, Utf8StringSequence) - 複数セグメントと単一セグメントで内容が同一の場合、0 を返す
        /// </summary>
        [Fact]
        public void Compare_MultiSegmentAndSingleSegmentWithSameBytes_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;

            // Act & Assert
            Assert.Equal(0, comparer.Compare(MultiSeq("he", "ll", "o"), Seq("hello")));
            Assert.Equal(0, comparer.Compare(Seq("hello"), MultiSeq("he", "ll", "o")));
            Assert.True(comparer.Compare(MultiSeq("he", "LL", "o"), Seq("hello")) < 0);
        }

        /// <summary>
        /// Compare(Utf8StringSequence, Utf8StringSequence) - 空シーケンスは空でないシーケンスより先に並ぶ (境界値)
        /// </summary>
        [Fact]
        public void Compare_EmptySequences_SortBeforeNonEmptySequences()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;

            // Act & Assert
            Assert.Equal(0, comparer.Compare(Utf8StringSequence.Empty, Utf8StringSequence.Empty));
            Assert.True(comparer.Compare(Utf8StringSequence.Empty, Seq("a")) < 0);
            Assert.True(comparer.Compare(Seq("a"), Utf8StringSequence.Empty) > 0);
        }

        /// <summary>
        /// Compare(Utf8StringSequence, Utf8StringSequence) - カルチャ比較子では複数セグメントの大文字小文字違いも同順になる
        /// </summary>
        [Fact]
        public void Compare_MultiSegmentSequencesWithCultureComparer_IgnoresCase()
        {
            // Arrange
            var comparer = Utf8StringComparer.InvariantCultureIgnoreCase;

            // Act
            var result = comparer.Compare(MultiSeq("he", "LL", "O"), Seq("hello"));

            // Assert
            Assert.Equal(0, result);
            Assert.True(comparer.Equals(MultiSeq("he", "LL", "O"), Seq("hello")));
        }

        #endregion

        #region public abstract bool Equals(Utf8StringSequence x, Utf8StringSequence y)

        /// <summary>
        /// Equals(Utf8StringSequence, Utf8StringSequence) - 分割方法が異なる同一内容のシーケンスを HashSet に追加した場合、1 件に集約される
        /// </summary>
        [Fact]
        public void Equals_SequencesWithDifferentSegmentation_HashSetKeepsSingleEntry()
        {
            // Arrange
            var set = new HashSet<Utf8StringSequence>(Utf8StringComparer.Ordinal);

            // Act
            var first = set.Add(MultiSeq("a", "b", "c"));
            var second = set.Add(MultiSeq("ab", "c"));
            var third = set.Add(Seq("abc"));
            var fourth = set.Add(Seq("abd"));

            // Assert
            Assert.True(first);
            Assert.False(second);
            Assert.False(third);
            Assert.True(fourth);
            Assert.Equal(2, set.Count);
        }

        /// <summary>
        /// Equals(Utf8StringSequence, Utf8StringSequence) - 内容が異なるシーケンスと空シーケンスは一致しない (境界値)
        /// </summary>
        [Fact]
        public void Equals_SequencesWithDifferentContentOrEmpty_ReturnsFalse()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.InvariantCulture
            };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                Assert.False(comparer.Equals(Seq("abc"), Seq("abd")));
                Assert.False(comparer.Equals(Utf8StringSequence.Empty, Seq("a")));
                Assert.False(comparer.Equals(Seq("a"), Utf8StringSequence.Empty));
                Assert.True(comparer.Equals(Utf8StringSequence.Empty, Seq(string.Empty)));
            }
        }

        #endregion

        #region public abstract int GetHashCode(Utf8StringSequence obj)

        /// <summary>
        /// GetHashCode(Utf8StringSequence) - 分割方法が異なる同一内容のシーケンスで同じハッシュコードが得られる
        /// </summary>
        [Fact]
        public void GetHashCode_MultiSegmentSequence_MatchesSingleSegmentHash()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.OrdinalIgnoreCase,
                Utf8StringComparer.InvariantCulture,
                Utf8StringComparer.InvariantCultureIgnoreCase
            };
            var keys = new[] { "k", "key", "Mixed CASE", "\u3042\u3044\u3046" };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                Assert.Equal(comparer.GetHashCode(Utf8StringSequence.Empty), comparer.GetHashCode(Seq(string.Empty)));
                foreach (var key in keys)
                {
                    Assert.Equal(comparer.GetHashCode(Seq(key)), comparer.GetHashCode(MultiSeq(key[..1], key[1..])));
                    Assert.Equal(comparer.GetHashCode(Seq(key)), comparer.GetHashCode(Mem(key)));
                }
            }
        }

        /// <summary>
        /// GetHashCode(Utf8StringSequence) - 複数セグメントのキーを Dictionary に登録した場合、単一セグメントのキーで値を取得できる
        /// </summary>
        [Fact]
        public void GetHashCode_MultiSegmentKeys_DictionaryResolvesBySingleSegmentKey()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringSequence, int>(Utf8StringComparer.Ordinal);

            // Act
            dict.Add(MultiSeq("delta", "-1"), 1);
            dict.Add(MultiSeq("alpha", "-2"), 2);

            // Assert
            Assert.Equal(1, dict[Seq("delta-1")]);
            Assert.Equal(2, dict[Seq("alpha-2")]);
            Assert.False(dict.ContainsKey(Seq("delta-2")));
            Assert.True(dict.ContainsKey(MultiSeq("alpha", "-", "2")));
        }

        #endregion

        #region public abstract int GetHashCode(Utf8StringSpan alternate)

        /// <summary>
        /// GetHashCode(Utf8StringSpan) - 同一内容のスパン・メモリのシーケンスで同じハッシュコードが得られる
        /// </summary>
        [Fact]
        public void GetHashCode_Utf8StringSpan_MatchesMemoryAndSequenceHashes()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.OrdinalIgnoreCase,
                Utf8StringComparer.InvariantCulture,
                Utf8StringComparer.InvariantCultureIgnoreCase
            };
            var keys = new[] { "", "key", "Mixed CASE", "\u3042\u3044\u3046", "\U0001F600" };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                foreach (var key in keys)
                {
                    var spanHash = comparer.GetHashCode(SpanOf(key));
                    Assert.Equal(spanHash, comparer.GetHashCode(Mem(key)));
                    Assert.Equal(spanHash, comparer.GetHashCode(Seq(key)));
                }
            }
        }

        #endregion

        #region public abstract bool Equals(Utf8StringSpan alternate, Utf8StringMemory other)

        /// <summary>
        /// Equals(Utf8StringSpan, Utf8StringMemory) - 大きなバッファのスライスで Dictionary の代替ルックアップを行った場合、登録値を取得できる
        /// </summary>
        [Fact]
        public void Equals_SpanSliceOfLargerBuffer_DictionaryAlternateLookupFindsValue()
        {
            // Arrange
            var buffer = Encoding.UTF8.GetBytes("xxKEYyy");
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.CurrentCultureIgnoreCase) { [Mem("key")] = 5 };
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();

            // Act
            var value = lookup[new Utf8StringSpan(buffer.AsSpan(2, 3))];
            var found = lookup.TryGetValue(new Utf8StringSpan(buffer.AsSpan(2, 3)), out int result);

            // Assert
            Assert.Equal(5, value);
            Assert.True(found);
            Assert.Equal(5, result);
        }

        /// <summary>
        /// Equals(Utf8StringSpan, Utf8StringMemory) - Ordinal では大文字小文字が異なるスパンは一致せず、キー未登録として例外が発生する
        /// </summary>
        [Fact]
        public void Equals_SpanWithDifferentCaseUnderOrdinal_ThrowsKeyNotFoundException()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal) { [Mem("key")] = 5 };
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();

            // Act & Assert
            Assert.False(lookup.ContainsKey(SpanOf("KEY")));
            Assert.Throws<KeyNotFoundException>(() => { _ = lookup[SpanOf("KEY")]; });
            Assert.True(lookup.ContainsKey(SpanOf("key")));
        }

        /// <summary>
        /// Equals(Utf8StringSpan, Utf8StringMemory) - 空スパンと空メモリの組み合わせは両方空のときだけ true を返す (境界値)
        /// </summary>
        [Fact]
        public void Equals_EmptySpanAndMemoryCombinations_ReturnsExpectedResult()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.OrdinalIgnoreCase,
                Utf8StringComparer.InvariantCulture,
                Utf8StringComparer.InvariantCultureIgnoreCase
            };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                Assert.True(comparer.Equals(SpanOf(string.Empty), Utf8StringMemory.Empty));
                Assert.False(comparer.Equals(SpanOf(string.Empty), Mem("a")));
                Assert.False(comparer.Equals(SpanOf("a"), Utf8StringMemory.Empty));
            }
        }

        #endregion

        #region public abstract bool Equals(Utf8StringSpan alternate, Utf8StringSequence other)

        /// <summary>
        /// Equals(Utf8StringSpan, Utf8StringSequence) - 複数セグメントのキーを持つ Dictionary をスパンで参照した場合、登録値を取得できる
        /// </summary>
        [Fact]
        public void Equals_SpanAndMultiSegmentSequence_DictionaryAlternateLookupFindsValue()
        {
            // Arrange
            var dict = new Dictionary<Utf8StringSequence, int>(Utf8StringComparer.InvariantCultureIgnoreCase) { [MultiSeq("he", "LL", "O")] = 7 };
            var lookup = dict.GetAlternateLookup<Utf8StringSpan>();

            // Act
            var value = lookup[SpanOf("hello")];
            var missing = lookup.ContainsKey(SpanOf("world"));

            // Assert
            Assert.Equal(7, value);
            Assert.False(missing);
        }

        /// <summary>
        /// Equals(Utf8StringSpan, Utf8StringSequence) - 内容が異なるスパンとシーケンスは一致しない
        /// </summary>
        [Fact]
        public void Equals_SpanAndSequenceWithDifferentContent_ReturnsFalse()
        {
            // Arrange
            var comparers = new[]
            {
                Utf8StringComparer.Ordinal,
                Utf8StringComparer.InvariantCulture
            };

            // Act & Assert
            foreach (var comparer in comparers)
            {
                Assert.False(comparer.Equals(SpanOf("hello"), MultiSeq("he", "LL", "O")));
                Assert.False(comparer.Equals(SpanOf("help"), Seq("hello")));
                Assert.True(comparer.Equals(SpanOf("hello"), Seq("hello")));
            }
        }

        #endregion

        #region Utf8StringMemory IAlternateEqualityComparer<Utf8StringSpan, Utf8StringMemory>.Create(Utf8StringSpan alternate)

        /// <summary>
        /// IAlternateEqualityComparer.Create - スパンから生成した Utf8StringMemory は元バッファの変更の影響を受けない
        /// </summary>
        [Fact]
        public void Create_Utf8StringSpan_ReturnsCopyUnaffectedByBufferMutation()
        {
            // Arrange
            IAlternateEqualityComparer<Utf8StringSpan, Utf8StringMemory> alternate = Utf8StringComparer.Ordinal;
            var buffer = Encoding.UTF8.GetBytes("temp");

            // Act
            var created = alternate.Create(new Utf8StringSpan(buffer));
            buffer[1] = (byte)'X';

            // Assert
            Assert.Equal("temp", created.ToString());
            Assert.False(created.IsEmpty);
        }

        /// <summary>
        /// IAlternateEqualityComparer.Create - 空スパンから生成した Utf8StringMemory は空になる (境界値)
        /// </summary>
        [Fact]
        public void Create_EmptyUtf8StringSpan_ReturnsEmptyMemory()
        {
            // Arrange
            IAlternateEqualityComparer<Utf8StringSpan, Utf8StringMemory> alternate = Utf8StringComparer.InvariantCultureIgnoreCase;

            // Act
            var created = alternate.Create(new Utf8StringSpan(Array.Empty<byte>()));

            // Assert
            Assert.True(created.IsEmpty);
            Assert.Equal(0, created.Length);
        }

        #endregion

        #region Utf8StringSequence IAlternateEqualityComparer<Utf8StringSpan, Utf8StringSequence>.Create(Utf8StringSpan alternate)

        /// <summary>
        /// IAlternateEqualityComparer.Create - スパンから生成した Utf8StringSequence は元バッファの変更の影響を受けない
        /// </summary>
        [Fact]
        public void Create_Utf8StringSpanForSequence_ReturnsCopyUnaffectedByBufferMutation()
        {
            // Arrange
            IAlternateEqualityComparer<Utf8StringSpan, Utf8StringSequence> alternate = Utf8StringComparer.Ordinal;
            var buffer = Encoding.UTF8.GetBytes("temp");

            // Act
            var created = alternate.Create(new Utf8StringSpan(buffer));
            buffer[1] = (byte)'X';

            // Assert
            Assert.Equal("temp", created.ToString());
            Assert.False(created.IsEmpty);
        }

        #endregion
    }
}
