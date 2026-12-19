// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringComparer クラスの単体テスト
    /// </summary>
    public class Utf8StringComparerTests
    {
        #region Static Properties

        #region Ordinal

        /// <summary>
        /// Ordinal プロパティ - インスタンスを取得した場合
        /// </summary>
        [Fact]
        public void Ordinal_GetInstance_ReturnsNonNullComparer()
        {
            // Act
            var comparer = Utf8StringComparer.Ordinal;

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// Ordinal 比較子 - 等しい ASCII 文字列を比較した場合
        /// </summary>
        [Fact]
        public void Ordinal_Compare_EqualAsciiStrings_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Ordinal 比較子 - 異なる ASCII 文字列を比較した場合 (x < y)
        /// </summary>
        [Fact]
        public void Ordinal_Compare_DifferentAsciiStrings_XLessThanY_ReturnsNegative()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// Ordinal 比較子 - 異なる ASCII 文字列を比較した場合 (x > y)
        /// </summary>
        [Fact]
        public void Ordinal_Compare_DifferentAsciiStrings_XGreaterThanY_ReturnsPositive()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result > 0);
        }

        /// <summary>
        /// Ordinal 比較子 - 大文字小文字を区別して比較した場合 (異なる文字として判定)
        /// </summary>
        [Fact]
        public void Ordinal_Compare_CaseSensitive_DifferentCaseStrings_ReturnsNonZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.NotEqual(0, result);
        }

        /// <summary>
        /// Ordinal 比較子 - 空文字列を比較した場合
        /// </summary>
        [Fact]
        public void Ordinal_Compare_EmptyStrings_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Utf8StringMemory.Empty;
            var y = Utf8StringMemory.Empty;

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Ordinal 比較子 - 空文字列と非空文字列を比較した場合
        /// </summary>
        [Fact]
        public void Ordinal_Compare_EmptyAndNonEmptyStrings_ReturnsNonZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Utf8StringMemory.Empty;
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result < 0);
        }

        #endregion

        #region OrdinalIgnoreCase

        /// <summary>
        /// OrdinalIgnoreCase プロパティ - インスタンスを取得した場合
        /// </summary>
        [Fact]
        public void OrdinalIgnoreCase_GetInstance_ReturnsNonNullComparer()
        {
            // Act
            var comparer = Utf8StringComparer.OrdinalIgnoreCase;

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// OrdinalIgnoreCase 比較子 - 大文字小文字を無視して等しい文字列を比較した場合
        /// </summary>
        [Fact]
        public void OrdinalIgnoreCase_Compare_EqualIgnoringCase_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.OrdinalIgnoreCase;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// OrdinalIgnoreCase 比較子 - 大文字小文字を無視して異なる文字列を比較した場合
        /// </summary>
        [Fact]
        public void OrdinalIgnoreCase_Compare_DifferentIgnoringCase_ReturnsNonZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.OrdinalIgnoreCase;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("world"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.NotEqual(0, result);
        }

        #endregion

        #region InvariantCultureIgnoreCase

        /// <summary>
        /// InvariantCultureIgnoreCase プロパティ - インスタンスを取得した場合
        /// </summary>
        [Fact]
        public void InvariantCultureIgnoreCase_GetInstance_ReturnsNonNullComparer()
        {
            // Act
            var comparer = Utf8StringComparer.InvariantCultureIgnoreCase;

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// InvariantCultureIgnoreCase 比較子 - 大文字小文字を無視して等しい文字列を比較した場合
        /// </summary>
        [Fact]
        public void InvariantCultureIgnoreCase_Compare_EqualIgnoringCase_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.InvariantCultureIgnoreCase;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region InvariantCulture

        /// <summary>
        /// InvariantCulture プロパティ - インスタンスを取得した場合
        /// </summary>
        [Fact]
        public void InvariantCulture_GetInstance_ReturnsNonNullComparer()
        {
            // Act
            var comparer = Utf8StringComparer.InvariantCulture;

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// InvariantCulture 比較子 - 等しい文字列を比較した場合
        /// </summary>
        [Fact]
        public void InvariantCulture_Compare_EqualStrings_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.InvariantCulture;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region CurrentCultureIgnoreCase

        /// <summary>
        /// CurrentCultureIgnoreCase プロパティ - インスタンスを取得した場合
        /// </summary>
        [Fact]
        public void CurrentCultureIgnoreCase_GetInstance_ReturnsNonNullComparer()
        {
            // Act
            var comparer = Utf8StringComparer.CurrentCultureIgnoreCase;

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// CurrentCultureIgnoreCase 比較子 - 大文字小文字を無視して等しい文字列を比較した場合
        /// </summary>
        [Fact]
        public void CurrentCultureIgnoreCase_Compare_EqualIgnoringCase_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.CurrentCultureIgnoreCase;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region CurrentCulture

        /// <summary>
        /// CurrentCulture プロパティ - インスタンスを取得した場合
        /// </summary>
        [Fact]
        public void CurrentCulture_GetInstance_ReturnsNonNullComparer()
        {
            // Act
            var comparer = Utf8StringComparer.CurrentCulture;

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// CurrentCulture 比較子 - 等しい文字列を比較した場合
        /// </summary>
        [Fact]
        public void CurrentCulture_Compare_EqualStrings_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.CurrentCulture;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #endregion

        #region Static Methods

        #region Create_CompareInfo_CompareOptions

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - 有効な引数を指定した場合
        /// </summary>
        [Fact]
        public void Create_CompareInfo_CompareOptions_ValidArguments_ReturnsNonNullComparer()
        {
            // Arrange
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.None;

            // Act
            var comparer = Utf8StringComparer.Create(compareInfo, options);

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - IgnoreCase オプションで等しい文字列を比較した場合
        /// </summary>
        [Fact]
        public void Create_CompareInfo_CompareOptions_IgnoreCase_ReturnsZeroForCaseInsensitive()
        {
            // Arrange
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var options = CompareOptions.IgnoreCase;
            var comparer = Utf8StringComparer.Create(compareInfo, options);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Create(CompareInfo, CompareOptions) - 異なるカルチャで比較した場合
        /// </summary>
        [Fact]
        public void Create_CompareInfo_CompareOptions_DifferentCulture_CompareCorrectly()
        {
            // Arrange
            var compareInfo = new CultureInfo("ja-JP").CompareInfo;
            var options = CompareOptions.None;
            var comparer = Utf8StringComparer.Create(compareInfo, options);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result < 0);
        }

        #endregion

        #region Create_CompareInfo_Bool

        /// <summary>
        /// Create(CompareInfo, bool) - ignoreCase=true を指定した場合
        /// </summary>
        [Fact]
        public void Create_CompareInfo_Bool_IgnoreCaseTrue_ReturnsCaseInsensitiveComparer()
        {
            // Arrange
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var comparer = Utf8StringComparer.Create(compareInfo, true);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Create(CompareInfo, bool) - ignoreCase=false を指定した場合
        /// </summary>
        [Fact]
        public void Create_CompareInfo_Bool_IgnoreCaseFalse_ReturnsCaseSensitiveComparer()
        {
            // Arrange
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            var comparer = Utf8StringComparer.Create(compareInfo, false);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.NotEqual(0, result);
        }

        #endregion

        #region FromComparison

        /// <summary>
        /// FromComparison - 有効な StringComparison を指定した場合
        /// </summary>
        [Fact]
        public void FromComparison_ValidStringComparison_ReturnsNonNullComparer()
        {
            // Act
            var comparer = Utf8StringComparer.FromComparison(StringComparison.OrdinalIgnoreCase);

            // Assert
            Assert.NotNull(comparer);
        }

        /// <summary>
        /// FromComparison - StringComparison.Ordinal を指定した場合
        /// </summary>
        [Fact]
        public void FromComparison_StringComparisonOrdinal_CompareCorrectly()
        {
            // Arrange
            var comparer = Utf8StringComparer.FromComparison(StringComparison.Ordinal);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// FromComparison - StringComparison.OrdinalIgnoreCase を指定した場合
        /// </summary>
        [Fact]
        public void FromComparison_StringComparisonOrdinalIgnoreCase_CompareIgnoringCase()
        {
            // Arrange
            var comparer = Utf8StringComparer.FromComparison(StringComparison.OrdinalIgnoreCase);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// FromComparison - StringComparison.InvariantCulture を指定した場合
        /// </summary>
        [Fact]
        public void FromComparison_StringComparisonInvariantCulture_CompareCorrectly()
        {
            // Arrange
            var comparer = Utf8StringComparer.FromComparison(StringComparison.InvariantCulture);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// FromComparison - StringComparison.CurrentCultureIgnoreCase を指定した場合
        /// </summary>
        [Fact]
        public void FromComparison_StringComparisonCurrentCultureIgnoreCase_CompareIgnoringCase()
        {
            // Arrange
            var comparer = Utf8StringComparer.FromComparison(StringComparison.CurrentCultureIgnoreCase);
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("hello"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #endregion

        #region Compare(object, object)

        /// <summary>
        /// Compare(object, object) - 等しい Utf8StringMemory を比較した場合
        /// </summary>
        [Fact]
        public void Compare_Object_EqualUtf8StringMemory_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Compare(object, object) - Utf8StringMemory を比較した場合 (x < y)
        /// </summary>
        [Fact]
        public void Compare_Object_Utf8StringMemory_XLessThanY_ReturnsNegative()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("abc"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("xyz"));

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// Compare(object, object) - Utf8StringSequence を比較した場合
        /// </summary>
        [Fact]
        public void Compare_Object_Utf8StringSequence_CompareCorrectly()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringSequence(Encoding.UTF8.GetBytes("abc"), 0, 3);
            var y = new Utf8StringSequence(Encoding.UTF8.GetBytes("xyz"), 0, 3);

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.True(result < 0);
        }

        /// <summary>
        /// Compare(object, object) - 異なる型を比較した場合
        /// </summary>
        [Fact]
        public void Compare_Object_DifferentTypes_ThrowsArgumentException()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            var y = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"), 0, 4);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => comparer.Compare((object)x, (object)y));
        }

        /// <summary>
        /// Compare(object, object) - null を比較した場合 (両方 null の場合は true)
        /// </summary>
        [Fact]
        public void Compare_Object_NullValues_ReturnsTrue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;

            // Act
            var result = comparer.Compare(null!, null!);

            // Assert
            Assert.Equal(0, result);
        }

        /// <summary>
        /// Compare(object, object) - 境界値：空の Utf8StringMemory を比較した場合
        /// </summary>
        [Fact]
        public void Compare_Object_EmptyUtf8StringMemory_ReturnsZero()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Utf8StringMemory.Empty;
            var y = Utf8StringMemory.Empty;

            // Act
            var result = comparer.Compare(x, y);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region Equals(object, object)

        /// <summary>
        /// Equals(object, object) - 等しい Utf8StringMemory を比較した場合
        /// </summary>
        [Fact]
        public void Equals_Object_EqualUtf8StringMemory_ReturnsTrue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));

            // Act
            var result = comparer.Equals(x, y);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(object, object) - 異なる Utf8StringMemory を比較した場合
        /// </summary>
        [Fact]
        public void Equals_Object_DifferentUtf8StringMemory_ReturnsFalse()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("other"));

            // Act
            var result = comparer.Equals(x, y);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Equals(object, object) - 同一インスタンスを比較した場合
        /// </summary>
        [Fact]
        public void Equals_Object_SameInstance_ReturnsTrue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));

            // Act
            var result = comparer.Equals(x, x);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(object, object) - 一方が null の場合
        /// </summary>
        [Fact]
        public void Equals_Object_OneNullValue_ReturnsFalse()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            object? nullObj = null;

            // Act
            var result = comparer.Equals(x, nullObj);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Equals(object, object) - Utf8StringSequence を比較した場合
        /// </summary>
        [Fact]
        public void Equals_Object_Utf8StringSequence_EqualValues_ReturnsTrue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"), 0, 4);
            var y = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"), 0, 4);

            // Act
            var result = comparer.Equals(x, y);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region GetHashCode(object)

        /// <summary>
        /// GetHashCode(object) - Utf8StringMemory のハッシュコードを計算した場合
        /// </summary>
        [Fact]
        public void GetHashCode_Object_Utf8StringMemory_ReturnsValidHashCode()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var obj = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));

            // Act
            var hashCode = comparer.GetHashCode(obj);

            // Assert
            Assert.NotEqual(0, hashCode);
        }

        /// <summary>
        /// GetHashCode(object) - 等しい Utf8StringMemory は等しいハッシュコードを返す
        /// </summary>
        [Fact]
        public void GetHashCode_Object_EqualUtf8StringMemory_ReturnsSameHashCode()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));
            var y = new Utf8StringMemory(Encoding.UTF8.GetBytes("test"));

            // Act
            var hashCodeX = comparer.GetHashCode(x);
            var hashCodeY = comparer.GetHashCode(y);

            // Assert
            Assert.Equal(hashCodeX, hashCodeY);
        }

        /// <summary>
        /// GetHashCode(object) - Utf8StringSequence のハッシュコードを計算した場合
        /// </summary>
        [Fact]
        public void GetHashCode_Object_Utf8StringSequence_ReturnsValidHashCode()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var obj = new Utf8StringSequence(Encoding.UTF8.GetBytes("test"), 0, 4);

            // Act
            var hashCode = comparer.GetHashCode(obj);

            // Assert
            Assert.NotEqual(0, hashCode);
        }

        /// <summary>
        /// GetHashCode(object) - null を渡した場合
        /// </summary>
        [Fact]
        public void GetHashCode_Object_Null_ReturnsValidHashCode()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;

            // Act
            var hashCode = comparer.GetHashCode(null!);

            // Assert
            // null は Object.GetHashCode() を呼び出し、有効なハッシュコードを返す
            Assert.NotEqual(0, hashCode);
        }

        #endregion

        #region Equals(byte[], byte[])

        /// <summary>
        /// Equals(byte[], byte[]) - 等しいバイト配列を比較した場合
        /// </summary>
        [Fact]
        public void Equals_ByteArray_EqualArrays_ReturnsTrue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Encoding.UTF8.GetBytes("test");
            var y = Encoding.UTF8.GetBytes("test");

            // Act
            var result = comparer.Equals(x, y);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(byte[], byte[]) - 異なるバイト配列を比較した場合
        /// </summary>
        [Fact]
        public void Equals_ByteArray_DifferentArrays_ReturnsFalse()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Encoding.UTF8.GetBytes("test");
            var y = Encoding.UTF8.GetBytes("other");

            // Act
            var result = comparer.Equals(x, y);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// Equals(byte[], byte[]) - 同一配列を比較した場合
        /// </summary>
        [Fact]
        public void Equals_ByteArray_SameArray_ReturnsTrue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Encoding.UTF8.GetBytes("test");

            // Act
            var result = comparer.Equals(x, x);

            // Assert
            Assert.True(result);
        }

        /// <summary>
        /// Equals(byte[], byte[]) - 空の配列を比較した場合
        /// </summary>
        [Fact]
        public void Equals_ByteArray_EmptyArrays_ReturnsTrue()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Array.Empty<byte>();
            var y = Array.Empty<byte>();

            // Act
            var result = comparer.Equals(x, y);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region GetHashCode(byte[])

        /// <summary>
        /// GetHashCode(byte[]) - バイト配列のハッシュコードを計算した場合
        /// </summary>
        [Fact]
        public void GetHashCode_ByteArray_ValidArray_ReturnsValidHashCode()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var obj = Encoding.UTF8.GetBytes("test");

            // Act
            var hashCode = comparer.GetHashCode(obj);

            // Assert
            Assert.NotEqual(0, hashCode);
        }

        /// <summary>
        /// GetHashCode(byte[]) - 等しいバイト配列は等しいハッシュコードを返す
        /// </summary>
        [Fact]
        public void GetHashCode_ByteArray_EqualArrays_ReturnsSameHashCode()
        {
            // Arrange
            var comparer = Utf8StringComparer.Ordinal;
            var x = Encoding.UTF8.GetBytes("test");
            var y = Encoding.UTF8.GetBytes("test");

            // Act
            var hashCodeX = comparer.GetHashCode(x);
            var hashCodeY = comparer.GetHashCode(y);

            // Assert
            Assert.Equal(hashCodeX, hashCodeY);
        }

        #endregion
    }
}
