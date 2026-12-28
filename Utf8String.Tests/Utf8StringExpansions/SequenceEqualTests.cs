// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;

namespace Utf8String.Tests
{
    using System.Globalization;
    using YuuSaku.Text;

    /// <summary>
    /// Utf8StringExpansions.SequenceEqual メソッドの単体テスト
    /// </summary>
    public class Utf8StringExpansions_SequenceEqualTests
    {
        #region bool SequenceEqual(in Utf8StringSequence left, in Utf8StringSequence right)

        /// <summary>
        /// SequenceEqual - 両方とも空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致するシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSequence(input);
            var right = new Utf8StringSequence(input);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なるシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（左が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_LeftLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（右が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_RightLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_HeadOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'x', (byte)'y' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_TailOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSequence(japaneseText);
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 特殊文字を含む文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_SpecialCharsMatches_ReturnsTrue()
        {
            // Arrange
            var specialText = Encoding.UTF8.GetBytes("!@#$%^&*()");
            var left = new Utf8StringSequence(specialText);
            var right = new Utf8StringSequence(specialText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 数値文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_NumericStringMatches_ReturnsTrue()
        {
            // Arrange
            var numericText = Encoding.UTF8.GetBytes("1234567890");
            var left = new Utf8StringSequence(numericText);
            var right = new Utf8StringSequence(numericText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 大文字小文字が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSequence left, in Utf8StringSpan right)

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（左が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_LeftLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（右が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_RightLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_HeadOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'x', (byte)'y' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_TailOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'x', (byte)'y', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSequence(japaneseText);
            var right = new Utf8StringSpan(japaneseText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - スパンの一部を比較する場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_SpanSliceMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var fullSpan = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c', (byte)'y' };
            var right = new Utf8StringSpan(fullSpan.AsSpan(1, 3));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - スパンの一部を比較する場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_SpanSliceNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var fullSpan = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'d', (byte)'y' };
            var right = new Utf8StringSpan(fullSpan.AsSpan(1, 3));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSpan left, in Utf8StringSpan right)

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（左が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_LeftLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（右が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_RightLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_HeadOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'x', (byte)'y' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_TailOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'x', (byte)'y', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSpan(japaneseText);
            var right = new Utf8StringSpan(japaneseText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - スパンのスライスを比較する場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_BothSlicesMatches_ReturnsTrue()
        {
            // Arrange
            var fullSpan1 = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c', (byte)'y' };
            var fullSpan2 = new byte[] { (byte)'p', (byte)'a', (byte)'b', (byte)'c', (byte)'q' };
            var left = new Utf8StringSpan(fullSpan1.AsSpan(1, 3));
            var right = new Utf8StringSpan(fullSpan2.AsSpan(1, 3));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - スパンのスライスを比較する場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_BothSlicesNotMatches_ReturnsFalse()
        {
            // Arrange
            var fullSpan1 = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c', (byte)'y' };
            var fullSpan2 = new byte[] { (byte)'p', (byte)'a', (byte)'b', (byte)'d', (byte)'q' };
            var left = new Utf8StringSpan(fullSpan1.AsSpan(1, 3));
            var right = new Utf8StringSpan(fullSpan2.AsSpan(1, 3));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSpan left, in Utf8StringSequence right)

        /// <summary>
        /// SequenceEqual - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_BothEmpty_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            var left = new Utf8StringSpan(leftSpan);
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            var left = new Utf8StringSpan(leftSpan);
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSpan(input);
            var right = new Utf8StringSequence(input);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（左が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_LeftLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（右が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_RightLonger_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_HeadOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'x', (byte)'y' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_TailOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSpan(japaneseText);
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - スパンのスライスとシーケンスを比較する場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_SpanSliceMatches_ReturnsTrue()
        {
            // Arrange
            var fullSpan = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c', (byte)'y' };
            var left = new Utf8StringSpan(fullSpan.AsSpan(1, 3));
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - スパンのスライスとシーケンスを比較する場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_SpanSliceNotMatches_ReturnsFalse()
        {
            // Arrange
            var fullSpan = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'d', (byte)'y' };
            var left = new Utf8StringSpan(fullSpan.AsSpan(1, 3));
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool SequenceEqual(in ReadOnlySequence<byte> left, in Utf8StringSpan right)

        /// <summary>
        /// SequenceEqual - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Array.Empty<byte>());
            ReadOnlySpan<byte> rightSpan = Array.Empty<byte>();
            var right = new Utf8StringSpan(rightSpan);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b' });
            ReadOnlySpan<byte> rightSpan = Array.Empty<byte>();
            var right = new Utf8StringSpan(rightSpan);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new ReadOnlySequence<byte>(input);
            var right = new Utf8StringSpan(input);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（左が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_LeftLonger_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（右が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_RightLonger_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_HeadOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'x', (byte)'y' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_TailOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'x', (byte)'y', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new ReadOnlySequence<byte>(japaneseText);
            var right = new Utf8StringSpan(japaneseText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 複数のセグメントを持つシーケンスとスパンを比較する場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_MultiSegmentMatches_ReturnsTrue()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' }));
            var segment2 = segment1.Append(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'l', (byte)'l', (byte)'o' }));
            var left = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var right = new Utf8StringSpan(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 複数のセグメントを持つシーケンスとスパンを比較する場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_MultiSegmentNotMatches_ReturnsFalse()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' }));
            var segment2 = segment1.Append(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'l', (byte)'l', (byte)'o' }));
            var left = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var right = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool SequenceEqual(in ReadOnlySequence<byte> left, in Utf8StringSequence right)

        /// <summary>
        /// SequenceEqual - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new ReadOnlySequence<byte>(input);
            var right = new Utf8StringSequence(input);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（左が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_LeftLonger_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（右が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_RightLonger_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'b' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_HeadOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'x', (byte)'y' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_TailOnlyMatches_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y', (byte)'c' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new ReadOnlySequence<byte>(japaneseText);
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 複数のセグメントを持つシーケンス同士を比較する場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_MultiSegmentMatches_ReturnsTrue()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' }));
            var segment2 = segment1.Append(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'l', (byte)'l', (byte)'o' }));
            var left = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var rightSequence = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);

