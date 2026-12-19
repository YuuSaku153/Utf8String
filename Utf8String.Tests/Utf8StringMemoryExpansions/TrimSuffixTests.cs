// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.TrimSuffix メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_TrimSuffixTests
    {
        #region Utf8StringMemory TrimSuffix(this Utf8StringMemory self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimSuffix - 空の配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_EmptyArray_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = memory.TrimSuffix(trimStrings);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 単一のサフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_SingleSuffixMatches_RemovesSuffix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'.', (byte)'t', (byte)'x', (byte)'t' };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 単一のサフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_SingleSuffixDoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 複数のサフィックスのうち長い方が一致する場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_MultipleSuffixes_LongerMatches_RemovesLongerSuffix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'.', (byte)'t', (byte)'x', (byte)'t' };
            var memory = new Utf8StringMemory(input);
            var suffix1 = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });
            var suffix2 = new Utf8StringMemory(new byte[] { (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix1, suffix2);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 複数のサフィックスのうち短い方のみが一致する場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_MultipleSuffixes_ShorterMatches_RemovesShorterSuffix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'t', (byte)'x', (byte)'t' };
            var memory = new Utf8StringMemory(input);
            var suffix1 = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });
            var suffix2 = new Utf8StringMemory(new byte[] { (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix1, suffix2);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 複数のサフィックスのいずれも一致しない場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_MultipleSuffixes_NoneMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var suffix1 = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });
            var suffix2 = new Utf8StringMemory(new byte[] { (byte)'b', (byte)'a', (byte)'c' });

            // Act
            var result = memory.TrimSuffix(suffix1, suffix2);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 空の文字列をサフィックスとして指定した場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_EmptySuffix_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 入力自体が空の場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_EmptyInput_ReturnsEmpty()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimSuffix - 入力とサフィックスが完全に一致する場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_InputMatchesSuffixExactly_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal(0, result.Span.Length);
        }

        /// <summary>
        /// TrimSuffix - 複数のサフィックスで、同じ長さのものが複数ある場合（最初の一致を使用）
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_MultipleSuffixes_SameLength_FirstMatchUsed()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'.', (byte)'t', (byte)'x', (byte)'t' };
            var memory = new Utf8StringMemory(input);
            var suffix1 = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });
            var suffix2 = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix1, suffix2);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 末尾に複数のサフィックスが連続している場合（一度に 1 つのみ削除）
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_MultipleSuffixesAtEnd_RemovesOnlyOne()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'.', (byte)'t', (byte)'x', (byte)'t', (byte)'.', (byte)'t', (byte)'x', (byte)'t' };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal("Hello.txt", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 3 つのサフィックスを指定し、真ん中のものが一致する場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_ThreeSuffixes_MiddleMatches_RemovesMiddle()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'.', (byte)'t', (byte)'x', (byte)'t' };
            var memory = new Utf8StringMemory(input);
            var suffix1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' });
            var suffix2 = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });
            var suffix3 = new Utf8StringMemory(new byte[] { (byte)'1', (byte)'2', (byte)'3' });

            // Act
            var result = memory.TrimSuffix(suffix1, suffix2, suffix3);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 境界値：単一バイトのサフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_SingleByteSuffix_Matches_RemovesSuffix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 32 };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { 32 });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 境界値：単一バイトのサフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_SingleByteSuffix_DoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { 32 });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimSuffix - 否定系：サフィックスが途中に存在する場合（末尾ではない）
        /// </summary>
        [Fact]
        public void TrimSuffix_Utf8StringMemory_SuffixInMiddle_NotRemoved()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'.', (byte)'t', (byte)'x', (byte)'t', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var suffix = new Utf8StringMemory(new byte[] { (byte)'.', (byte)'t', (byte)'x', (byte)'t' });

            // Act
            var result = memory.TrimSuffix(suffix);

            // Assert
            Assert.Equal("He.txtllo", result.ToString());
        }

        #endregion

    }
}
