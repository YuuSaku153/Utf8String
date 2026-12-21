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
    /// Utf8StringSequenceExpansions の序数比較による StartsWith / EndsWith オーバーロードの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_StartsEndsWithOrdinalTests
    {
        #region StartsWith

        /// <summary>
        /// StartsWith(Utf8StringMemory) - 序数比較で先頭が一致する場合 true を返す
        /// </summary>
        [Fact]
        public void StartsWith_Memory_MatchingPrefix_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.True(source.StartsWith(value));
        }

        /// <summary>
        /// StartsWith(Utf8StringMemory) - 序数比較のため大文字小文字が異なる場合 false を返す
        /// </summary>
        [Fact]
        public void StartsWith_Memory_DifferentCasing_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act & Assert
            Assert.False(source.StartsWith(value));
        }

        /// <summary>
        /// StartsWith(Utf8StringSequence) - 序数比較で先頭が一致する場合 true を返す
        /// </summary>
        [Fact]
        public void StartsWith_Sequence_MatchingPrefix_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.True(source.StartsWith(value));
        }

        /// <summary>
        /// StartsWith(Utf8StringSpan) - 序数比較で先頭が一致する場合 true を返す
        /// </summary>
        [Fact]
        public void StartsWith_Span_MatchingPrefix_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.True(source.StartsWith(value));
        }

        /// <summary>
        /// StartsWith(Utf8StringSpan) - 値がソースより長い場合 false を返す
        /// </summary>
        [Fact]
        public void StartsWith_ValueLongerThanSource_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hi"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.False(source.StartsWith(value));
        }

        #endregion

        #region EndsWith

        /// <summary>
        /// EndsWith(Utf8StringMemory) - 序数比較で末尾が一致する場合 true を返す
        /// </summary>
        [Fact]
        public void EndsWith_Memory_MatchingSuffix_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act & Assert
            Assert.True(source.EndsWith(value));
        }

        /// <summary>
        /// EndsWith(Utf8StringMemory) - 序数比較のため大文字小文字が異なる場合 false を返す
        /// </summary>
        [Fact]
        public void EndsWith_Memory_DifferentCasing_ReturnsFalse()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));

            // Act & Assert
            Assert.False(source.EndsWith(value));
        }

        /// <summary>
        /// EndsWith(Utf8StringSequence) - 序数比較で末尾が一致する場合 true を返す
        /// </summary>
        [Fact]
        public void EndsWith_Sequence_MatchingSuffix_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act & Assert
            Assert.True(source.EndsWith(value));
        }

        /// <summary>
        /// EndsWith(Utf8StringSpan) - 序数比較で末尾が一致する場合 true を返す
        /// </summary>
        [Fact]
        public void EndsWith_Span_MatchingSuffix_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("HelloWorld"));
            var value = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act & Assert
            Assert.True(source.EndsWith(value));
        }

        /// <summary>
        /// EndsWith(Utf8StringSpan) - 空の値の場合 true を返す
        /// </summary>
        [Fact]
        public void EndsWith_EmptyValue_ReturnsTrue()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var value = new Utf8StringSequence(Array.Empty<byte>());

            // Act & Assert
            Assert.True(source.EndsWith(value));
        }

        #endregion
    }
}
