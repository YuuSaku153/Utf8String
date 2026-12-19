// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// YuuSaku.Text.Utf8String.Join メソッドの単体テスト
    /// </summary>
    public class Utf8StringJoin_JoinTests
    {
        #region Join(Utf8StringSpan separator, params scoped ReadOnlySpan<Utf8StringMemory> values)

        /// <summary>
        /// Join - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringMemory_EmptySpan_ReturnsDefault()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            ReadOnlySpan<Utf8StringMemory> values = Array.Empty<Utf8StringMemory>();

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal(default(Utf8StringSequence), result);
        }

        /// <summary>
        /// Join - 単一の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringMemory_SingleValue_ReturnsValueWithoutSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Join - 複数の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringMemory_MultipleValues_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Test"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,World,Test", result.ToString());
        }

        /// <summary>
        /// Join - 空の値を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringMemory_ContainsEmptyValue_ReturnsJoinedWithEmpty()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 区切り文字が空の場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringMemory_EmptySeparator_ReturnsConcatenatedValues()
        {
            // Arrange
            var separator = new Utf8StringSpan(Array.Empty<byte>());
            var values = new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("HelloWorld", result.ToString());
        }

        /// <summary>
        /// Join - 境界値：2 つの値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringMemory_TwoValues_ReturnsJoinedWithOneSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)' ' });
            var values = new[]
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello World", result.ToString());
        }

        #endregion

        #region Join(Utf8StringSpan separator, params scoped ReadOnlySpan<Utf8StringSequence> values)

        /// <summary>
        /// Join - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringSequence_EmptySpan_ReturnsDefault()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            ReadOnlySpan<Utf8StringSequence> values = Array.Empty<Utf8StringSequence>();

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal(default(Utf8StringSequence), result);
        }

        /// <summary>
        /// Join - 単一の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringSequence_SingleValue_ReturnsValueWithoutSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new[]
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Join - 複数の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringSequence_MultipleValues_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new[]
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Test"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,World,Test", result.ToString());
        }

        /// <summary>
        /// Join - 空の値を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringSequence_ContainsEmptyValue_ReturnsJoinedWithoutExtraSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new[]
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Array.Empty<byte>()),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 区切り文字が空の場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringSequence_EmptySeparator_ReturnsConcatenatedValues()
        {
            // Arrange
            var separator = new Utf8StringSpan(Array.Empty<byte>());
            var values = new[]
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("HelloWorld", result.ToString());
        }

        /// <summary>
        /// Join - 境界値：2 つの値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfUtf8StringSequence_TwoValues_ReturnsJoinedWithOneSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)' ' });
            var values = new[]
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello World", result.ToString());
        }

        #endregion

        #region Join(Utf8StringSpan separator, IEnumerable<Utf8StringMemory> values)

        /// <summary>
        /// Join - 空の列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_EmptyEnumerable_ReturnsDefault()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            IEnumerable<Utf8StringMemory> values = new List<Utf8StringMemory>();

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal(default(Utf8StringSequence), result);
        }

        /// <summary>
        /// Join - null の列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_NullEnumerable_ThrowsArgumentNullException()
        {
            // Arrange
            IEnumerable<Utf8StringMemory>? values = null;

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
            {
                var sep = new Utf8StringSpan(new byte[] { (byte)',' });
                YuuSaku.Text.Utf8String.Join(sep, values!);
            });
        }

        /// <summary>
        /// Join - 単一の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_SingleValue_ReturnsValueWithoutSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<Utf8StringMemory>
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Join - 複数の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_MultipleValues_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<Utf8StringMemory>
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Test"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,World,Test", result.ToString());
        }

        /// <summary>
        /// Join - 空の値を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_ContainsEmptyValue_ReturnsJoinedWithEmpty()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<Utf8StringMemory>
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Array.Empty<byte>()),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 区切り文字が空の場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_EmptySeparator_ReturnsConcatenatedValues()
        {
            // Arrange
            var separator = new Utf8StringSpan(Array.Empty<byte>());
            var values = new List<Utf8StringMemory>
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("HelloWorld", result.ToString());
        }

        /// <summary>
        /// Join - 境界値：2 つの値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_TwoValues_ReturnsJoinedWithOneSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)' ' });
            var values = new List<Utf8StringMemory>
            {
                new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringMemory(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello World", result.ToString());
        }

        /// <summary>
        /// Join - LINQ 列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringMemory_LinqEnumerable_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)'-' });
            var values = new[]
            {
                "Hello", "World", "Test"
            }.Select(s => new Utf8StringMemory(Encoding.UTF8.GetBytes(s)));

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello-World-Test", result.ToString());
        }

        #endregion

        #region Join(Utf8StringSpan separator, IEnumerable<Utf8StringSequence> values)

        /// <summary>
        /// Join - 空の列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_EmptyEnumerable_ReturnsDefault()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            IEnumerable<Utf8StringSequence> values = new List<Utf8StringSequence>();

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal(default(Utf8StringSequence), result);
        }

        /// <summary>
        /// Join - null の列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_NullEnumerable_ThrowsArgumentNullException()
        {
            // Arrange
            IEnumerable<Utf8StringSequence>? values = null;

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
            {
                var sep = new Utf8StringSpan(new byte[] { (byte)',' });
                YuuSaku.Text.Utf8String.Join(sep, values!);
            });
        }

        /// <summary>
        /// Join - 単一の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_SingleValue_ReturnsValueWithoutSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<Utf8StringSequence>
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Join - 複数の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_MultipleValues_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<Utf8StringSequence>
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Test"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,World,Test", result.ToString());
        }

        /// <summary>
        /// Join - 空の値を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_ContainsEmptyValue_ReturnsJoinedWithoutExtraSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<Utf8StringSequence>
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Array.Empty<byte>()),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 区切り文字が空の場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_EmptySeparator_ReturnsConcatenatedValues()
        {
            // Arrange
            var separator = new Utf8StringSpan(Array.Empty<byte>());
            var values = new List<Utf8StringSequence>
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("HelloWorld", result.ToString());
        }

        /// <summary>
        /// Join - 境界値：2 つの値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_TwoValues_ReturnsJoinedWithOneSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)' ' });
            var values = new List<Utf8StringSequence>
            {
                new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello")),
                new Utf8StringSequence(Encoding.UTF8.GetBytes("World"))
            };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello World", result.ToString());
        }

        /// <summary>
        /// Join - LINQ 列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfUtf8StringSequence_LinqEnumerable_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)'-' });
            var values = new[]
            {
                "Hello", "World", "Test"
            }.Select(s => new Utf8StringSequence(Encoding.UTF8.GetBytes(s)));

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello-World-Test", result.ToString());
        }

        #endregion

        #region Join(Utf8StringSpan separator, params scoped ReadOnlySpan<Object?> values)

        /// <summary>
        /// Join - 空のスパンを指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_EmptySpan_ReturnsDefault()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            ReadOnlySpan<object?> values = Array.Empty<object?>();

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal(default(Utf8StringSequence), result);
        }

        /// <summary>
        /// Join - 単一の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_SingleValue_ReturnsValueWithoutSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new object?[] { "Hello" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Join - 複数の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_MultipleValues_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new object?[] { "Hello", "World", "Test" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,World,Test", result.ToString());
        }

        /// <summary>
        /// Join - null 値を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_ContainsNullValue_ReturnsJoinedWithEmptyForNull()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new object?[] { "Hello", null, "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 空文字列を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_ContainsEmptyString_ReturnsJoinedWithEmptyString()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new object?[] { "Hello", "", "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 数値オブジェクトを指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_WithIntValues_ReturnsJoinedNumbers()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)'-' });
            var values = new object?[] { 1, 2, 3 };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("1-2-3", result.ToString());
        }

        /// <summary>
        /// Join - 区切り文字が空の場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_EmptySeparator_ReturnsConcatenatedValues()
        {
            // Arrange
            var separator = new Utf8StringSpan(Array.Empty<byte>());
            var values = new object?[] { "Hello", "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("HelloWorld", result.ToString());
        }

        /// <summary>
        /// Join - 境界値：2 つの値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndReadOnlySpanOfObject_TwoValues_ReturnsJoinedWithOneSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)' ' });
            var values = new object?[] { "Hello", "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello World", result.ToString());
        }

        #endregion

        #region Join(Utf8StringSpan separator, IEnumerable<Object?> values)

        /// <summary>
        /// Join - 空の列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_EmptyEnumerable_ReturnsDefault()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            IEnumerable<object?> values = new List<object?>();

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal(default(Utf8StringSequence), result);
        }

        /// <summary>
        /// Join - null の列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_NullEnumerable_ThrowsArgumentNullException()
        {
            // Arrange
            IEnumerable<object?>? values = null;

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
            {
                var sep = new Utf8StringSpan(new byte[] { (byte)',' });
                YuuSaku.Text.Utf8String.Join(sep, values!);
            });
        }

        /// <summary>
        /// Join - 単一の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_SingleValue_ReturnsValueWithoutSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<object?> { "Hello" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Join - 複数の値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_MultipleValues_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<object?> { "Hello", "World", "Test" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,World,Test", result.ToString());
        }

        /// <summary>
        /// Join - null 値を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_ContainsNullValue_ReturnsJoinedWithEmptyForNull()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<object?> { "Hello", null, "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 空文字列を含む場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_ContainsEmptyString_ReturnsJoinedWithEmptyString()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)',' });
            var values = new List<object?> { "Hello", "", "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello,,World", result.ToString());
        }

        /// <summary>
        /// Join - 数値オブジェクトを指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_WithIntValues_ReturnsJoinedNumbers()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)'-' });
            var values = new List<object?> { 1, 2, 3 };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("1-2-3", result.ToString());
        }

        /// <summary>
        /// Join - 区切り文字が空の場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_EmptySeparator_ReturnsConcatenatedValues()
        {
            // Arrange
            var separator = new Utf8StringSpan(Array.Empty<byte>());
            var values = new List<object?> { "Hello", "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("HelloWorld", result.ToString());
        }

        /// <summary>
        /// Join - 境界値：2 つの値を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_TwoValues_ReturnsJoinedWithOneSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)' ' });
            var values = new List<object?> { "Hello", "World" };

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("Hello World", result.ToString());
        }

        /// <summary>
        /// Join - LINQ 列挙子を指定した場合
        /// </summary>
        [Fact]
        public void Join_Utf8StringSpanAndIEnumerableOfObject_LinqEnumerable_ReturnsJoinedWithSeparator()
        {
            // Arrange
            var separator = new Utf8StringSpan(new byte[] { (byte)'-' });
            var values = new[] { 1, 2, 3, 4, 5 }.Select(i => i * 10).OfType<object?>();

            // Act
            var result = YuuSaku.Text.Utf8String.Join(separator, values);

            // Assert
            Assert.Equal("10-20-30-40-50", result.ToString());
        }

        #endregion
    }
}
