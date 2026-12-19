// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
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
    }
}
