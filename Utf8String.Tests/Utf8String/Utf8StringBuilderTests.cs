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

        #region Length

        /// <summary>
        /// Length - 初期状態では 0
        /// </summary>
        [Fact]
        public void Length_Initial_IsZero()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Assert
            Assert.Equal(0L, builder.Length);
        }

        /// <summary>
        /// Length - 追加した UTF-8 バイト数の合計を返す
        /// </summary>
        [Fact]
        public void Length_AfterAppend_ReturnsTotalByteCount()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("World")));

            // Assert
            Assert.Equal(10L, builder.Length);
        }

        /// <summary>
        /// Length - 空のメモリを追加しても変化しない
        /// </summary>
        [Fact]
        public void Length_EmptyAppend_DoesNotChange()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")));

            // Act
            builder.Append(new Utf8StringMemory(Array.Empty<byte>()));

            // Assert
            Assert.Equal(5L, builder.Length);
        }

        /// <summary>
        /// Length - マルチバイト文字はバイト数として計上される
        /// </summary>
        [Fact]
        public void Length_MultiByteText_CountsBytes()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("あ")));

            // Assert
            Assert.Equal(3L, builder.Length);
        }

        #endregion

        #region Clear

        /// <summary>
        /// Clear - 追加済みの内容がすべて削除される
        /// </summary>
        [Fact]
        public void Clear_AfterAppend_RemovesAllContent()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")));

            // Act
            builder.Clear();

            // Assert
            Assert.Equal(0L, builder.Length);
            Assert.True(builder.AsStringSequence().IsEmpty);
        }

        /// <summary>
        /// Clear - クリア後に再使用できる
        /// </summary>
        [Fact]
        public void Clear_ThenAppend_ReusesBuilder()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")));

            // Act
            builder.Clear();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("World")));

            // Assert
            Assert.Equal(5L, builder.Length);
            Assert.Equal("World", builder.ToString());
        }

        /// <summary>
        /// Clear - 空の状態で呼び出しても例外が発生しない
        /// </summary>
        [Fact]
        public void Clear_OnEmptyBuilder_DoesNotThrow()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Clear();

            // Assert
            Assert.Equal(0L, builder.Length);
        }

        #endregion

        #region Append(string)

        /// <summary>
        /// Append(string) - 文字列が UTF-8 エンコードされて追加される
        /// </summary>
        [Fact]
        public void Append_String_AppendsUtf8EncodedBytes()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Append("Hello");

            // Assert
            Assert.Equal(5L, builder.Length);
            Assert.Equal("Hello", builder.ToString());
        }

        /// <summary>
        /// Append(string) - 複数回呼び出すと連結される
        /// </summary>
        [Fact]
        public void Append_String_MultipleCalls_Concatenates()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Append("Hello");
            builder.Append(" ");
            builder.Append("World");

            // Assert
            Assert.Equal("Hello World", builder.ToString());
            Assert.Equal(11L, builder.Length);
        }

        /// <summary>
        /// Append(string) - マルチバイト文字が正しくエンコードされる
        /// </summary>
        [Fact]
        public void Append_String_MultiByteText_EncodesAsUtf8()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Append("あいう");

            // Assert
            Assert.Equal(9L, builder.Length);
            Assert.Equal("あいう", builder.ToString());
        }

        /// <summary>
        /// Append(string) - 空の文字列を追加しても変化しない
        /// </summary>
        [Fact]
        public void Append_String_EmptyString_DoesNotAppend()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Append(string.Empty);

            // Assert
            Assert.Equal(0L, builder.Length);
            Assert.True(builder.AsStringSequence().IsEmpty);
        }

        /// <summary>
        /// Append(string) - null を指定した場合は何も追加されない
        /// </summary>
        [Fact]
        public void Append_String_Null_AppendsNothing()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act
            builder.Append((string?)null);

            // Assert
            Assert.Equal(0L, builder.Length);
            Assert.True(builder.AsStringSequence().IsEmpty);
        }

        /// <summary>
        /// Append(string) - null 許容の文字列変数をキャストせずに指定できる
        /// </summary>
        [Fact]
        public void Append_String_NullableVariable_NeedsNoCast()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            string? value = "Hello";

            // Act
            builder.Append(value);

            // Assert
            Assert.Equal(5L, builder.Length);
            Assert.Equal("Hello", builder.ToString());
        }

        #endregion

        #region ToString

        /// <summary>
        /// ToString - 追加されたバイトが UTF-8 としてデコードされる
        /// </summary>
        [Fact]
        public void ToString_AfterAppend_ReturnsDecodedString()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello")));
            builder.Append(new Utf8StringMemory(Encoding.UTF8.GetBytes("World")));

            // Act & Assert
            Assert.Equal("HelloWorld", builder.ToString());
        }

        /// <summary>
        /// ToString - 複数回呼び出しても同じ結果を返す
        /// </summary>
        [Fact]
        public void ToString_MultipleCalls_ReturnsSameContent()
        {
            // Arrange
            var builder = new Utf8StringBuilder();
            builder.Append("Hello");

            // Act
            var first = builder.ToString();
            var second = builder.ToString();

            // Assert
            Assert.Equal(first, second);
            Assert.Equal(5L, builder.Length);
        }

        /// <summary>
        /// ToString - 空の場合、空の文字列を返す
        /// </summary>
        [Fact]
        public void ToString_EmptyBuilder_ReturnsEmptyString()
        {
            // Arrange
            var builder = new Utf8StringBuilder();

            // Act & Assert
            Assert.Equal(string.Empty, builder.ToString());
        }

        #endregion
    }
}
