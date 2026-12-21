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
    /// Utf8StringSequenceExpansions.PadLeft / PadRight メソッドの単体テスト
    /// </summary>
    public class Utf8StringSequenceExpansions_PadTests
    {
        #region PadLeft

        /// <summary>
        /// PadLeft - 既定のスペースで左側が埋められる
        /// </summary>
        [Fact]
        public void PadLeft_DefaultPadding_PadsLeftWithSpace()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = source.PadLeft(6);

            // Assert
            Assert.Equal(6L, result.Length);
            Assert.Equal("   abc", result.ToString());
        }

        /// <summary>
        /// PadLeft - 指定したバイトで左側が埋められる
        /// </summary>
        [Fact]
        public void PadLeft_CustomPaddingByte_PadsLeftWithByte()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("7"));

            // Act
            var result = source.PadLeft(4, (byte)'0');

            // Assert
            Assert.Equal("0007", result.ToString());
        }

        /// <summary>
        /// PadLeft - 合計幅がソース以下の場合、内容が変わらない
        /// </summary>
        [Fact]
        public void PadLeft_WidthNotLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));

            // Act
            var result = source.PadLeft(3);

            // Assert
            Assert.Equal(6L, result.Length);
            Assert.Equal("abcdef", result.ToString());
        }

        /// <summary>
        /// PadLeft - 負の合計幅で ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void PadLeft_NegativeWidth_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSequence(Encoding.UTF8.GetBytes("abc")).PadLeft(-1).ToString());
        }

        #endregion

        #region PadRight

        /// <summary>
        /// PadRight - 既定のスペースで右側が埋められる
        /// </summary>
        [Fact]
        public void PadRight_DefaultPadding_PadsRightWithSpace()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = source.PadRight(6);

            // Assert
            Assert.Equal(6L, result.Length);
            Assert.Equal("abc   ", result.ToString());
        }

        /// <summary>
        /// PadRight - 指定したバイトで右側が埋められる
        /// </summary>
        [Fact]
        public void PadRight_CustomPaddingByte_PadsRightWithByte()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("ab"));

            // Act
            var result = source.PadRight(5, (byte)'-');

            // Assert
            Assert.Equal("ab---", result.ToString());
        }

        /// <summary>
        /// PadRight - 合計幅がソース以下の場合、内容が変わらない
        /// </summary>
        [Fact]
        public void PadRight_WidthNotLongerThanSource_ReturnsUnchanged()
        {
            // Arrange
            var source = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));

            // Act
            var result = source.PadRight(6);

            // Assert
            Assert.Equal("abcdef", result.ToString());
        }

        /// <summary>
        /// PadRight - 負の合計幅で ArgumentOutOfRangeException をスローする
        /// </summary>
        [Fact]
        public void PadRight_NegativeWidth_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8StringSequence(Encoding.UTF8.GetBytes("abc")).PadRight(-1).ToString());
        }

        #endregion
    }
}
