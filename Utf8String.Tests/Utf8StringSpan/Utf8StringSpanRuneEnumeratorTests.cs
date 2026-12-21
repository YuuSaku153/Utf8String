// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.Unicode;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpan.RuneEnumerator 構造体の単体テスト
    /// </summary>
    public class Utf8StringSpanRuneEnumeratorTests
    {
        #region RuneEnumerator(ReadOnlySpan<byte> source, bool replaceInvalidSequences)

        /// <summary>
        /// コンストラクタ - 有効な UTF-8 バイトシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySpan_ValidUtf8Sequence_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");

            // Act
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Assert
            // 初期状態では Current はデフォルト値
            Assert.Equal(default(Rune), enumerator.Current);
        }

        /// <summary>
        /// コンストラクタ - 空のバイトシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySpan_EmptySequence_InitializesEmpty()
        {
            // Arrange
            var bytes = Array.Empty<byte>();

            // Act
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Assert
            Assert.Equal(default(Rune), enumerator.Current);
        }

        /// <summary>
        /// コンストラクタ - replaceInvalidSequences=false で初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySpan_ReplaceInvalidSequencesFalse_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");

            // Act
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: false);

            // Assert
            Assert.Equal(default(Rune), enumerator.Current);
        }

        #endregion

        #region MoveNext()

        /// <summary>
        /// MoveNext - ASCII 文字シーケンスを正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_AsciiSequence_AllRunesEnumerated()
        {
            // Arrange
            var text = "Hello";
            var bytes = Encoding.UTF8.GetBytes(text);

            // Act & Assert
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(5, runes.Count);
            Assert.Equal('H', runes[0].Value);
            Assert.Equal('e', runes[1].Value);
            Assert.Equal('l', runes[2].Value);
            Assert.Equal('l', runes[3].Value);
            Assert.Equal('o', runes[4].Value);
        }

        /// <summary>
        /// MoveNext - 日本語文字（マルチバイト）を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_JapaneseText_MultiByteRunes()
        {
            // Arrange
            var text = "あいうえお";
            var bytes = Encoding.UTF8.GetBytes(text);

            // Act
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(5, runes.Count);
            Assert.Equal('あ', runes[0].Value);
            Assert.Equal('い', runes[1].Value);
            Assert.Equal('う', runes[2].Value);
            Assert.Equal('え', runes[3].Value);
            Assert.Equal('お', runes[4].Value);
        }

        /// <summary>
        /// MoveNext - 絵文字（4 バイト）を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_Emoji_4ByteRune()
        {
            // Arrange
            var text = "😀";
            var bytes = Encoding.UTF8.GetBytes(text);

            // Act
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            Assert.Single(runes);
            var emoji = new string((char)runes[0].Value, 1);
        }

        /// <summary>
        /// MoveNext - 混合文字（ASCII + マルチバイト）を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_MixedText_AsciiAndMultiByte()
        {
            // Arrange
            var text = "Hello あ";
            var bytes = Encoding.UTF8.GetBytes(text);

            // Act
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(7, runes.Count); // "Hello " (6) + "あ" (1)
            Assert.Equal('H', runes[0].Value);
            Assert.Equal('e', runes[1].Value);
            Assert.Equal('l', runes[2].Value);
            Assert.Equal('l', runes[3].Value);
            Assert.Equal('o', runes[4].Value);
            Assert.Equal(' ', runes[5].Value);
            Assert.Equal('あ', runes[6].Value);
        }

        /// <summary>
        /// MoveNext - 空のシーケンスの場合、false を返す
        /// </summary>
        [Fact]
        public void MoveNext_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var bytes = Array.Empty<byte>();
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
            Assert.Equal(default(Rune), enumerator.Current);
        }

        /// <summary>
        /// MoveNext - シーケンスの末尾に達した場合、false を返す
        /// </summary>
        [Fact]
        public void MoveNext_EndOfSequence_ReturnsFalse()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hi");
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の Rune に進む
            Assert.True(enumerator.MoveNext());
            Assert.Equal('H', enumerator.Current.Value);

            // 2 番目の Rune に進む
            Assert.True(enumerator.MoveNext());
            Assert.Equal('i', enumerator.Current.Value);

            // 末尾を超えて移動
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=true の場合、置換文字を返す
        /// </summary>
        [Fact]
        public void MoveNext_InvalidUtf8Sequence_ReplaceWithReplacementChar()
        {
            // Arrange
            var invalidBytes = new byte[] { 0xFF, 0xFE, 0x41 }; // 無効な UTF-8 シーケンス + 'A'
            var enumerator = new Utf8StringSpan.RuneEnumerator(invalidBytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            // 無効なシーケンス (0xFF, 0xFE) は置換文字に、'A' は正常に列挙される
            // 実装では Math.Max(1, bytesConsumed) で少なくとも 1 バイト消費するため、3 つの Rune になる
            Assert.Equal(3, runes.Count);
            Assert.Equal(Rune.ReplacementChar, runes[0]);
            // 2 番目の無効バイトも置換文字として処理される
            Assert.Equal(Rune.ReplacementChar, runes[1]);
            Assert.Equal('A', runes[2].Value);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=false の場合、例外をスローする
        /// </summary>
        [Fact]
        public void MoveNext_InvalidUtf8Sequence_ReplaceInvalidSequencesFalse_ThrowsException()
        {
            // Arrange
            var invalidBytes = new byte[] { 0xFF, 0x41 };
            var enumerator = new Utf8StringSpan.RuneEnumerator(invalidBytes, replaceInvalidSequences: false);

            // Act
            EncoderFallbackException? exception = null;
            try
            {
                enumerator.MoveNext();
            }
            catch (EncoderFallbackException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
            Assert.Equal("character code is invalid.", exception.Message);
        }

        /// <summary>
        /// MoveNext - バッファ末尾で切り詰められたシーケンスは、replaceInvalidSequences=true の場合 1 バイトずつ消費して置換文字を返す
        /// </summary>
        /// <remarks>
        /// RuneEnumerator は NeedMoreBytes でも <c>Math.Max(1, bytesConsumed)</c> で進めるため、
        /// CharEnumerator と異なり例外にはならない。DecodeFromUtf8 は有効な前置バイト分を
        /// bytesConsumed に返すので、切り詰められたシーケンス全体で 1 つの置換文字になる。
        /// </remarks>
        [Fact]
        public void MoveNext_TruncatedMultiByteSequenceAtEnd_ReplaceWithSingleReplacementChar()
        {
            // Arrange - '你' (E4 B8 80) の先頭 2 バイトのみ
            var bytes = new byte[] { 0xE4, 0xB8 };
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            Assert.Single(runes);
            Assert.Equal(Rune.ReplacementChar, runes[0]);
        }

        /// <summary>
        /// MoveNext - 切り詰められたシーケンスの後に有効な文字が続く場合、置換文字の後に正しく列挙を再開する
        /// </summary>
        [Fact]
        public void MoveNext_TruncatedSequenceFollowedByValidCharacter_ResumesAfterReplacement()
        {
            // Arrange - 切り詰められた 3 バイトシーケンス + 'A'
            var bytes = new byte[] { 0xE4, 0xB8, 0x41 };
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(2, runes.Count);
            Assert.Equal(Rune.ReplacementChar, runes[0]);
            Assert.Equal('A', runes[1].Value);
        }

        /// <summary>
        /// MoveNext - 切り詰められたシーケンスで replaceInvalidSequences=false の場合、例外をスローする
        /// </summary>
        [Fact]
        public void MoveNext_TruncatedMultiByteSequenceAtEnd_ReplaceInvalidSequencesFalse_ThrowsException()
        {
            // Arrange
            var bytes = new byte[] { 0xE4, 0xB8 };
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: false);

            // Act
            EncoderFallbackException? exception = null;
            try
            {
                enumerator.MoveNext();
            }
            catch (EncoderFallbackException ex)
            {
                exception = ex;
            }

            // Assert
            Assert.NotNull(exception);
        }

        /// <summary>
        /// MoveNext - 不正な後続バイトを持つ 2 バイトシーケンスは先頭バイトのみ消費する
        /// </summary>
        [Fact]
        public void MoveNext_InvalidContinuationByte_ConsumesLeadByteOnly()
        {
            // Arrange - 0xC3 は 2 バイトシーケンスの先頭、0x28 '(' は不正な後続バイト
            var bytes = new byte[] { 0xC3, 0x28, 0x41 };
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);
            var runes = new List<Rune>();

            // Act
            while (enumerator.MoveNext())
            {
                runes.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(3, runes.Count);
            Assert.Equal(Rune.ReplacementChar, runes[0]);
            Assert.Equal('(', runes[1].Value);
            Assert.Equal('A', runes[2].Value);
        }

        /// <summary>
        /// MoveNext - 単一 ASCII 文字を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_SingleAsciiCharacter_Success()
        {
            // Arrange
            var bytes = new byte[] { 65 }; // 'A'
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の Rune
            var result1 = enumerator.MoveNext();

            // Assert
            Assert.True(result1);
            Assert.Equal('A', enumerator.Current.Value);

            // Act - 末尾を超えて移動
            var result2 = enumerator.MoveNext();

            // Assert
            Assert.False(result2);
        }

        /// <summary>
        /// MoveNext - 単一日本語文字を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_SingleJapaneseCharacter_Success()
        {
            // Arrange
            var text = "あ";
            var bytes = Encoding.UTF8.GetBytes(text);
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の Rune
            var result1 = enumerator.MoveNext();

            // Assert
            Assert.True(result1);
            Assert.Equal('あ', enumerator.Current.Value);

            // Act - 末尾を超えて移動
            var result2 = enumerator.MoveNext();

            // Assert
            Assert.False(result2);
        }

        #endregion

        #region Reset()

        /// <summary>
        /// Reset - 列挙子を先頭にリセットする
        /// </summary>
        [Fact]
        public void Reset_ResetsToBeginning()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("ABC");
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act - いくつか進める
            enumerator.MoveNext();
            enumerator.MoveNext();

            // Assert - 現在の Rune は 'B'
            Assert.Equal('B', enumerator.Current.Value);

            // Act - リセット
            enumerator.Reset();

            // Assert - Current はデフォルト値に戻る
            Assert.Equal(default(Rune), enumerator.Current);
        }

        /// <summary>
        /// Reset - リセット後に MoveNext で再度列挙できる
        /// </summary>
        [Fact]
        public void Reset_AfterReset_CanEnumerateAgain()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の列挙
            enumerator.MoveNext();
            var firstRune = enumerator.Current;

            // 末尾まで進める
            while (enumerator.MoveNext()) { }

            // Assert - 末尾に達している
            Assert.False(enumerator.MoveNext());

            // Act - リセットして再度列挙
            enumerator.Reset();
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal(firstRune.Value, enumerator.Current.Value);
        }

        /// <summary>
        /// Reset - 空のシーケンスでリセットしても問題ない
        /// </summary>
        [Fact]
        public void Reset_EmptySequence_NoException()
        {
            // Arrange
            var bytes = Array.Empty<byte>();
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act & Assert - 例外が発生しないことを確認
            enumerator.Reset();
            enumerator.Reset();
        }

        #endregion

        #region GetEnumerator()

        /// <summary>
        /// GetEnumerator - 列挙子自身を返す
        /// </summary>
        [Fact]
        public void GetEnumerator_ReturnsSelf()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var enumerator = new Utf8StringSpan.RuneEnumerator(bytes, replaceInvalidSequences: true);

            // Act
            var result = enumerator.GetEnumerator();

            // Assert
            Assert.Equal(enumerator.Current, result.Current);
        }

        #endregion
    }
}
