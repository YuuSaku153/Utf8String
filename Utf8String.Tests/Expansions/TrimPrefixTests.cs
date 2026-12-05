using System;
using System.Buffers;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests.Expansions
{
    /// <summary>
    /// Utf8StringExpansions.TrimPrefix メソッドの単体テスト
    /// </summary>
    public class TrimPrefixTests
    {
        #region Utf8StringMemory TrimPrefix(this Utf8StringMemory self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimPrefix - 空のプレフィックス配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_EmptyTrimStringsArray_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = memory.TrimPrefix(trimStrings);

            // Assert
            Assert.Equal(memory.Length, result.Length);
            Assert.Equal(memory.ToString(), result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 単一のプレフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_SinglePrefixMatches_RemovesPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal("Hi There", Encoding.UTF8.GetString(result.Span));
            Assert.Equal(8, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 単一のプレフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_SinglePrefixDoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal(memory.Length, result.Length);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスのうち長い方が一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_LongerOfMultiplePrefixesMatches_RemovesLongerPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)' ', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var memory = new Utf8StringMemory(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)' ' });

            // Act
            var result = memory.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal("World", Encoding.UTF8.GetString(result.Span));
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスのうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_ShorterOfMultiplePrefixesMatches_RemovesShorterPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = memory.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal("There", Encoding.UTF8.GetString(result.Span));
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスがすべて一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_NoPrefixMatches_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'G', (byte)'o', (byte)'o', (byte)'d' });

            // Act
            var result = memory.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal(memory.Length, result.Length);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimPrefix - プレフィックスが入力文字列と完全に一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_PrefixMatchesEntireInput_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 入力文字列が空の場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_EmptyInput_ReturnsEmpty()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - プレフィックスが空の場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_EmptyPrefix_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal(memory.Length, result.Length);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimPrefix - 境界値：プレフィックスが 1 バイトの場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_OneBytePrefix_MatchesAndRemoves()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal("ello", Encoding.UTF8.GetString(result.Span));
            Assert.Equal(4, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 境界値：入力文字列が 1 バイトの場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_OneByteInput_PrefixMatches_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { (byte)'H' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 境界値：入力文字列が 1 バイトでプレフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_OneByteInput_PrefixDoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'W' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal(1, result.Length);
            Assert.Equal("H", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimPrefix - UTF-8 多バイト文字を含むプレフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_MultiByteUtf8Prefix_MatchesAndRemoves()
        {
            // Arrange
            var prefixBytes = Encoding.UTF8.GetBytes("こんにちは");
            var inputBytes = Encoding.UTF8.GetBytes("こんにちは世界");
            var memory = new Utf8StringMemory(inputBytes);
            var prefix = new Utf8StringMemory(prefixBytes);

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal("世界", Encoding.UTF8.GetString(result.Span));
        }

        /// <summary>
        /// TrimPrefix - 3 つのプレフィックスのうち真ん中のものが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_ThreePrefixes_MiddleOneMatches_RemovesMiddlePrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });
            var prefix3 = new Utf8StringMemory(new byte[] { (byte)'G', (byte)'o', (byte)'o', (byte)'d' });

            // Act
            var result = memory.TrimPrefix(prefix1, prefix2, prefix3);

            // Assert
            Assert.Equal("There", Encoding.UTF8.GetString(result.Span));
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 重複するプレフィックスが指定された場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_DuplicatePrefixes_RemovesPrefixOnce()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = memory.TrimPrefix(prefix, prefix, prefix);

            // Assert
            Assert.Equal("There", Encoding.UTF8.GetString(result.Span));
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - プレフィックスの一部が一致するが完全には一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringMemory_PrefixPartialMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var memory = new Utf8StringMemory(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'!' });

            // Act
            var result = memory.TrimPrefix(prefix);

            // Assert
            Assert.Equal(memory.Length, result.Length);
            Assert.Equal("Hello", Encoding.UTF8.GetString(result.Span));
        }

        #endregion

        #region Utf8StringSequence TrimPrefix(this Utf8StringSequence self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimPrefix - 空のプレフィックス配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_EmptyTrimStringsArray_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = sequence.TrimPrefix(trimStrings);

            // Assert
            Assert.Equal(sequence.Length, result.Length);
            Assert.Equal(sequence.ToString(), result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 単一のプレフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_SinglePrefixMatches_RemovesPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal("Hi There", result.ToString());
            Assert.Equal(8, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 単一のプレフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_SinglePrefixDoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal(sequence.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスのうち長い方が一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_LongerOfMultiplePrefixesMatches_RemovesLongerPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)' ', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var sequence = new Utf8StringSequence(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)' ' });

            // Act
            var result = sequence.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal("World", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスのうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_ShorterOfMultiplePrefixesMatches_RemovesShorterPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = sequence.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal("There", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスがすべて一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_NoPrefixMatches_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'G', (byte)'o', (byte)'o', (byte)'d' });

            // Act
            var result = sequence.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal(sequence.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - プレフィックスが入力文字列と完全に一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_PrefixMatchesEntireInput_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 入力文字列が空の場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_EmptyInput_ReturnsEmpty()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - プレフィックスが空の場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_EmptyPrefix_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal(sequence.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 境界値：プレフィックスが 1 バイトの場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_OneBytePrefix_MatchesAndRemoves()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal("ello", result.ToString());
            Assert.Equal(4, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 境界値：入力文字列が 1 バイトの場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_OneByteInput_PrefixMatches_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { (byte)'H' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 境界値：入力文字列が 1 バイトでプレフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_OneByteInput_PrefixDoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'W' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal(1, result.Length);
            Assert.Equal("H", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - UTF-8 多バイト文字を含むプレフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_MultiByteUtf8Prefix_MatchesAndRemoves()
        {
            // Arrange
            var prefixBytes = Encoding.UTF8.GetBytes("こんにちは");
            var inputBytes = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(inputBytes);
            var prefix = new Utf8StringMemory(prefixBytes);

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal("世界", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 3 つのプレフィックスのうち真ん中のものが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_Three_prefixes_MiddleOneMatches_RemovesMiddlePrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });
            var prefix3 = new Utf8StringMemory(new byte[] { (byte)'G', (byte)'o', (byte)'o', (byte)'d' });

            // Act
            var result = sequence.TrimPrefix(prefix1, prefix2, prefix3);

            // Assert
            Assert.Equal("There", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 重複するプレフィックスが指定された場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_DuplicatePrefixes_RemovesPrefixOnce()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = sequence.TrimPrefix(prefix, prefix, prefix);

            // Assert
            Assert.Equal("There", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - プレフィックスの一部が一致するが完全には一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSequence_PrefixPartialMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var sequence = new Utf8StringSequence(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'!' });

            // Act
            var result = sequence.TrimPrefix(prefix);

            // Assert
            Assert.Equal(sequence.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        #endregion

        #region Utf8StringSpan TrimPrefix(this Utf8StringSpan self, params ReadOnlySpan<Utf8StringMemory> trimStrings)

        /// <summary>
        /// TrimPrefix - 空のプレフィックス配列を指定した場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_EmptyTrimStringsArray_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var trimStrings = Array.Empty<Utf8StringMemory>();

            // Act
            var result = span.TrimPrefix(trimStrings);

            // Assert
            Assert.Equal(span.Length, result.Length);
            Assert.Equal(span.ToString(), result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 単一のプレフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_SinglePrefixMatches_RemovesPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal("Hi There", result.ToString());
            Assert.Equal(8, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 単一のプレフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_SinglePrefixDoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal(span.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスのうち長い方が一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_LongerOfMultiplePrefixesMatches_RemovesLongerPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)' ', (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' };
            var span = new Utf8StringSpan(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)' ' });

            // Act
            var result = span.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal("World", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスのうち短い方が一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_ShorterOfMultiplePrefixesMatches_RemovesShorterPrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = span.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal("There", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 複数のプレフィックスがすべて一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_NoPrefixMatches_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'G', (byte)'o', (byte)'o', (byte)'d' });

            // Act
            var result = span.TrimPrefix(prefix1, prefix2);

            // Assert
            Assert.Equal(span.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - プレフィックスが入力文字列と完全に一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_PrefixMatchesEntireInput_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 入力文字列が空の場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_EmptyInput_ReturnsEmpty()
        {
            // Arrange
            var input = Array.Empty<byte>();
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - プレフィックスが空の場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_EmptyPrefix_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(Array.Empty<byte>());

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal(span.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 境界値：プレフィックスが 1 バイトの場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_OneBytePrefix_MatchesAndRemoves()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal("ello", result.ToString());
            Assert.Equal(4, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 境界値：入力文字列が 1 バイトの場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_OneByteInput_PrefixMatches_ReturnsEmpty()
        {
            // Arrange
            var input = new byte[] { (byte)'H' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal(0, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 境界値：入力文字列が 1 バイトでプレフィックスが一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_OneByteInput_PrefixDoesNotMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'W' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal(1, result.Length);
            Assert.Equal("H", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - UTF-8 多バイト文字を含むプレフィックスが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_MultiByteUtf8Prefix_MatchesAndRemoves()
        {
            // Arrange
            var prefixBytes = Encoding.UTF8.GetBytes("こんにちは");
            var inputBytes = Encoding.UTF8.GetBytes("こんにちは世界");
            var span = new Utf8StringSpan(inputBytes);
            var prefix = new Utf8StringMemory(prefixBytes);

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal("世界", result.ToString());
        }

        /// <summary>
        /// TrimPrefix - 3 つのプレフィックスのうち真ん中のものが一致する場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_ThreePrefixes_MiddleOneMatches_RemovesMiddlePrefix()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var prefix1 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' });
            var prefix2 = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });
            var prefix3 = new Utf8StringMemory(new byte[] { (byte)'G', (byte)'o', (byte)'o', (byte)'d' });

            // Act
            var result = span.TrimPrefix(prefix1, prefix2, prefix3);

            // Assert
            Assert.Equal("There", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - 重複するプレフィックスが指定された場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_DuplicatePrefixes_RemovesPrefixOnce()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'i', (byte)' ', (byte)'T', (byte)'h', (byte)'e', (byte)'r', (byte)'e' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'i', (byte)' ' });

            // Act
            var result = span.TrimPrefix(prefix, prefix, prefix);

            // Assert
            Assert.Equal("There", result.ToString());
            Assert.Equal(5, result.Length);
        }

        /// <summary>
        /// TrimPrefix - プレフィックスの一部が一致するが完全には一致しない場合
        /// </summary>
        [Fact]
        public void TrimPrefix_Utf8StringSpan_PrefixPartialMatch_ReturnsOriginal()
        {
            // Arrange
            var input = new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };
            var span = new Utf8StringSpan(input);
            var prefix = new Utf8StringMemory(new byte[] { (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o', (byte)'!' });

            // Act
            var result = span.TrimPrefix(prefix);

            // Assert
            Assert.Equal(span.Length, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        #endregion
    }
}
