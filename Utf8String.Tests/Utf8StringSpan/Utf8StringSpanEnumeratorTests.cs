// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Collections;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpan.Enumerator 構造体の単体テスト
    /// </summary>
    public class Utf8StringSpanEnumeratorTests
    {
        #region Enumerator(Utf8StringSpan source)

        /// <summary>
        /// コンストラクタ - 有効な Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_Utf8StringSpan_ValidSource_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Assert
            // 初期状態では Current はデフォルト値 (0)
            Assert.Equal(0, enumerator.Current);
        }

        /// <summary>
        /// コンストラクタ - 空の Utf8StringSpan を指定した場合
        /// </summary>
        [Fact]
        public void Ctor_Utf8StringSpan_EmptySource_InitializesEmpty()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());

            // Act
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Assert
            Assert.Equal(0, enumerator.Current);
        }

        #endregion

        #region MoveNext()

        /// <summary>
        /// MoveNext - 有効なバイトシーケンスを列挙した場合、最初のバイトを返す
        /// </summary>
        [Fact]
        public void MoveNext_ValidSequence_FirstByteReturned()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal(bytes[0], enumerator.Current);
        }

        /// <summary>
        /// MoveNext - 有効なバイトシーケンスを列挙した場合、すべてのバイトを正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_ValidSequence_AllBytesEnumerated()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);
            var enumerator = new Utf8StringSpan.Enumerator(span);
            var actualBytes = new System.Collections.Generic.List<byte>();

            // Act & Assert
            while (enumerator.MoveNext())
            {
                actualBytes.Add(enumerator.Current);
            }

            Assert.Equal(bytes.Length, actualBytes.Count);
            for (int i = 0; i < bytes.Length; i++)
            {
                Assert.Equal(bytes[i], actualBytes[i]);
            }
        }

        /// <summary>
        /// MoveNext - 空のシーケンスの場合、false を返す
        /// </summary>
        [Fact]
        public void MoveNext_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
            Assert.Equal(0, enumerator.Current);
        }

        /// <summary>
        /// MoveNext - シーケンスの末尾に達した場合、false を返す
        /// </summary>
        [Fact]
        public void MoveNext_EndOfSequence_ReturnsFalse()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hi");
            var span = new Utf8StringSpan(bytes);
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Act - 最初のバイトに進む
            enumerator.MoveNext();
            Assert.Equal(bytes[0], enumerator.Current);

            // 2 番目のバイトに進む
            var result2 = enumerator.MoveNext();
            Assert.True(result2);
            Assert.Equal(bytes[1], enumerator.Current);

            // 末尾を超えて移動しようとする
            var result3 = enumerator.MoveNext();

            // Assert
            Assert.False(result3);
        }

        /// <summary>
        /// MoveNext - 単一バイトのシーケンスを正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_SingleByteSequence_Success()
        {
            // Arrange
            var bytes = new byte[] { 65 }; // 'A'
            var span = new Utf8StringSpan(bytes);
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Act - 最初のバイト
            var result1 = enumerator.MoveNext();

            // Assert
            Assert.True(result1);
            Assert.Equal(65, enumerator.Current);

            // Act - 末尾を超えて移動
            var result2 = enumerator.MoveNext();

            // Assert
            Assert.False(result2);
        }

        /// <summary>
        /// MoveNext - 日本語文字（マルチバイト）の UTF-8 シーケンスを正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_JapaneseText_MultiByteSequence()
        {
            // Arrange
            var text = "あ"; // UTF-8 で 3 バイト
            var bytes = Encoding.UTF8.GetBytes(text);
            var span = new Utf8StringSpan(bytes);
            var enumerator = new Utf8StringSpan.Enumerator(span);
            var actualBytes = new System.Collections.Generic.List<byte>();

            // Act
            while (enumerator.MoveNext())
            {
                actualBytes.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(bytes.Length, actualBytes.Count);
            Assert.Equal(3, actualBytes.Count); // 「あ」は UTF-8 で 3 バイト
        }

        #endregion

        #region Reset()

        /// <summary>
        /// Reset - 列挙子を初期位置にリセットする
        /// </summary>
        [Fact]
        public void Reset_ResetsToInitialState()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Act - いくつか進める
            enumerator.MoveNext();
            enumerator.MoveNext();
            enumerator.MoveNext();

            // Assert - 現在のインデックスは 2（3 番目の要素）
            Assert.Equal(bytes[2], enumerator.Current);

            // Act - リセット
            enumerator.Reset();

            // Assert - Reset 後は MoveNext を呼ぶと先頭から列挙できる
            var result = enumerator.MoveNext();
            Assert.True(result);
            Assert.Equal(bytes[0], enumerator.Current);
        }

        /// <summary>
        /// Reset - リセット後に MoveNext で再度列挙できる
        /// </summary>
        [Fact]
        public void Reset_AfterReset_CanEnumerateAgain()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("ABC");
            var span = new Utf8StringSpan(bytes);
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Act - 最初の列挙
            enumerator.MoveNext();
            var firstByte = enumerator.Current;

            // 末尾まで進める
            while (enumerator.MoveNext()) { }

            // Assert - 末尾に達している
            Assert.False(enumerator.MoveNext());

            // Act - リセットして再度列挙
            enumerator.Reset();
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal(firstByte, enumerator.Current);
        }

        /// <summary>
        /// Reset - 空のシーケンスでリセットしても問題ない
        /// </summary>
        [Fact]
        public void Reset_EmptySequence_NoException()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            var enumerator = new Utf8StringSpan.Enumerator(span);

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            enumerator.Reset();
        }

        #endregion
    }
}
