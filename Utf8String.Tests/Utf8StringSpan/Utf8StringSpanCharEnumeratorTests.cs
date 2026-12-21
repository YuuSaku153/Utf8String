// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringSpan.CharEnumerator 構造体の単体テスト
    /// </summary>
    public class Utf8StringSpanCharEnumeratorTests
    {
        #region CharEnumerator(ReadOnlySpan<byte> source, bool replaceInvalidSequences)

        /// <summary>
        /// コンストラクタ - 有効な UTF-8 バイトシーケンスを指定した場合
        /// </summary>
        [Fact]
        public void Ctor_ReadOnlySpan_ValidUtf8Sequence_InitializesCorrectly()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");

            // Act
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Assert
            // 初期状態では Current はデフォルト値
            Assert.Equal(default(char), enumerator.Current);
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
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Assert
            Assert.Equal(default(char), enumerator.Current);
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
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: false);

            // Assert
            Assert.Equal(default(char), enumerator.Current);
        }

        #endregion

        #region MoveNext()

        /// <summary>
        /// MoveNext - ASCII 文字シーケンスを正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_AsciiSequence_AllCharsEnumerated()
        {
            // Arrange
            var text = "Hello";
            var bytes = Encoding.UTF8.GetBytes(text);

            // Act & Assert
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(5, chars.Count);
            Assert.Equal('H', chars[0]);
            Assert.Equal('e', chars[1]);
            Assert.Equal('l', chars[2]);
            Assert.Equal('l', chars[3]);
            Assert.Equal('o', chars[4]);
        }

        /// <summary>
        /// MoveNext - 日本語文字（マルチバイト）を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_JapaneseText_MultiByteChars()
        {
            // Arrange
            var text = "あいうえお";
            var bytes = Encoding.UTF8.GetBytes(text);

            // Act
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(5, chars.Count);
            Assert.Equal('あ', chars[0]);
            Assert.Equal('い', chars[1]);
            Assert.Equal('う', chars[2]);
            Assert.Equal('え', chars[3]);
            Assert.Equal('お', chars[4]);
        }

        /// <summary>
        /// MoveNext - 絵文字（サロゲートペア）を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_Emoji_SurrogatePair()
        {
            // Arrange
            var text = "😀";
            var bytes = Encoding.UTF8.GetBytes(text);

            // Act
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert
            // 絵文字はサロゲートペアなので 2 つの char になる
            Assert.Equal(2, chars.Count);
            Assert.True(char.IsHighSurrogate(chars[0]));
            Assert.True(char.IsLowSurrogate(chars[1]));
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
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(7, chars.Count); // "Hello " (6) + "あ" (1)
            Assert.Equal('H', chars[0]);
            Assert.Equal('e', chars[1]);
            Assert.Equal('l', chars[2]);
            Assert.Equal('l', chars[3]);
            Assert.Equal('o', chars[4]);
            Assert.Equal(' ', chars[5]);
            Assert.Equal('あ', chars[6]);
        }

        /// <summary>
        /// MoveNext - 空のシーケンスの場合、false を返す
        /// </summary>
        [Fact]
        public void MoveNext_EmptySequence_ReturnsFalse()
        {
            // Arrange
            var bytes = Array.Empty<byte>();
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act
            var result = enumerator.MoveNext();

            // Assert
            Assert.False(result);
            Assert.Equal(default(char), enumerator.Current);
        }

        /// <summary>
        /// MoveNext - シーケンスの末尾に達した場合、false を返す
        /// </summary>
        [Fact]
        public void MoveNext_EndOfSequence_ReturnsFalse()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hi");
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の文字に進む
            Assert.True(enumerator.MoveNext());
            Assert.Equal('H', enumerator.Current);

            // 2 番目の文字に進む
            Assert.True(enumerator.MoveNext());
            Assert.Equal('i', enumerator.Current);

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
            // Arrange - 0xFF は不正な先頭バイト、0x41 は 'A'
            var bytes = new byte[] { 0xFF, 0x41 };
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert - 不正バイトは U+FFFD、後続の 'A' はそのまま列挙される
            Assert.Equal(new[] { '\uFFFD', 'A' }, chars);
        }

        /// <summary>
        /// MoveNext - 単独の後続バイト (0x80-0xBF) は replaceInvalidSequences=true の場合、置換文字になる
        /// </summary>
        [Fact]
        public void MoveNext_LoneContinuationByte_ReplaceWithReplacementChar()
        {
            // Arrange
            var bytes = new byte[] { 0x80, 0x41 }; // 単独の後続バイト + 'A'
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(new[] { '\uFFFD', 'A' }, chars);
        }

        /// <summary>
        /// MoveNext - 不正な先頭バイトの直後に有効な文字が続く場合、各バイトが個別に処理される
        /// </summary>
        [Fact]
        public void MoveNext_InvalidLeadByteFollowedByValidAscii_ReplacedThenEnumerated()
        {
            // Arrange - 0xC3 は 2 バイトシーケンスの先頭だが 0x28 '(' は不正な後続バイト
            var bytes = new byte[] { 0xC3, 0x28, 0x41 };
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert - 0xC3 のみ置換され、0x28 と 0x41 は ASCII として残る
            Assert.Equal(new[] { '\uFFFD', '(', 'A' }, chars);
        }

        /// <summary>
        /// MoveNext - 無効な UTF-8 シーケンスで replaceInvalidSequences=false の場合、例外をスローする
        /// </summary>
        [Fact]
        public void MoveNext_InvalidUtf8Sequence_ReplaceInvalidSequencesFalse_ThrowsException()
        {
            // Arrange
            var bytes = new byte[] { 0xFF, 0x41 };
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: false);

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
        /// MoveNext - バッファ末尾で切り詰められたマルチバイトシーケンスは replaceInvalidSequences とは無関係に例外をスローする
        /// </summary>
        /// <remarks>
        /// 実装は <c>isFinalBlock: false</c> で <see cref="System.Text.Unicode.Utf8.ToUtf16(ReadOnlySpan{byte}, Span{char}, out int, out int, bool, bool)"/> を
        /// 呼び出すため、未完了のシーケンスは NeedMoreBytes となり 1 バイトも消費できない。
        /// </remarks>
        [Fact]
        public void MoveNext_TruncatedMultiByteSequenceAtEnd_ThrowsException()
        {
            // Arrange - '你' (E4 B8 80) の先頭 2 バイトのみ
            var bytes = new byte[] { 0xE4, 0xB8 };
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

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
        /// MoveNext - 有効な文字の後に切り詰められたシーケンスが続く場合、有効な文字まで列挙してから例外をスローする
        /// </summary>
        [Fact]
        public void MoveNext_TruncatedSequenceAfterValidCharacter_EnumeratesThenThrows()
        {
            // Arrange - 'A' + 切り詰められた 3 バイトシーケンス
            var bytes = new byte[] { 0x41, 0xE4, 0xB8 };
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();
            var threw = false;

            // Act
            try
            {
                while (enumerator.MoveNext())
                {
                    chars.Add(enumerator.Current);
                }
            }
            catch (EncoderFallbackException)
            {
                threw = true;
            }

            // Assert
            Assert.True(threw);
            Assert.Equal(new[] { 'A' }, chars);
        }

        /// <summary>
        /// Reset - サロゲートペアの途中まで列挙した後にリセットすると、上位サロゲートから再開する
        /// </summary>
        [Fact]
        public void Reset_AfterSurrogatePairPartialAdvance_RestartsWithHighSurrogate()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("\U0001F600"); // 4 バイトの絵文字
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 上位サロゲートだけ取得してからリセット
            Assert.True(enumerator.MoveNext());
            Assert.True(char.IsHighSurrogate(enumerator.Current));
            enumerator.Reset();
            enumerator.MoveNext();

            // Assert
            Assert.True(char.IsHighSurrogate(enumerator.Current));
        }

        /// <summary>
        /// MoveNext - 単一 ASCII 文字を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_SingleAsciiCharacter_Success()
        {
            // Arrange
            var bytes = new byte[] { 65 }; // 'A'
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の文字
            var result1 = enumerator.MoveNext();

            // Assert
            Assert.True(result1);
            Assert.Equal('A', enumerator.Current);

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
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の文字
            var result1 = enumerator.MoveNext();

            // Assert
            Assert.True(result1);
            Assert.Equal('あ', enumerator.Current);

            // Act - 末尾を超えて移動
            var result2 = enumerator.MoveNext();

            // Assert
            Assert.False(result2);
        }

        /// <summary>
        /// MoveNext - 英数記号を正しく列挙する
        /// </summary>
        [Fact]
        public void MoveNext_AlphanumericAndSymbols_Success()
        {
            // Arrange
            var text = "ABC123!@#";
            var bytes = Encoding.UTF8.GetBytes(text);
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(9, chars.Count);
            Assert.Equal("ABC123!@#", new string(chars.ToArray()));
        }

        /// <summary>
        /// MoveNext - 境界値：最大長さの ASCII シーケンスを処理する
        /// </summary>
        [Fact]
        public void MoveNext_MaxLengthAsciiSequence_Success()
        {
            // Arrange
            var text = new string('A', 1000);
            var bytes = Encoding.UTF8.GetBytes(text);
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);
            var chars = new List<char>();

            // Act
            while (enumerator.MoveNext())
            {
                chars.Add(enumerator.Current);
            }

            // Assert
            Assert.Equal(1000, chars.Count);
            Assert.All(chars, c => Assert.Equal('A', c));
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
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act - いくつか進める
            enumerator.MoveNext();
            enumerator.MoveNext();

            // Assert - 現在の文字は 'B'
            Assert.Equal('B', enumerator.Current);

            // Act - リセット
            enumerator.Reset();

            // Assert - Current はデフォルト値に戻る
            Assert.Equal(default(char), enumerator.Current);
        }

        /// <summary>
        /// Reset - リセット後に MoveNext で再度列挙できる
        /// </summary>
        [Fact]
        public void Reset_AfterReset_CanEnumerateAgain()
        {
            // Arrange
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act - 最初の列挙
            enumerator.MoveNext();
            var firstChar = enumerator.Current;

            // 末尾まで進める
            while (enumerator.MoveNext()) { }

            // Assert - 末尾に達している
            Assert.False(enumerator.MoveNext());

            // Act - リセットして再度列挙
            enumerator.Reset();
            var result = enumerator.MoveNext();

            // Assert
            Assert.True(result);
            Assert.Equal(firstChar, enumerator.Current);
        }

        /// <summary>
        /// Reset - 空のシーケンスでリセットしても問題ない
        /// </summary>
        [Fact]
        public void Reset_EmptySequence_NoException()
        {
            // Arrange
            var bytes = Array.Empty<byte>();
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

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
            var enumerator = new Utf8StringSpan.CharEnumerator(bytes, replaceInvalidSequences: true);

            // Act
            var result = enumerator.GetEnumerator();

            // Assert
            Assert.Equal(enumerator.Current, result.Current);
        }

        #endregion
    }
}
