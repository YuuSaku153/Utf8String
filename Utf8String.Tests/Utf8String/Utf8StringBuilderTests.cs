// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringBuilder 構造体の単体テスト
    /// </summary>
    public class Utf8StringBuilderTests
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ - デフォルトコンストラクタで初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Default_InitializesEmpty()
        {
            // Act
            var builder = new Utf8StringBuilder();

            // Assert
            var sequence = builder.AsStringSequence();
            Assert.Empty(sequence);
            Assert.True(sequence.IsEmpty);
        }

        #endregion

        #region Append(Utf8StringMemory memory)

        /// <summary>
        /// Append - 空のメモリを追加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringMemory_EmptyMemory_DoesNotAppend()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var memory = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            builder.Append(memory);

            // Assert
            var sequence = builder.AsStringSequence();
            Assert.True(sequence.IsEmpty);
        }

        /// <summary>
        /// Append - 有効なメモリを追加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringMemory_ValidMemory_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act
            builder.Append(memory);

            // Assert
            var sequence = builder.AsStringSequence();
            Assert.Equal(5, sequence.Length);
            Assert.True(sequence.FirstSpan.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("Hello")));
        }

        /// <summary>
        /// Append - 複数のメモリを追加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringMemory_MultipleMemories_AppendsAll()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var memory1 = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            var memory2 = new Utf8StringMemory(Encoding.UTF8.GetBytes(" "));
            var memory3 = new Utf8StringMemory(Encoding.UTF8.GetBytes("World"));

            // Act
            builder.Append(memory1);
            builder.Append(memory2);
            builder.Append(memory3);

            // Assert
            var sequence = builder.AsStringSequence();
            Assert.Equal(11, sequence.Length);
            var bytes = sequence.ToArray();
            Assert.True(bytes.SequenceEqual(Encoding.UTF8.GetBytes("Hello World")));
        }

        #endregion

        #region Append(Utf8StringSequence sequence)

        /// <summary>
        /// Append - 空のシーケンスを追加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_EmptySequence_DoesNotAppend()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var sequence = new Utf8StringSequence();

            // Act
            builder.Append(sequence);

            // Assert
            var result = builder.AsStringSequence();
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Append - 有効なシーケンスを追加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_ValidSequence_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var sequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));

            // Act
            builder.Append(sequence);

            // Assert
            var result = builder.AsStringSequence();
            Assert.Equal(5, result.Length);
            Assert.True(result.FirstSpan.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes("Hello")));
        }

        /// <summary>
        /// Append - 複数のシーケンスを追加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_MultipleSequences_AppendsAll()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var sequence1 = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var sequence2 = new Utf8StringSequence(Encoding.UTF8.GetBytes(" "));
            var sequence3 = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            builder.Append(sequence1);
            builder.Append(sequence2);
            builder.Append(sequence3);

            // Assert
            var result = builder.AsStringSequence();
            Assert.Equal(11, result.Length);
            var bytes = result.ToArray();
            Assert.True(bytes.SequenceEqual(Encoding.UTF8.GetBytes("Hello World")));
        }

        #endregion

        #region AsStringSequence()

        /// <summary>
        /// AsStringSequence - 何も追加していない場合、空のシーケンスを返す
        /// </summary>
        [Fact]
        public void AsStringSequence_NoContent_ReturnsEmptySequence()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            var result = builder.AsStringSequence();

            // Assert
            Assert.Empty(result);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// AsStringSequence - コンテンツを追加した場合、正しいシーケンスを返す
        /// </summary>
        [Fact]
        public void AsStringSequence_WithContent_ReturnsCorrectSequence()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello World"));
            builder.Append(memory);

            // Act
            var result = builder.AsStringSequence();

            // Assert
            Assert.Equal(11, result.Length);
            var bytes = result.ToArray();
            Assert.True(bytes.SequenceEqual(Encoding.UTF8.GetBytes("Hello World")));
        }

        /// <summary>
        /// AsStringSequence - 複数回呼び出した場合、同じ結果を返す
        /// </summary>
        [Fact]
        public void AsStringSequence_MultipleCalls_ReturnsSameContent()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            var memory = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));
            builder.Append(memory);

            // Act
            var result1 = builder.AsStringSequence();
            var result2 = builder.AsStringSequence();

            // Assert
            Assert.Equal(result1.Length, result2.Length);
            Assert.True(result1.ToArray().SequenceEqual(result2.ToArray()));
        }

        #endregion
    }
}
