using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.StartsWithAnyIndex メソッドの単体テスト
    /// </summary>
    public class StartsWithAnyIndexTests
    {
        #region int StartsWithAnyIndex(this Utf8StringMemory self, ReadOnlySpan<Utf8StringMemory> values, StringComparison comparisonType)

        /// <summary>
        /// StartsWithAnyIndex - 空の値配列を指定した場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_EmptyValuesArray_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var values = Array.Empty<Utf8StringMemory>();

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が最初の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_FirstValueMatches_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が途中の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_MiddleValueMatches_ReturnsMiddleIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が最後の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_LastValueMatches_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭がどの値とも一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_NoValueMatches_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' }),
                new Utf8StringMemory(new byte[] { (byte)'m', (byte)'n' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値そのものと完全に一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_InputEqualsValue_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値より長い場合、先頭が一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_InputLongerThanValue_HeadMatches_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値より短い場合、一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_InputShorterThanValue_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 空の入力文字列を指定した場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_EmptyInput_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a' }),
                new Utf8StringMemory(new byte[] { (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 空の値を配列に含めた場合、一致しない
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_EmptyValueInArray_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - Ordinal 比較で大文字小文字を区別する場合、一致しない
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_OrdinalCaseSensitive_NotMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - OrdinalIgnoreCase 比較で大文字小文字を区別しない場合、一致する
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_OrdinalIgnoreCase_CaseInsensitive_Match_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 複数の値が一致する場合、最初の一致するインデックスを返す
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_MultipleValuesMatch_ReturnsFirstMatchIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'a' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 単一バイトの入力と単一バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_SingleByteInputAndValue_Match_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 単一バイトの入力と単一バイトの値で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_SingleByteInputAndValue_NotMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var memory = new Utf8StringMemory(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 境界値：非常に長い入力文字列で先頭が一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringMemory_LongInput_HeadMatches_ReturnsZero()
        {
            // Arrange
            var inputBytes = new byte[1000];
            Array.Fill(inputBytes, (byte)'a');
            inputBytes[0] = (byte)'x';
            var memory = new Utf8StringMemory(inputBytes);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x' })
            };

            // Act
            var result = memory.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int StartsWithAnyIndex(this Utf8StringSequence self, ReadOnlySpan<Utf8StringMemory> values, StringComparison comparisonType)

        /// <summary>
        /// StartsWithAnyIndex - 空の値配列を指定した場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_EmptyValuesArray_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var values = Array.Empty<Utf8StringMemory>();

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が最初の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_FirstValueMatches_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が途中の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_MiddleValueMatches_ReturnsMiddleIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が最後の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_LastValueMatches_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭がどの値とも一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_NoValueMatches_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' }),
                new Utf8StringMemory(new byte[] { (byte)'m', (byte)'n' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値そのものと完全に一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_InputEqualsValue_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値より長い場合、先頭が一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_InputLongerThanValue_HeadMatches_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値より短い場合、一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_InputShorterThanValue_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 空の入力文字列を指定した場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_EmptyInput_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a' }),
                new Utf8StringMemory(new byte[] { (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 空の値を配列に含めた場合、一致しない
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_EmptyValueInArray_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - Ordinal 比較で大文字小文字を区別する場合、一致しない
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_OrdinalCaseSensitive_NotMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - OrdinalIgnoreCase 比較で大文字小文字を区別しない場合、一致する
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_OrdinalIgnoreCase_CaseInsensitive_Match_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 複数の値が一致する場合、最初の一致するインデックスを返す
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_MultipleValuesMatch_ReturnsFirstMatchIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'a' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 単一バイトの入力と単一バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_SingleByteInputAndValue_Match_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 単一バイトの入力と単一バイトの値で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_SingleByteInputAndValue_NotMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var sequence = new Utf8StringSequence(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 境界値：非常に長い入力文字列で先頭が一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSequence_LongInput_HeadMatches_ReturnsZero()
        {
            // Arrange
            var inputBytes = new byte[1000];
            Array.Fill(inputBytes, (byte)'a');
            inputBytes[0] = (byte)'x';
            var sequence = new Utf8StringSequence(inputBytes);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x' })
            };

            // Act
            var result = sequence.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region int StartsWithAnyIndex(this Utf8StringSpan self, ReadOnlySpan<Utf8StringMemory> values, StringComparison comparisonType)

        /// <summary>
        /// StartsWithAnyIndex - 空の値配列を指定した場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_EmptyValuesArray_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var values = Array.Empty<Utf8StringMemory>();

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が最初の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_FirstValueMatches_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が途中の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_MiddleValueMatches_ReturnsMiddleIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭が最後の値と一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_LastValueMatches_ReturnsLastIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(2, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 先頭がどの値とも一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_NoValueMatches_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x', (byte)'y' }),
                new Utf8StringMemory(new byte[] { (byte)'p', (byte)'q' }),
                new Utf8StringMemory(new byte[] { (byte)'m', (byte)'n' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値そのものと完全に一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_InputEqualsValue_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値より長い場合、先頭が一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_InputLongerThanValue_HeadMatches_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 入力文字列が値より短い場合、一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_InputShorterThanValue_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 空の入力文字列を指定した場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_EmptyInput_ReturnsMinusOne()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a' }),
                new Utf8StringMemory(new byte[] { (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 空の値を配列に含めた場合、一致しない
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_EmptyValueInArray_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(new byte[] { (byte)'x' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - Ordinal 比較で大文字小文字を区別する場合、一致しない
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_OrdinalCaseSensitive_NotMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - OrdinalIgnoreCase 比較で大文字小文字を区別しない場合、一致する
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_OrdinalIgnoreCase_CaseInsensitive_Match_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'A', (byte)'B' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 複数の値が一致する場合、最初の一致するインデックスを返す
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_MultipleValuesMatch_ReturnsFirstMatchIndex()
        {
            // Arrange
            var input = new byte[] { (byte)'a', (byte)'b', (byte)'c' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x' }),
                new Utf8StringMemory(new byte[] { (byte)'a' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b' }),
                new Utf8StringMemory(new byte[] { (byte)'a', (byte)'b', (byte)'c' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 単一バイトの入力と単一バイトの値で一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_SingleByteInputAndValue_Match_ReturnsZero()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'a' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 単一バイトの入力と単一バイトの値で一致しない場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_SingleByteInputAndValue_NotMatch_ReturnsMinusOne()
        {
            // Arrange
            var input = new byte[] { (byte)'a' };
            var span = new Utf8StringSpan(input);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'b' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(-1, result);
        }

        /// <summary>
        /// StartsWithAnyIndex - 境界値：非常に長い入力文字列で先頭が一致する場合
        /// </summary>
        [Fact]
        public void StartsWithAnyIndex_Utf8StringSpan_LongInput_HeadMatches_ReturnsZero()
        {
            // Arrange
            var inputBytes = new byte[1000];
            Array.Fill(inputBytes, (byte)'a');
            inputBytes[0] = (byte)'x';
            var span = new Utf8StringSpan(inputBytes);
            var values = new[]
            {
                new Utf8StringMemory(new byte[] { (byte)'x' })
            };

            // Act
            var result = span.StartsWithAnyIndex(values, StringComparison.Ordinal);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion
    }
}