            // Act
            var result = left.SequenceEqual(rightSequence);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 複数のセグメントを持つシーケンス同士を比較する場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_MultiSegmentNotMatches_ReturnsFalse()
        {
            // Arrange
            var segment1 = new Utf8StringSequenceSegment(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'H', (byte)'e' }));
            var segment2 = segment1.Append(new YuuSaku.Text.Utf8StringMemory(new byte[] { (byte)'l', (byte)'l', (byte)'o' }));
            var left = new Utf8StringSequence(segment1, 0, segment2, segment2.Memory.Length);
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool SequenceEqual(in ReadOnlySpan<byte> left, in Utf8StringSequence right)

        /// <summary>
        /// SequenceEqual - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_BothEmpty_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a', (byte)'b' };
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            ReadOnlySpan<byte> leftSpan = input;
            var right = new Utf8StringSequence(input);

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_DifferentContent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（左が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_LeftLonger_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合（右が長い）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_RightLonger_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a', (byte)'b' };
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a' };
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a' };
            var right = new Utf8StringSequence(new byte[] { (byte)'b' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 先頭のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_HeadOnlyMatches_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'x', (byte)'y' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 末尾のみ一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_TailOnlyMatches_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var right = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y', (byte)'c' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            ReadOnlySpan<byte> leftSpan = japaneseText;
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("こんにちは");
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - スパンのスライスとシーケンスを比較する場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_SpanSliceMatches_ReturnsTrue()
        {
            // Arrange
            var fullSpan = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'c', (byte)'y' };
            ReadOnlySpan<byte> leftSpan = fullSpan.AsSpan(1, 3);
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - スパンのスライスとシーケンスを比較する場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_SpanSliceNotMatches_ReturnsFalse()
        {
            // Arrange
            var fullSpan = new byte[] { (byte)'x', (byte)'a', (byte)'b', (byte)'d', (byte)'y' };
            ReadOnlySpan<byte> leftSpan = fullSpan.AsSpan(1, 3);
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var result = leftSpan.SequenceEqual(right);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSpan left, in Utf8StringSpan right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            ReadOnlySpan<byte> rightSpan = Array.Empty<byte>();
            var left = new Utf8StringSpan(leftSpan);
            var right = new Utf8StringSpan(rightSpan);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSpan(input);
            var right = new Utf8StringSpan(input);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSpan(japaneseText);
            var right = new Utf8StringSpan(japaneseText);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致しない場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_SingleByteNotMatches_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'b' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'A' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSequence left, in Utf8StringSpan right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            ReadOnlySpan<byte> rightSpan = Array.Empty<byte>();
            var right = new Utf8StringSpan(rightSpan);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSequence(input);
            var right = new Utf8StringSpan(input);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSequence(japaneseText);
            var right = new Utf8StringSpan(japaneseText);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'A' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSequence left, in Utf8StringSequence right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSequence(input);
            var right = new Utf8StringSequence(input);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSequence(japaneseText);
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'A' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSpan left, in Utf8StringSequence right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            var left = new Utf8StringSpan(leftSpan);
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSpan(input);
            var right = new Utf8StringSequence(input);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSpan(japaneseText);
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSequence_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSpan(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'A' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in ReadOnlySpan<byte> left, in ReadOnlySpan<byte> right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            ReadOnlySpan<byte> rightSpan = Array.Empty<byte>();

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            ReadOnlySpan<byte> leftSpan = input;
            ReadOnlySpan<byte> rightSpan = input;

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            ReadOnlySpan<byte> rightSpan = Encoding.UTF8.GetBytes("HELLO");

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            ReadOnlySpan<byte> rightSpan = Encoding.UTF8.GetBytes("HELLO");

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            ReadOnlySpan<byte> rightSpan = new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            ReadOnlySpan<byte> rightSpan = new byte[] { (byte)'a', (byte)'b' };

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            ReadOnlySpan<byte> leftSpan = japaneseText;
            ReadOnlySpan<byte> rightSpan = japaneseText;

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("こんにちは");
            ReadOnlySpan<byte> rightSpan = Encoding.UTF8.GetBytes("世界");

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            ReadOnlySpan<byte> rightSpan = Encoding.UTF8.GetBytes("HELLO");

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            ReadOnlySpan<byte> rightSpan = Encoding.UTF8.GetBytes("HELLO");

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a' };
            ReadOnlySpan<byte> rightSpan = new byte[] { (byte)'a' };

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndReadOnlySpanByte_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a' };
            ReadOnlySpan<byte> rightSpan = new byte[] { (byte)'A' };

            // Act
            var result = leftSpan.SequenceEqual(rightSpan, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in ReadOnlySequence<byte> left, in Utf8StringSpan right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Array.Empty<byte>());
            ReadOnlySpan<byte> rightSpan = Array.Empty<byte>();
            var right = new Utf8StringSpan(rightSpan);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new ReadOnlySequence<byte>(input);
            var right = new Utf8StringSpan(input);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSpan(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new ReadOnlySequence<byte>(japaneseText);
            var right = new Utf8StringSpan(japaneseText);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSpan(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSpan_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSpan(new byte[] { (byte)'A' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in ReadOnlySequence<byte> left, in Utf8StringSequence right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Array.Empty<byte>());
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new ReadOnlySequence<byte>(input);
            var right = new Utf8StringSequence(input);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new ReadOnlySequence<byte>(japaneseText);
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes("Hello"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = left.SequenceEqual(right, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySequenceByteAndUtf8StringSequence_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new ReadOnlySequence<byte>(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'A' });

            // Act
            var result = left.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in ReadOnlySpan<byte> left, in Utf8StringSequence right, StringComparison comparisonType)

        /// <summary>
        /// SequenceEqual (Ordinal) - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_BothEmpty_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Array.Empty<byte>();
            var right = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            ReadOnlySpan<byte> leftSpan = input;
            var right = new Utf8StringSequence(input);

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（不一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_CaseDifferent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_CaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_DifferentContent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_DifferentLength_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_JapaneseStringMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            ReadOnlySpan<byte> leftSpan = japaneseText;
            var right = new Utf8StringSequence(japaneseText);

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (Ordinal) - 日本語文字列が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_JapaneseStringDifferent_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("こんにちは");
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("世界"));

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual (CurrentCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_CaseDifferent_CurrentCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual (InvariantCulture) - 大文字小文字が異なる場合（一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_CaseDifferent_InvariantCultureIgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = Encoding.UTF8.GetBytes("Hello");
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("HELLO"));

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.InvariantCultureIgnoreCase);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a' };
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.Ordinal);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_ReadOnlySpanByteAndUtf8StringSequence_StringComparison_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> leftSpan = new byte[] { (byte)'a' };
            var right = new Utf8StringSequence(new byte[] { (byte)'A' });

            // Act
            var result = leftSpan.SequenceEqual(right, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSpan left, in Utf8StringSpan right, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// SequenceEqual - 両方とも空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_BothEmpty_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan leftSpan = ReadOnlySpan<byte>.Empty;
            Utf8StringSpan rightSpan = ReadOnlySpan<byte>.Empty;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan leftSpan = ReadOnlySpan<byte>.Empty;
            Utf8StringSpan rightSpan = new byte[] { (byte)'a', (byte)'b' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空のスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan leftSpan = new byte[] { (byte)'a', (byte)'b' };
            Utf8StringSpan rightSpan = ReadOnlySpan<byte>.Empty;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致するスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            Utf8StringSpan leftSpan = input;
            Utf8StringSpan rightSpan = input;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なるスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_DifferentContent_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan leftSpan = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            Utf8StringSpan rightSpan = new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なるスパンの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_DifferentLength_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan leftSpan = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            Utf8StringSpan rightSpan = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_JapaneseTextMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            Utf8StringSpan leftSpan = japaneseText;
            Utf8StringSpan rightSpan = japaneseText;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_JapaneseTextDifferent_ReturnsFalse()
        {
            // Arrange
            Utf8StringSpan leftSpan = Encoding.UTF8.GetBytes("こんにちは");
            Utf8StringSpan rightSpan = Encoding.UTF8.GetBytes("こんばんは");
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_DifferentByteCount_CultureDependent_ReturnsTrue()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                Utf8StringSpan leftSpan = Encoding.UTF8.GetBytes("İ");
                Utf8StringSpan rightSpan = Encoding.UTF8.GetBytes("i");
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.IgnoreCase;

                // Act
                var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

                // Assert
                Assert.True(result); // 'İ' と 'i' は IgnoreCase で一致
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceEqual - カルチャー依存で異なるバイト数で一致しない - トルコ語
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_DifferentByteCount_CultureDependent_NoMatch_ReturnsFalse()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                Utf8StringSpan leftSpan = Encoding.UTF8.GetBytes("I");
                Utf8StringSpan rightSpan = Encoding.UTF8.GetBytes("i");
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.None;

                // Act
                var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

                // Assert
                Assert.False(result); // 'I' と 'i' は IgnoreCase なしで一致しない
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan leftSpan = new byte[] { (byte)'a' };
            Utf8StringSpan rightSpan = new byte[] { (byte)'a' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSpanAndUtf8StringSpan_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            Utf8StringSpan leftSpan = new byte[] { (byte)'a' };
            Utf8StringSpan rightSpan = new byte[] { (byte)'A' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;

            // Act
            var result = leftSpan.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSequence left, in Utf8StringSpan right, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// SequenceEqual - 両方とも空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            Utf8StringSpan rightSpan = ReadOnlySpan<byte>.Empty;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            Utf8StringSpan rightSpan = new byte[] { (byte)'a', (byte)'b' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空の場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });
            Utf8StringSpan rightSpan = ReadOnlySpan<byte>.Empty;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSequence(input);
            Utf8StringSpan rightSpan = input;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            Utf8StringSpan rightSpan = new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            Utf8StringSpan rightSpan = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_JapaneseTextMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSequence(japaneseText);
            Utf8StringSpan rightSpan = japaneseText;
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_JapaneseTextDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            Utf8StringSpan rightSpan = Encoding.UTF8.GetBytes("こんばんは");
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_DifferentByteCount_CultureDependent_ReturnsTrue()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("İ"));
                Utf8StringSpan rightSpan = Encoding.UTF8.GetBytes("i");
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceEqual(in rightSpan, compareInfo, options);

                // Assert
                Assert.True(result); // 'İ' と 'i' は IgnoreCase で一致
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceEqual - カルチャー依存で異なるバイト数で一致しない - トルコ語
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_DifferentByteCount_CultureDependent_NoMatch_ReturnsFalse()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("I"));
                Utf8StringSpan rightSpan = Encoding.UTF8.GetBytes("i");
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.None;

                // Act
                var result = left.SequenceEqual(in rightSpan, compareInfo, options);

                // Assert
                Assert.False(result); // 'I' と 'i' は IgnoreCase なしで一致しない
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            Utf8StringSpan rightSpan = new byte[] { (byte)'a' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSpan_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            Utf8StringSpan rightSpan = new byte[] { (byte)'A' };
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;

            // Act
            var result = left.SequenceEqual(in rightSpan, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region bool SequenceEqual(in Utf8StringSequence left, in Utf8StringSequence right, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// SequenceEqual - 両方とも空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_BothEmpty_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            var right = new Utf8StringSequence(Array.Empty<byte>());
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 左側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_LeftEmpty_RightNot_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Array.Empty<byte>());
            var right = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 右側のみ空のシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_LeftNotRightEmpty_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a', (byte)'b' });
            var right = new Utf8StringSequence(Array.Empty<byte>());
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 完全に一致するシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_Identical_ReturnsTrue()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var left = new Utf8StringSequence(input);
            var right = new Utf8StringSequence(input);
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 内容が異なるシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_DifferentContent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 長さが異なるシーケンスの場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_DifferentLength_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var right = new Utf8StringSequence(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l' });
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字が一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_JapaneseTextMatches_ReturnsTrue()
        {
            // Arrange
            var japaneseText = Encoding.UTF8.GetBytes("こんにちは");
            var left = new Utf8StringSequence(japaneseText);
            var right = new Utf8StringSequence(japaneseText);
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 日本語文字が異なる場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_JapaneseTextDifferent_ReturnsFalse()
        {
            // Arrange
            var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんばんは"));
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// SequenceEqual - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_DifferentByteCount_CultureDependent_ReturnsTrue()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("İ"));
                var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.IgnoreCase;

                // Act
                var result = left.SequenceEqual(in right, compareInfo, options);

                // Assert
                Assert.True(result); // 'İ' と 'i' は IgnoreCase で一致
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceEqual - カルチャー依存で異なるバイト数で一致しない - トルコ語
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_DifferentByteCount_CultureDependent_NoMatch_ReturnsFalse()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var left = new Utf8StringSequence(Encoding.UTF8.GetBytes("I"));
                var right = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions options = CompareOptions.None;

                // Act
                var result = left.SequenceEqual(in right, compareInfo, options);

                // Assert
                Assert.False(result); // 'I' と 'i' は IgnoreCase なしで一致しない
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトが一致する場合
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_SingleByteMatches_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'a' });
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.None;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// SequenceEqual - 境界値：単一バイトで大文字小文字が異なる場合（IgnoreCase で一致）
        /// </summary>
        [Fact]
        public void SequenceEqual_Utf8StringSequenceAndUtf8StringSequence_WithCompareInfo_SingleByteCaseDifferent_IgnoreCase_ReturnsTrue()
        {
            // Arrange
            var left = new Utf8StringSequence(new byte[] { (byte)'a' });
            var right = new Utf8StringSequence(new byte[] { (byte)'A' });
            CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions options = CompareOptions.IgnoreCase;

            // Act
            var result = left.SequenceEqual(in right, compareInfo, options);

            // Assert
            Assert.True(result);
        }

        #endregion

    }
}
