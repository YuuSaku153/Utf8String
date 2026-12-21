// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions.EndsWithAny / EndsWithAnyIndex メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_EndsWithAnyTests
    {
        private static Utf8StringMemory[] CreateValues(params string[] values)
        {
            var result = new Utf8StringMemory[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                result[i] = new Utf8StringMemory(Encoding.UTF8.GetBytes(values[i]));
            }

            return result;
        }

        #region EndsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)

        /// <summary>
        /// EndsWithAny - いずれかの値が末尾と一致する場合 true を返す
        /// </summary>
        [Fact]
        public void EndsWithAny_AnyValueMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("Foo", "World");

            // Act & Assert
            Assert.True(source.EndsWithAny(values));
        }

        /// <summary>
        /// EndsWithAny - どの値も一致しない場合 false を返す
        /// </summary>
        [Fact]
        public void EndsWithAny_NoValueMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("Hello", "Foo");

            // Act & Assert
            Assert.False(source.EndsWithAny(values));
        }

        /// <summary>
        /// EndsWithAny - 空の配列の場合 false を返す
        /// </summary>
        [Fact]
        public void EndsWithAny_EmptyValues_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var values = Array.Empty<Utf8StringMemory>();

            // Act & Assert
            Assert.False(source.EndsWithAny(values));
        }

        /// <summary>
        /// EndsWithAny - 序数比較のため大文字小文字が異なると一致しない
        /// </summary>
        [Fact]
        public void EndsWithAny_DifferentCasing_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("world");

            // Act & Assert
            Assert.False(source.EndsWithAny(values));
        }

        #endregion

        #region EndsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;, StringComparison)

        /// <summary>
        /// EndsWithAny(OrdinalIgnoreCase) - 大文字小文字を無視して一致する場合 true を返す
        /// </summary>
        [Fact]
        public void EndsWithAny_IgnoreCase_MatchingValue_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("world");

            // Act & Assert
            Assert.True(source.EndsWithAny(values, StringComparison.OrdinalIgnoreCase));
        }

        #endregion

        #region EndsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, StringComparison)

        /// <summary>
        /// EndsWithAnyIndex - 一致した値のインデックスを返す
        /// </summary>
        [Fact]
        public void EndsWithAnyIndex_MatchingValue_ReturnsIndex()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("Foo", "Bar", "World");

            // Act & Assert
            Assert.Equal(2, source.EndsWithAnyIndex(values, StringComparison.Ordinal));
        }

        /// <summary>
        /// EndsWithAnyIndex - 一致しない場合 -1 を返す
        /// </summary>
        [Fact]
        public void EndsWithAnyIndex_NoValueMatches_ReturnsMinusOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("Foo", "Bar");

            // Act & Assert
            Assert.Equal(-1, source.EndsWithAnyIndex(values, StringComparison.Ordinal));
        }

        /// <summary>
        /// EndsWithAnyIndex - 空の配列の場合 -1 を返す
        /// </summary>
        [Fact]
        public void EndsWithAnyIndex_EmptyValues_ReturnsMinusOne()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var values = Array.Empty<Utf8StringMemory>();

            // Act & Assert
            Assert.Equal(-1, source.EndsWithAnyIndex(values, StringComparison.Ordinal));
        }

        /// <summary>
        /// EndsWithAnyIndex(OrdinalIgnoreCase) - 大文字小文字を無視して一致する場合はそのインデックスを返す
        /// </summary>
        [Fact]
        public void EndsWithAnyIndex_IgnoreCase_MatchingValue_ReturnsIndex()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("world");

            // Act & Assert
            Assert.Equal(0, source.EndsWithAnyIndex(values, StringComparison.OrdinalIgnoreCase));
        }

        #endregion
    }
}
