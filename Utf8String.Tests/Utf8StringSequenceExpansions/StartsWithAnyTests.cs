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
    /// Utf8StringSequenceExpansions.StartsWithAny メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_StartsWithAnyTests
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

        #region StartsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)

        /// <summary>
        /// StartsWithAny - いずれかの値が先頭と一致する場合 true を返す
        /// </summary>
        [Fact]
        public void StartsWithAny_AnyValueMatches_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("Foo", "Hello");

            // Act & Assert
            Assert.True(source.StartsWithAny(values));
        }

        /// <summary>
        /// StartsWithAny - どの値も一致しない場合 false を返す
        /// </summary>
        [Fact]
        public void StartsWithAny_NoValueMatches_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("World", "Foo");

            // Act & Assert
            Assert.False(source.StartsWithAny(values));
        }

        /// <summary>
        /// StartsWithAny - 空の配列の場合 false を返す
        /// </summary>
        [Fact]
        public void StartsWithAny_EmptyValues_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var values = Array.Empty<Utf8StringMemory>();

            // Act & Assert
            Assert.False(source.StartsWithAny(values));
        }

        /// <summary>
        /// StartsWithAny - 序数比較のため大文字小文字が異なると一致しない
        /// </summary>
        [Fact]
        public void StartsWithAny_DifferentCasing_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("hello");

            // Act & Assert
            Assert.False(source.StartsWithAny(values));
        }

        #endregion

        #region StartsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;, StringComparison)

        /// <summary>
        /// StartsWithAny(OrdinalIgnoreCase) - 大文字小文字を無視して一致する場合 true を返す
        /// </summary>
        [Fact]
        public void StartsWithAny_IgnoreCase_MatchingValue_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("hello");

            // Act & Assert
            Assert.True(source.StartsWithAny(values, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// StartsWithAny(Ordinal) - 大文字小文字が異なる場合 false を返す
        /// </summary>
        [Fact]
        public void StartsWithAny_Ordinal_DifferentCasing_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var values = CreateValues("hello");

            // Act & Assert
            Assert.False(source.StartsWithAny(values, StringComparison.Ordinal));
        }

        #endregion
    }
}
