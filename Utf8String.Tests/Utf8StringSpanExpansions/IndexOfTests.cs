// Copyright (c) 2026 Qwen (AI)

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpanExpansions.IndexOf メソッドの単体テスト
    /// </summary>
    public class Utf8StringSpanExpansions_IndexOfTests
    {
        #region int IndexOf(this Utf8StringSpan self, byte value)

        /// <summary>
        /// IndexOf - Utf8StringSpan で空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmptySpan_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で先頭に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueAtStart_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'a';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で中央に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で末尾に検索値が存在する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueAtEnd_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'c';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で検索値が存在しない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'z';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で重複した検索値が存在する場合、最初のインデックスを返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_DuplicateValues_ReturnsFirstIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'b', (byte)'d' };
            var span = new Utf8StringSpan(input);
            byte value = (byte)'b';

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で境界値 0 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ValueZero_FoundAtStart()
        {
            // Arrange
            var input = new byte[] { 0, (byte)'a', (byte)'b' };
            var span = new Utf8StringSpan(input);
            byte value = 0;

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で境界値 255 を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Value255_FoundAtEnd()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', 255 };
            var span = new Utf8StringSpan(input);
            byte value = 255;

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(2, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, char value)

        /// <summary>
        /// IndexOf - 日本語文字（3 バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseChar_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = '世'; // 3 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(15, result); // "こんにちは" は 15 バイト（5 文字×3 バイト）、"世" は 16 バイト目から
        }

        /// <summary>
        /// IndexOf - アラビア語文字（2 バイト）を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicChar_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            char value = 'ع'; // 2 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(17, result); // "مرحبا" は 10 バイト、" " は 1 バイト、"بالعالم" は 11 バイト、"ع" は 18 バイト目から
        }

        /// <summary>
        /// IndexOf - 日本語文字が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseCharNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = 'x'; // 存在しない文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseCharAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var span = new Utf8StringSpan(input);
            char value = '世'; // 先頭の 3 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseCharAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            char value = '界'; // 末尾の 3 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(18, result); // "こんにちは" は 15 バイト、"世" は 15-17 バイト、"界" は 18-20 バイト
        }

        /// <summary>
        /// IndexOf - アラビア語文字が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicCharAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("عالم مرحبا");
            var span = new Utf8StringSpan(input);
            char value = 'ع'; // 先頭の 2 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - アラビア語文字が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicCharAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            char value = 'ل'; // 末尾近くの 2 バイト文字

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(15, result); // "ل" は 16 バイト目から
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Rune value)

        /// <summary>
        /// IndexOf - 日本語文字（3 バイト）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('世');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(15, result);
        }

        /// <summary>
        /// IndexOf - アラビア語文字（2 バイト）の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_ArabicRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("مرحبا بالعالم");
            var span = new Utf8StringSpan(input);
            var value = new Rune('ع');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(17, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune を検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmoticoneRune_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello😀World");
            var span = new Utf8StringSpan(input);
            var value = new Rune(0x1F600);

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(5, result); // "Hello" は 5 バイト、"😀" は 6 バイト目から（4 バイト）
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRuneNotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('x');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRuneAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("世界こんにちは");
            var span = new Utf8StringSpan(input);
            var value = new Rune('世');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 日本語文字の Rune が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_JapaneseRuneAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var value = new Rune('界');

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(18, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が先頭に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmoticoneRuneAtStart_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("😀HelloWorld");
            var span = new Utf8StringSpan(input);
            var value = new Rune(0x1F600);

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// IndexOf - 4 バイト絵文字の Rune が末尾に存在する場合（境界値チェック）
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_EmoticoneRuneAtEnd_BoundaryCheck()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("HelloWorld😀");
            var span = new Utf8StringSpan(input);
            var value = new Rune(0x1F600);

            // Act
            var result = span.IndexOf(value);

            // Assert
            Assert.Equal(10, result); // "HelloWorld" は 10 バイト
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Utf8StringMemory value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringMemory(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を CurrentCulture 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_CurrentCulture_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abÇdef"); // Ç は 2 バイト (C7)
            var span = new Utf8StringSpan(input);
            var value = Encoding.UTF8.GetBytes("cç"); // ç は 2 バイト (E7)
            var valueMemory = new Utf8StringMemory(value);

            // Act
            var result = span.IndexOf(valueMemory, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            // 'ç' と 'Ç' は CurrentCultureIgnoreCase で一致しない
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringMemory を CurrentCulture 比較で検索し、異なるバイト数で一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_CurrentCulture_DifferentByteCount_ReturnsCorrectByteIndex()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var input = Encoding.UTF8.GetBytes("あbcİdef");
                var span = new Utf8StringSpan(input);
                var value = Encoding.UTF8.GetBytes("i"); // 'i' (1 バイト：69)
                var valueMemory = new Utf8StringMemory(value);

                // Act
                var result = span.IndexOf(valueMemory, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                // 'İ' は Turkish I で、CurrentCultureIgnoreCase では 'i' と一致する可能性がある
                Assert.Equal(5, result); // 'İ' の位置（5 バイト目）
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Utf8StringSequence value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'x', (byte)'y' });

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(new byte[] { (byte)'c', (byte)'d' });

            // Act
            var result = span.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を CurrentCulture 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_CurrentCulture_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abÇdef"); // Ç は 2 バイト (C7)
            var span = new Utf8StringSpan(input);
            var value = Encoding.UTF8.GetBytes("cç"); // ç は 2 バイト (E7)
            var valueSequence = new Utf8StringSequence(value);

            // Act
            var result = span.IndexOf(valueSequence, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            // 'ç' と 'Ç' は CurrentCultureIgnoreCase で一致しない
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を CurrentCulture 比較で検索し、異なるバイト数で一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_CurrentCulture_DifferentByteCount_ReturnsCorrectByteIndex()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var input = Encoding.UTF8.GetBytes("あbcİdef");
                var span = new Utf8StringSpan(input);
                var value = Encoding.UTF8.GetBytes("i"); // 'i' (1 バイト：69)
                var valueSequence = new Utf8StringSequence(value);

                // Act
                var result = span.IndexOf(valueSequence, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                // 'İ' は Turkish I で、CurrentCultureIgnoreCase では 'i' と一致する可能性がある
                Assert.Equal(5, result); // 'İ' の位置（5 バイト目）
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSequence を空のパターンで検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_EmptyPattern_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var value = new Utf8StringSequence(Array.Empty<byte>());

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan self, Utf8StringSpan value, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を Ordinal 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_Ordinal_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var valueBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を Ordinal 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_Ordinal_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var valueBytes = new byte[] { (byte)'x', (byte)'y' };
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を OrdinalIgnoreCase 比較で検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OrdinalIgnoreCase_ReturnsCorrectIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B', (byte)'C', (byte)'D' };
            var span = new Utf8StringSpan(input);
            var valueBytes = new byte[] { (byte)'c', (byte)'d' };
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を CurrentCulture 比較で検索し、見つからない場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_CurrentCulture_NotFound_ReturnsMinusOne()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abÇdef"); // Ç は 2 バイト (C7)
            var span = new Utf8StringSpan(input);
            var valueBytes = Encoding.UTF8.GetBytes("cç"); // ç は 2 バイト (E7)
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.CurrentCultureIgnoreCase);

            // Assert
            // 'ç' と 'Ç' は CurrentCultureIgnoreCase で一致しない
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を CurrentCulture 比較で検索し、異なるバイト数で一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_CurrentCulture_DifferentByteCount_ReturnsCorrectByteIndex()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var input = Encoding.UTF8.GetBytes("あbcİdef");
                var span = new Utf8StringSpan(input);
                var valueBytes = Encoding.UTF8.GetBytes("i"); // 'i' (1 バイト：69)
                var value = new Utf8StringSpan(valueBytes);

                // Act
                var result = span.IndexOf(value, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                // 'İ' は Turkish I で、CurrentCultureIgnoreCase では 'i' と一致する可能性がある
                Assert.Equal(5, result); // 'İ' の位置（3 バイト目）
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - Utf8StringSpan で Utf8StringSpan を空のパターンで検索する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_EmptyPattern_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var valueBytes = Array.Empty<byte>();
            var value = new Utf8StringSpan(valueBytes);

            // Act
            var result = span.IndexOf(value, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan source, Utf8StringMemory value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のメモリを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あİbcİdef"));
                var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.IndexOf(in valueMemory, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var span = new Utf8StringSpan(input);
                var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - 中ほどで一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_MatchInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xxxhelloxxx");
            var span = new Utf8StringSpan(input);
            var valueMemory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueMemory, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
            Assert.Equal(5, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan source, Utf8StringSequence value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のシーケンスを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あİbcİdef"));
                var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.IndexOf(in sequence, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var span = new Utf8StringSpan(input);
                var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = span.IndexOf(in sequence, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - 中ほどで一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_MatchInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xxxhelloxxx");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
            Assert.Equal(5, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan source, Utf8StringSpan value, out int matchLength, StringComparison comparisonType)

        /// <summary>
        /// IndexOf - 空のスパンを検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (OrdinalIgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_OrdinalIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result); // 1 番目の「こんにちは」の位置
            Assert.Equal(15, matchLength); // 「こんにちは」は 15 バイト (5 文字×3 バイト)
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("日本"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - カルチャー依存で異なるバイト数で一致 - トルコ語
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_DifferentByteCount_CultureDependent_ReturnsCorrectMatchLength()
        {
            // スレッドの現在のカルチャをトルコ語 (tr-TR) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                // Arrange
                // 'I' (1 バイト) と 'İ' (2 バイト：D0 69) の比較
                var source = new Utf8StringSpan(Encoding.UTF8.GetBytes("あİbcİdef"));
                var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("i"));
                int matchLength;

                // Act
                var result = source.IndexOf(in valueSpan, out matchLength, StringComparison.CurrentCultureIgnoreCase);

                // Assert
                Assert.Equal(3, result); // 最初の 'İ' の位置
                Assert.Equal(2, matchLength); // 'İ' は 2 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - カルチャー依存比較 (InvariantCultureIgnoreCase) で大文字小文字を区別しない一致
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_InvariantCultureIgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // スレッドの現在のカルチャを日本語 (ja-JP) に変更
            CultureInfo originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ja-JP");

                // Arrange
                var input = Encoding.UTF8.GetBytes("Hello hello HeLLo");
                var span = new Utf8StringSpan(input);
                var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
                int matchLength;

                // Act
                var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.InvariantCultureIgnoreCase);

                // Assert
                Assert.Equal(0, result); // 「Hello」の位置
                Assert.Equal(5, matchLength); // 「hello」は 5 バイト
            }
            finally
            {
                // 元のカルチャに戻す
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - 中ほどで一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_MatchInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xxxhelloxxx");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, StringComparison.Ordinal);

            // Assert
            Assert.Equal(3, result);
            Assert.Equal(5, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan source, Utf8StringMemory value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringMemory を空の場合、インデックス 0 を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_EmptyMemory_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (IgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_IgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.IgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(15, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("日本"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - 中ほどで一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringMemory_OutMatchLength_CompareInfo_MatchInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xxxhelloxxx");
            var span = new Utf8StringSpan(input);
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in memory, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(3, result);
            Assert.Equal(5, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan source, Utf8StringSequence value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringSequence を空の場合、インデックス 0 を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_EmptySequence_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence();
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (IgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_IgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.IgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(15, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("日本"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - 中ほどで一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSequence_OutMatchLength_CompareInfo_MatchInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xxxhelloxxx");
            var span = new Utf8StringSpan(input);
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in sequence, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(3, result);
            Assert.Equal(5, matchLength);
        }

        #endregion

        #region int IndexOf(this Utf8StringSpan source, Utf8StringSpan value, out int matchLength, CompareInfo compareInfo, CompareOptions options)

        /// <summary>
        /// IndexOf - Utf8StringSpan を空の場合、インデックス 0 を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_EmptySpan_ReturnsZero()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Array.Empty<byte>());
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 単純な ASCII 文字列で一致した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_SimpleAscii_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world hello");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 存在しない文字列を検索した場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("hello world");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("xyz"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 大文字小文字を無視して一致した場合 (IgnoreCase)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_IgnoreCase_CaseInsensitiveMatch_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("Hello World HELLO");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.IgnoreCase);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(5, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致した場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_Japanese_Ordinal_Match_ReturnsCorrectIndexAndMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界こんにちは");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("こんにちは"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(15, matchLength);
        }

        /// <summary>
        /// IndexOf - 日本語文字列で一致しない場合 (Ordinal)
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_Japanese_Ordinal_NoMatch_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("日本"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.Ordinal);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソース文字列が空の場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_EmptySource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：検索文字列がソースより長い場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_ValueLongerThanSource_ReturnsMinusOneAndZeroMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abc");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("abcdef"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(-1, result);
            Assert.Equal(0, matchLength);
        }

        /// <summary>
        /// IndexOf - 境界値：ソースと検索文字列が完全に一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_SourceEqualsValue_ReturnsZeroAndFullMatchLength()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("test");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("test"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(4, matchLength);
        }

        /// <summary>
        /// IndexOf - 複数の一致がある場合、最初の一致を返す
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_MultipleMatches_ReturnsFirstMatch()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("abcabcabc");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("abc"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(0, result);
            Assert.Equal(3, matchLength);
        }

        /// <summary>
        /// IndexOf - 中ほどで一致する場合
        /// </summary>
        [Fact]
        public void IndexOf_Utf8StringSpan_Utf8StringSpan_OutMatchLength_CompareInfo_MatchInMiddle_ReturnsCorrectIndex()
        {
            // Arrange
            var input = Encoding.UTF8.GetBytes("xxxhelloxxx");
            var span = new Utf8StringSpan(input);
            var valueSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("hello"));
            int matchLength;
            var compareInfo = CultureInfo.CurrentCulture.CompareInfo;

            // Act
            var result = span.IndexOf(in valueSpan, out matchLength, compareInfo, CompareOptions.None);

            // Assert
            Assert.Equal(3, result);
            Assert.Equal(5, matchLength);
        }

        #endregion
    }
}
