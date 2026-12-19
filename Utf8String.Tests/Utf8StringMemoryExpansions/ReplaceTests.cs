// Copyright (c) 2026 Qwen (AI)

using System;
using System.Linq;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringMemoryExpansions.Replace メソッドの単体テスト
    /// </summary>
    public class Utf8StringMemoryExpansions_ReplaceTests
    {
        #region Replace(this Utf8StringMemory self, Utf8StringSpan oldValue, Utf8StringSpan newValue)

        /// <summary>
        /// Replace - 空のメモリを指定した場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_EmptyMemory_ReturnsEmptySequence()
        {
            // Arrange
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'a' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'b' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            Assert.Empty(result.ToArray());
        }

        /// <summary>
        /// Replace - 置換対象が存在しない場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_OldValueNotFound_ReturnsOriginalSequence()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'x' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'y' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            Assert.Equal(input, result.ToArray());
        }

        /// <summary>
        /// Replace - 先頭に置換対象が存在する場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_OldValueAtStart_ReplacesCorrectly()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'h' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'J' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'J', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            Assert.Equal(expected, result.ToArray());
        }

        /// <summary>
        /// Replace - 中央に置換対象が存在する場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_OldValueInMiddle_ReplacesCorrectly()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'l', (byte)'l' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'L', (byte)'L' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'h', (byte)'e', (byte)'L', (byte)'L', (byte)'o' };
            Assert.Equal(expected, result.ToArray());
        }

        /// <summary>
        /// Replace - 末尾に置換対象が存在する場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_OldValueAtEnd_ReplacesCorrectly()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'o' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'O' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'O' };
            Assert.Equal(expected, result.ToArray());
        }

        /// <summary>
        /// Replace - 複数の置換対象が存在する場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_MultipleOccurrences_ReplacesAll()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'a', (byte)'b', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'a' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'X' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'X', (byte)'b', (byte)'X', (byte)'b', (byte)'X' };
            Assert.Equal(expected, result.ToArray());
        }

        /// <summary>
        /// Replace - 空の oldvalue を指定した場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_EmptyOldValue_ReturnsOriginalSequence()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(Array.Empty<byte>());
            var newValue = new Utf8StringSpan(new byte[] { (byte)'X' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            Assert.Equal(input, result.ToArray());
        }

        /// <summary>
        /// Replace - 空の newValue を指定した場合（削除）
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_EmptyNewValue_RemovesOldValue()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'l', (byte)'l' });
            var newValue = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'h', (byte)'e', (byte)'o' };
            Assert.Equal(expected, result.ToArray());
        }

        /// <summary>
        /// Replace - 置換対象が完全一致する場合
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_FullMatch_ReplacesEntireContent()
        {
            // Arrange
            var input = new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'w', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            Assert.Equal(expected, result.ToArray());
        }

        /// <summary>
        /// Replace - 置換前後で長さが変わる場合（ newValue が長い）
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_NewValueLonger_ExpandsResult()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'a' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'X', (byte)'Y', (byte)'Z' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'X', (byte)'Y', (byte)'Z', (byte)'b', (byte)'X', (byte)'Y', (byte)'Z' };
            Assert.Equal(expected, result.ToArray());
        }

        /// <summary>
        /// Replace - 置換前後で長さが変わる場合（ newValue が短い）
        /// </summary>
        [Fact]
        public void Replace_Utf8StringMemory_NewValueShorter_ShinksResult()
        {
            // Arrange
            var input = new byte[] { (byte)'X', (byte)'Y', (byte)'Z', (byte)'b', (byte)'X', (byte)'Y', (byte)'Z' };
            var memory = new Utf8StringMemory(input);
            var oldValue = new Utf8StringSpan(new byte[] { (byte)'X', (byte)'Y', (byte)'Z' });
            var newValue = new Utf8StringSpan(new byte[] { (byte)'a' });

            // Act
            var result = memory.Replace(oldValue, newValue);

            // Assert
            var expected = new byte[] { (byte)'a', (byte)'b', (byte)'a' };
            Assert.Equal(expected, result.ToArray());
        }

        #endregion

    }
}
