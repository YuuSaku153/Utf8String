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
    /// Utf8StringSpan の単一値 TrimPrefix / TrimSuffix 拡張メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_TrimSingleValueTests
    {
        #region TrimPrefix

        /// <summary>
        /// TrimPrefix - 一致する前置文字列が除去される
        /// </summary>
        [Fact]
        public void TrimPrefix_MatchingPrefix_RemovesIt()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));
            var prefix = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = source.TrimPrefix(prefix);

            // Assert
            Assert.Equal("World", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - u8 リテラルをそのまま渡せる
        /// </summary>
        [Fact]
        public void TrimPrefix_U8Literal_RemovesIt()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));

            // Act
            var result = source.TrimPrefix("Hello"u8);

            // Assert
            Assert.Equal("World", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 一致しない場合、元の内容を返す
        /// </summary>
        [Fact]
        public void TrimPrefix_NonMatchingPrefix_ReturnsSource()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));
            var prefix = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act & Assert
            Assert.Equal("HelloWorld", source.TrimPrefix(prefix).ToString());
        }

        /// <summary>
        /// TrimPrefix - 空の値を渡した場合、元の内容を返す
        /// </summary>
        [Fact]
        public void TrimPrefix_EmptyValue_ReturnsSource()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var prefix = new Utf8StringSpan(Array.Empty<byte>());

            // Act & Assert
            Assert.Equal("Hello", source.TrimPrefix(prefix).ToString());
        }

        /// <summary>
        /// TrimPrefix - 値がソースより長い場合、元の内容を返す
        /// </summary>
        [Fact]
        public void TrimPrefix_ValueLongerThanSource_ReturnsSource()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hi"));
            var prefix = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.Equal("Hi", source.TrimPrefix(prefix).ToString());
        }

        #endregion

        #region TrimSuffix

        /// <summary>
        /// TrimSuffix - 一致する後置文字列が除去される
        /// </summary>
        [Fact]
        public void TrimSuffix_MatchingSuffix_RemovesIt()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));
            var suffix = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            var result = source.TrimSuffix(suffix);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - u8 リテラルをそのまま渡せる
        /// </summary>
        [Fact]
        public void TrimSuffix_U8Literal_RemovesIt()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));

            // Act
            var result = source.TrimSuffix("World"u8);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 一致しない場合、元の内容を返す
        /// </summary>
        [Fact]
        public void TrimSuffix_NonMatchingSuffix_ReturnsSource()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("HelloWorld"));
            var suffix = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.Equal("HelloWorld", source.TrimSuffix(suffix).ToString());
        }

        /// <summary>
        /// TrimSuffix - 空の値を渡した場合、元の内容を返す
        /// </summary>
        [Fact]
        public void TrimSuffix_EmptyValue_ReturnsSource()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var suffix = new Utf8StringSpan(Array.Empty<byte>());

            // Act & Assert
            Assert.Equal("Hello", source.TrimSuffix(suffix).ToString());
        }

        /// <summary>
        /// TrimSuffix - 値がソースより長い場合、元の内容を返す
        /// </summary>
        [Fact]
        public void TrimSuffix_ValueLongerThanSource_ReturnsSource()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hi"));
            var suffix = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act & Assert
            Assert.Equal("Hi", source.TrimSuffix(suffix).ToString());
        }

        /// <summary>
        /// TrimSuffix - ソース全体が一致する場合、空になる
        /// </summary>
        [Fact]
        public void TrimSuffix_FullMatch_ReturnsEmpty()
        {
            // Arrange
            var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var suffix = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = source.TrimSuffix(suffix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        #endregion
    }
}
