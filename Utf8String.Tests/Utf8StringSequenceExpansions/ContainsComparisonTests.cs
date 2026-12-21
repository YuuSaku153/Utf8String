// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSequenceExpansions の StringComparison / CompareInfo を受け取る Contains メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_ContainsComparisonTests
    {
        #region StringComparison

        /// <summary>
        /// Contains(Utf8StringMemory, Ordinal) - 部分一致する場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_MemoryOrdinal_MatchingSubstring_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("lo Wo"));

            // Act & Assert
            Assert.True(source.Contains(value, StringComparison.Ordinal));
        }

        /// <summary>
        /// Contains(Utf8StringMemory, Ordinal) - 大文字小文字が異なる場合 false を返す
        /// </summary>
        [Fact]
        public void Contains_MemoryOrdinal_DifferentCasing_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("LO"));

            // Act & Assert
            Assert.False(source.Contains(value, StringComparison.Ordinal));
        }

        /// <summary>
        /// Contains(Utf8StringMemory, OrdinalIgnoreCase) - 大文字小文字を無視して一致する場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_MemoryOrdinalIgnoreCase_DifferentCasing_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("LO"));

            // Act & Assert
            Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Contains(Utf8StringSequence, OrdinalIgnoreCase) - 一致する場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_SequenceOrdinalIgnoreCase_MatchingSubstring_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("WORLD"));

            // Act & Assert
            Assert.True(source.Contains(value, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Contains(Utf8StringSequence, Ordinal) - 存在しない値の場合 false を返す
        /// </summary>
        [Fact]
        public void Contains_SequenceOrdinal_MissingValue_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));

            // Act & Assert
            Assert.False(source.Contains(value, StringComparison.Ordinal));
        }

        /// <summary>
        /// Contains(Utf8StringSpan, InvariantCultureIgnoreCase) - 一致する場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_SpanInvariantCultureIgnoreCase_MatchingSubstring_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("lo wo"));

            // Act & Assert
            Assert.True(source.Contains(value, StringComparison.InvariantCultureIgnoreCase));
        }

        /// <summary>
        /// Contains(Utf8StringSpan, Ordinal) - 空の値の場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_SpanOrdinal_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var value = new Utf8StringSpan(Array.Empty<byte>());

            // Act & Assert
            Assert.True(source.Contains(value, StringComparison.Ordinal));
        }

        #endregion

        #region CompareInfo / CompareOptions

        /// <summary>
        /// Contains(Utf8StringMemory, CompareInfo, IgnoreCase) - 大文字小文字を無視して一致する場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_MemoryCompareInfoIgnoreCase_DifferentCasing_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("WORLD"));

            // Act & Assert
            Assert.True(source.Contains(value, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.IgnoreCase));
        }

        /// <summary>
        /// Contains(Utf8StringMemory, CompareInfo, Ordinal) - 大文字小文字が異なる場合 false を返す
        /// </summary>
        [Fact]
        public void Contains_MemoryCompareInfoOrdinal_DifferentCasing_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("WORLD"));

            // Act & Assert
            Assert.False(source.Contains(value, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.Ordinal));
        }

        /// <summary>
        /// Contains(Utf8StringSequence, CompareInfo, IgnoreCase) - 一致する場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_SequenceCompareInfoIgnoreCase_MatchingSubstring_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("lo wo"));

            // Act & Assert
            Assert.True(source.Contains(value, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.IgnoreCase));
        }

        /// <summary>
        /// Contains(Utf8StringSpan, CompareInfo, Ordinal) - 一致する場合 true を返す
        /// </summary>
        [Fact]
        public void Contains_SpanCompareInfoOrdinal_MatchingSubstring_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act & Assert
            Assert.True(source.Contains(value, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.Ordinal));
        }

        /// <summary>
        /// Contains(Utf8StringSpan, CompareInfo, Ordinal) - 存在しない値の場合 false を返す
        /// </summary>
        [Fact]
        public void Contains_SpanCompareInfoOrdinal_MissingValue_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello World"));
            var value = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));

            // Act & Assert
            Assert.False(source.Contains(value, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.Ordinal));
        }

        #endregion
    }
}
