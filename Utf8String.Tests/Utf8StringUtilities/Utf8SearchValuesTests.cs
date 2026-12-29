// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Diagnostics;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8SearchValues クラスの単体テスト
    /// </summary>
    public class Utf8SearchValuesTests
    {
        #region Utf8SearchValues(params scoped ReadOnlySpan<Utf8StringMemory> values)

        /// <summary>
        /// Utf8StringMemory 配列コンストラクタ - 単一の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMemory_SingleValue_CreatesInstance()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var searchValues = new Utf8SearchValues(memory);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(3, searchValues.Concatenated.Length);
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal(3, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
        }

        /// <summary>
        /// Utf8StringMemory 配列コンストラクタ - 複数の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMemory_MultipleValues_CreatesInstance()
        {
            // Arrange
            var memory1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var memory2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d', (byte)'e' });
            var memory3 = new Utf8StringMemory(new byte[] { (byte)'f' });

            // Act
            var searchValues = new Utf8SearchValues(memory1, memory2, memory3);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(6, searchValues.Concatenated.Length);
            Assert.Equal(3, searchValues.Ranges.Length);
            Assert.Equal((byte)'a', searchValues.Concatenated[0]);
            Assert.Equal((byte)'b', searchValues.Concatenated[1]);
            Assert.Equal((byte)'c', searchValues.Concatenated[2]);
            Assert.Equal((byte)'d', searchValues.Concatenated[3]);
            Assert.Equal((byte)'e', searchValues.Concatenated[4]);
            Assert.Equal((byte)'f', searchValues.Concatenated[5]);
            Assert.Equal(2, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
            Assert.Equal(3, searchValues.Ranges[1].End.Value - searchValues.Ranges[1].Start.Value);
            Assert.Equal(1, searchValues.Ranges[2].End.Value - searchValues.Ranges[2].Start.Value);
        }

        /// <summary>
        /// Utf8StringMemory 配列コンストラクタ - 空の配列を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMemory_EmptyArray_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            Utf8StringMemory[] values = Array.Empty<Utf8StringMemory>();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(values));
        }

        /// <summary>
        /// Utf8StringMemory 配列コンストラクタ - 長さが 0 の Utf8StringMemory を含む場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMemory_ContainsEmptyMemory_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var memory1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var emptyMemory = new Utf8StringMemory(Array.Empty<byte>());
            var memory2 = new Utf8StringMemory(new byte[] { (byte)'b' });

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(memory1, emptyMemory, memory2));
        }

        /// <summary>
        /// Utf8StringMemory 配列コンストラクタ - 境界値として単一バイトを指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMemory_SingleByteValue_CreatesInstance()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'x' });

            // Act
            var searchValues = new Utf8SearchValues(memory);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(1, searchValues.Concatenated.Length);
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal((byte)'x', searchValues.Concatenated[0]);
        }

        /// <summary>
        /// Utf8StringMemory 配列コンストラクタ - 複数の単一バイトを指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMemory_MultipleSingleByteValues_CreatesInstance()
        {
            // Arrange
            var memory1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var memory2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var memory3 = new Utf8StringMemory(new byte[] { (byte)'c' });

            // Act
            var searchValues = new Utf8SearchValues(memory1, memory2, memory3);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(3, searchValues.Concatenated.Length);
            Assert.Equal(3, searchValues.Ranges.Length);
            Assert.Equal(1, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
            Assert.Equal(1, searchValues.Ranges[1].End.Value - searchValues.Ranges[1].Start.Value);
            Assert.Equal(1, searchValues.Ranges[2].End.Value - searchValues.Ranges[2].Start.Value);
        }

        #endregion

        #region Utf8SearchValues(scoped in Utf8StringMultiSpan values)

        /// <summary>
        /// Utf8StringMultiSpan コンストラクタ - 単一の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMultiSpan_SingleValue_CreatesInstance()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' });

            // Act
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(memory));

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(3, searchValues.Concatenated.Length);
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal(3, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
        }

        /// <summary>
        /// Utf8StringMultiSpan コンストラクタ - 複数の Utf8StringMemory を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMultiSpan_MultipleValues_CreatesInstance()
        {
            // Arrange
            var memory1 = new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' });
            var memory2 = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d', (byte)'e' });
            var memory3 = new Utf8StringMemory(new byte[] { (byte)'f' });

            // Act
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(memory1, memory2, memory3));

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(6, searchValues.Concatenated.Length);
            Assert.Equal(3, searchValues.Ranges.Length);
            Assert.Equal((byte)'a', searchValues.Concatenated[0]);
            Assert.Equal((byte)'b', searchValues.Concatenated[1]);
            Assert.Equal((byte)'c', searchValues.Concatenated[2]);
            Assert.Equal((byte)'d', searchValues.Concatenated[3]);
            Assert.Equal((byte)'e', searchValues.Concatenated[4]);
            Assert.Equal((byte)'f', searchValues.Concatenated[5]);
            Assert.Equal(2, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
            Assert.Equal(3, searchValues.Ranges[1].End.Value - searchValues.Ranges[1].Start.Value);
            Assert.Equal(1, searchValues.Ranges[2].End.Value - searchValues.Ranges[2].Start.Value);
        }

        /// <summary>
        /// Utf8StringMultiSpan コンストラクタ - 空の Utf8StringMultiSpan を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMultiSpan_EmptyMultiSpan_ThrowsArgumentOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(default(Utf8StringMultiSpan)));
        }

        /// <summary>
        /// Utf8StringMultiSpan コンストラクタ - 長さが 0 の Utf8StringMemory を含む場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMultiSpan_ContainsEmptyMemory_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var memory1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var emptyMemory = new Utf8StringMemory(Array.Empty<byte>());
            var memory2 = new Utf8StringMemory(new byte[] { (byte)'b' });

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new Utf8StringMultiSpan(memory1, emptyMemory, memory2)));
        }

        /// <summary>
        /// Utf8StringMultiSpan コンストラクタ - 境界値として単一バイトを指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMultiSpan_SingleByteValue_CreatesInstance()
        {
            // Arrange
            var memory = new Utf8StringMemory(new byte[] { (byte)'x' });

            // Act
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(memory));

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(1, searchValues.Concatenated.Length);
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal((byte)'x', searchValues.Concatenated[0]);
        }

        /// <summary>
        /// Utf8StringMultiSpan コンストラクタ - 複数の単一バイトを指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Utf8StringMultiSpan_MultipleSingleByteValues_CreatesInstance()
        {
            // Arrange
            var memory1 = new Utf8StringMemory(new byte[] { (byte)'a' });
            var memory2 = new Utf8StringMemory(new byte[] { (byte)'b' });
            var memory3 = new Utf8StringMemory(new byte[] { (byte)'c' });

            // Act
            var searchValues = new Utf8SearchValues(new Utf8StringMultiSpan(memory1, memory2, memory3));

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(3, searchValues.Concatenated.Length);
            Assert.Equal(3, searchValues.Ranges.Length);
            Assert.Equal(1, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
            Assert.Equal(1, searchValues.Ranges[1].End.Value - searchValues.Ranges[1].Start.Value);
            Assert.Equal(1, searchValues.Ranges[2].End.Value - searchValues.Ranges[2].Start.Value);
        }

        #endregion

        #region Utf8SearchValues(params scoped ReadOnlySpan<char> values)

        /// <summary>
        /// 文字配列コンストラクタ - 単一の文字を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Char_SingleValue_CreatesInstance()
        {
            // Arrange
            char[] values = new char[] { 'a' };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(1, searchValues.Concatenated.Length);
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal((byte)'a', searchValues.Concatenated[0]);
        }

        /// <summary>
        /// 文字配列コンストラクタ - 複数の文字を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Char_MultipleValues_CreatesInstance()
        {
            // Arrange
            char[] values = new char[] { 'a', 'b', 'c', 'd' };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(4, searchValues.Concatenated.Length);
            Assert.Equal(4, searchValues.Ranges.Length);
            Assert.Equal((byte)'a', searchValues.Concatenated[0]);
            Assert.Equal((byte)'b', searchValues.Concatenated[1]);
            Assert.Equal((byte)'c', searchValues.Concatenated[2]);
            Assert.Equal((byte)'d', searchValues.Concatenated[3]);
            Assert.Equal(1, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
            Assert.Equal(1, searchValues.Ranges[1].End.Value - searchValues.Ranges[1].Start.Value);
            Assert.Equal(1, searchValues.Ranges[2].End.Value - searchValues.Ranges[2].Start.Value);
            Assert.Equal(1, searchValues.Ranges[3].End.Value - searchValues.Ranges[3].Start.Value);
        }

        /// <summary>
        /// 文字配列コンストラクタ - 空の配列を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Char_EmptyArray_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            char[] values = Array.Empty<char>();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(values));
        }

        /// <summary>
        /// 文字配列コンストラクタ - 境界値として ASCII 文字を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Char_AsciiValues_CreatesInstance()
        {
            // Arrange
            char[] values = new char[] { 'A', 'Z', 'a', 'z', '0', '9' };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(6, searchValues.Concatenated.Length);
            Assert.Equal(6, searchValues.Ranges.Length);
        }

        /// <summary>
        /// 文字配列コンストラクタ - 多言語文字（UTF-8 で複数バイト）を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Char_MultiByteUtf8Chars_CreatesInstance()
        {
            // Arrange
            char[] values = new char[] { 'α', 'β', 'γ' }; // グリーク文字

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(6, searchValues.Concatenated.Length); // 各文字が 2 バイト
            Assert.Equal(3, searchValues.Ranges.Length);
            Assert.Equal(2, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
            Assert.Equal(2, searchValues.Ranges[1].End.Value - searchValues.Ranges[1].Start.Value);
            Assert.Equal(2, searchValues.Ranges[2].End.Value - searchValues.Ranges[2].Start.Value);
            Assert.True(searchValues.SearchBytes.Contains(searchValues.Concatenated[0]));
            Assert.True(searchValues.SearchBytes.Contains(searchValues.Concatenated[2]));
            Assert.True(searchValues.SearchBytes.Contains(searchValues.Concatenated[4]));
            Assert.False(searchValues.SearchBytes.Contains(0));
        }

        /// <summary>
        /// 文字配列コンストラクタ - 境界値として最小の文字を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Char_MinCharValue_CreatesInstance()
        {
            // Arrange
            char[] values = new char[] { char.MinValue };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(1, searchValues.Concatenated.Length);
            Assert.Equal(0, searchValues.Concatenated[0]);
        }

        /// <summary>
        /// 文字配列コンストラクタ - 境界値として最大の文字を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Char_MaxCharValue_CreatesInstance()
        {
            // Arrange
            char[] values = new char[] { char.MaxValue };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(3, searchValues.Concatenated.Length); // char.MaxValue は UTF-8 で 3 バイト
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal(3, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
        }

        #endregion

        #region Utf8SearchValues(params scoped ReadOnlySpan<Rune> values)

        /// <summary>
        /// Rune 配列コンストラクタ - 単一の Rune を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Rune_SingleValue_CreatesInstance()
        {
            // Arrange
            var rune = new Rune('A');
            Rune[] values = new Rune[] { rune };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(1, searchValues.Concatenated.Length);
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal((byte)'A', searchValues.Concatenated[0]);
        }

        /// <summary>
        /// Rune 配列コンストラクタ - 複数の Rune を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Rune_MultipleValues_CreatesInstance()
        {
            // Arrange
            Rune[] values = new Rune[] { new Rune('a'), new Rune('b'), new Rune('c') };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(3, searchValues.Concatenated.Length);
            Assert.Equal(3, searchValues.Ranges.Length);
            Assert.Equal((byte)'a', searchValues.Concatenated[0]);
            Assert.Equal((byte)'b', searchValues.Concatenated[1]);
            Assert.Equal((byte)'c', searchValues.Concatenated[2]);
        }

        /// <summary>
        /// Rune 配列コンストラクタ - 空の配列を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Rune_EmptyArray_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            Rune[] values = Array.Empty<Rune>();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(values));
        }

        /// <summary>
        /// Rune 配列コンストラクタ - 境界値として最小の Rune を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Rune_MinValue_CreatesInstance()
        {
            // Arrange
            Rune[] values = new Rune[] { default(Rune) };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(1, searchValues.Concatenated.Length);
            Assert.Equal(0, searchValues.Concatenated[0]);
        }

        /// <summary>
        /// Rune 配列コンストラクタ - 境界値として最大の Rune を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Rune_MaxValue_CreatesInstance()
        {
            // Arrange
            Rune[] values = new Rune[] { new Rune(0x10FFFF) };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(4, searchValues.Concatenated.Length); // 0x10FFFF は UTF-8 で 4 バイト
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal(4, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
        }

        /// <summary>
        /// Rune 配列コンストラクタ - 多言語文字（サロゲートペア）を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Rune_SupplementaryCharacters_CreatesInstance()
        {
            // Arrange
            // 絵文字（サロゲートペアが必要な文字）
            var emoji = new Rune(0x1F600); // 😀
            Rune[] values = new Rune[] { emoji };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(4, searchValues.Concatenated.Length); // 絵文字は UTF-8 で 4 バイト
            Assert.Equal(1, searchValues.Ranges.Length);
            Assert.Equal(4, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
        }

        /// <summary>
        /// Rune 配列コンストラクタ - 複数の異なるバイト長の Rune を指定した場合
        /// </summary>
        [Fact]
        public void Constructor_Rune_MixedByteLengthRunes_CreatesInstance()
        {
            // Arrange
            Rune[] values = new Rune[] {
                new Rune('A'),      // 1 バイト
                new Rune('α'),      // 2 バイト
                new Rune('中'),     // 3 バイト
                new Rune(0x1F600)   // 4 バイト
            };

            // Act
            var searchValues = new Utf8SearchValues(values);

            // Assert
            Assert.NotNull(searchValues);
            Assert.Equal(10, searchValues.Concatenated.Length); // 1+2+3+4 = 10
            Assert.Equal(4, searchValues.Ranges.Length);
            Assert.Equal(1, searchValues.Ranges[0].End.Value - searchValues.Ranges[0].Start.Value);
            Assert.Equal(2, searchValues.Ranges[1].End.Value - searchValues.Ranges[1].Start.Value);
            Assert.Equal(3, searchValues.Ranges[2].End.Value - searchValues.Ranges[2].Start.Value);
            Assert.Equal(4, searchValues.Ranges[3].End.Value - searchValues.Ranges[3].Start.Value);
            Assert.True(searchValues.SearchBytes.Contains(searchValues.Concatenated[0]));
            Assert.True(searchValues.SearchBytes.Contains(searchValues.Concatenated[1]));
            Assert.True(searchValues.SearchBytes.Contains(searchValues.Concatenated[3]));
            Assert.True(searchValues.SearchBytes.Contains(searchValues.Concatenated[6]));
            Assert.False(searchValues.SearchBytes.Contains(0));

        }

        #endregion

        #region Utf8SearchValues(string values)

        /// <summary>
        /// 文字列コンストラクタ - 文字列を指定した場合（非推奨オーバーロード）
        /// </summary>
        [Fact]
        public void Constructor_String_ThrowsNotSupportedException()
        {
            // Arrange
            dynamic values = "test";

            // Act & Assert
            Assert.Throws<NotSupportedException>(() => new Utf8SearchValues(values));
        }

        /// <summary>
        /// 文字列コンストラクタ - 空の文字列を指定した場合（非推奨オーバーロード）
        /// </summary>
        [Fact]
        public void Constructor_String_EmptyString_ThrowsNotSupportedException()
        {
            // Arrange
            dynamic values = string.Empty;

            // Act & Assert
            Assert.Throws<NotSupportedException>(() => new Utf8SearchValues(values));
        }

        #endregion
    }
}
