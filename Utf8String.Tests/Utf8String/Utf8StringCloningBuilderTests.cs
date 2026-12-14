// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Text;
using System.Text.Unicode;
using Xunit;
using YuuSaku.Text;
using YuuSaku.Buffers;


namespace Utf8String.Tests
{
    /// <summary>
    /// Utf8StringCloningBuilder 構造体の単体テスト
    /// </summary>
    public class Utf8StringCloningBuilderTests
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ - デフォルトコンストラクタで初期化した場合
        /// </summary>
        [Fact]
        public void Ctor_Default_InitializesEmpty()
        {
            // Act
            var builder = new Utf8StringCloningBuilder();

            // Assert
            var sequence = builder.ToStringSequence();
            Assert.Empty(sequence);
            Assert.True(sequence.IsEmpty);
        }

        #endregion

        #region Append(byte value)

        /// <summary>
        /// Append - 単一の byte 値を付加した場合
        /// </summary>
        [Fact]
        public void Append_ByteValue_ValidValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            byte value = 0x41; // 'A'

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(1, sequence.Length);
            Assert.Equal(value, sequence.FirstSpan[0]);
        }

        /// <summary>
        /// Append - 複数の byte 値を順に付加した場合
        /// </summary>
        [Fact]
        public void Append_ByteValue_MultipleValues_AppendsAll()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            byte[] values = [0x48, 0x65, 0x6C, 0x6C, 0x6F]; // "Hello"

            // Act
            foreach (var value in values)
            {
                builder.Append(value);
            }
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(values.Length, sequence.Length);
            Assert.True(sequence.ToArray().SequenceEqual(values));
        }

        /// <summary>
        /// Append - 0 値を付加した場合（境界値）
        /// </summary>
        [Fact]
        public void Append_ByteValue_ZeroValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            byte value = 0;

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(1, sequence.Length);
            Assert.Equal(0, sequence.FirstSpan[0]);
        }

        /// <summary>
        /// Append - 最大値 (255) を付加した場合（境界値）
        /// </summary>
        [Fact]
        public void Append_ByteValue_MaxValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            byte value = byte.MaxValue;

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(1, sequence.Length);
            Assert.Equal(byte.MaxValue, sequence.FirstSpan[0]);
        }

        #endregion

        #region Append(char value)

        /// <summary>
        /// Append - 単一の ASCII char 値を付加した場合
        /// </summary>
        [Fact]
        public void Append_CharValue_AsciiValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            char value = 'A';

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(1, sequence.Length);
            Assert.Equal((byte)'A', sequence.FirstSpan[0]);
            Assert.Equal("A", sequence.ToString());
        }

        /// <summary>
        /// Append - 単一の日本語 char 値を付加した場合（多バイト文字）
        /// </summary>
        [Fact]
        public void Append_CharValue_JapaneseValue_AppendsAsMultiByte()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            char value = 'あ';

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            // 'あ' は UTF-8 で 3 バイト
            Assert.Equal(3, sequence.Length);
            Assert.Equal("あ", sequence.ToString());
        }

        /// <summary>
        /// Append - 複数の char 値を順に付加した場合
        /// </summary>
        [Fact]
        public void Append_CharValue_MultipleValues_AppendsAll()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            char[] values = ['H', 'e', 'l', 'l', 'o'];

            // Act
            foreach (var value in values)
            {
                builder.Append(value);
            }
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(5, sequence.Length);
            Assert.Equal("Hello", sequence.ToString());
        }

        /// <summary>
        /// Append - 境界値 char (最小値) を付加した場合
        /// </summary>
        [Fact]
        public void Append_CharValue_MinValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            char value = char.MinValue;

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(1, sequence.Length);
            Assert.Equal(char.MinValue, (char)sequence.FirstSpan[0]);
        }

        #endregion

        #region Append(Rune value)

        /// <summary>
        /// Append - 単一の ASCII Rune 値を付加した場合
        /// </summary>
        [Fact]
        public void Append_RuneValue_AsciiValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var value = new Rune('A');

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(1, sequence.Length);
            Assert.Equal((byte)'A', sequence.FirstSpan[0]);
            Assert.Equal("A", sequence.ToString());
        }

        /// <summary>
        /// Append - 単一の多バイト Rune 値を付加した場合
        /// </summary>
        [Fact]
        public void Append_RuneValue_MultiByteValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var value = new Rune(0x3042); // 'あ'

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(3, sequence.Length);
            Assert.Equal("あ", sequence.ToString());
        }

        /// <summary>
        /// Append - 複数の Rune 値を順に付加した場合
        /// </summary>
        [Fact]
        public void Append_RuneValue_MultipleValues_AppendsAll()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var values = new[] { new Rune('H'), new Rune('e'), new Rune('l'), new Rune('l'), new Rune('o') };

            // Act
            foreach (var value in values)
            {
                builder.Append(value);
            }
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(5, sequence.Length);
            Assert.Equal("Hello", sequence.ToString());
        }

        /// <summary>
        /// Append - 境界値 Rune (最小値 U+0000) を付加した場合
        /// </summary>
        [Fact]
        public void Append_RuneValue_MinValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var value = new Rune(0x0000);

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(1, sequence.Length);
            Rune.DecodeFromUtf8(sequence.ToArray(), out Rune rune, out int _);
            Assert.Equal(new Rune(0x0000), rune);
        }

        /// <summary>
        /// Append - 境界値 Rune (最大値 U+10FFFF) を付加した場合
        /// </summary>
        [Fact]
        public void Append_RuneValue_MaxValue_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var value = new Rune(0x10FFFF);

            // Act
            builder.Append(value);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(4, sequence.Length); // U+10FFFF は 4 バイト UTF-8
            Rune.DecodeFromUtf8(sequence.ToArray(), out Rune rune, out int _);
            Assert.Equal(new Rune(0x10FFFF), rune);
        }

        #endregion

        #region Append(Utf8StringSpan span)

        /// <summary>
        /// Append - 空の Utf8StringSpan を付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSpan_EmptySpan_DoesNotAppend()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var span = Utf8StringSpan.Empty;

            // Act
            builder.Append(span);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.True(sequence.IsEmpty);
        }

        /// <summary>
        /// Append - 有効な Utf8StringSpan を付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSpan_ValidSpan_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var span = new Utf8StringSpan(bytes);

            // Act
            builder.Append(span);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(5, sequence.Length);
            Assert.Equal("Hello", sequence.ToString());
        }

        /// <summary>
        /// Append - 複数の Utf8StringSpan を順に付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSpan_MultipleSpans_AppendsAll()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var span1 = new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello"));
            var span2 = new Utf8StringSpan(Encoding.UTF8.GetBytes(" "));
            var span3 = new Utf8StringSpan(Encoding.UTF8.GetBytes("World"));

            // Act
            builder.Append(span1);
            builder.Append(span2);
            builder.Append(span3);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(11, sequence.Length);
            Assert.Equal("Hello World", sequence.ToString());
        }

        /// <summary>
        /// Append - 多バイト文字を含む Utf8StringSpan を付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSpan_MultiByteChars_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var bytes = Encoding.UTF8.GetBytes("こんにちは");
            var span = new Utf8StringSpan(bytes);

            // Act
            builder.Append(span);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(15, sequence.Length); // 'こんにちは' は 15 バイト
            Assert.Equal("こんにちは", sequence.ToString());
        }

        /// <summary>
        /// Append - 空の Utf8StringSpan と有効な Utf8StringSpan を混合して付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSpan_EmptyAndValidMixed_AppendsValidOnly()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var emptySpan = Utf8StringSpan.Empty;
            var validSpan = new Utf8StringSpan(Encoding.UTF8.GetBytes("Test"));

            // Act
            builder.Append(emptySpan);
            builder.Append(validSpan);
            builder.Append(emptySpan);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(4, sequence.Length);
            Assert.Equal("Test", sequence.ToString());
        }

        #endregion

        #region Append(in Utf8StringSequence sequence)

        /// <summary>
        /// Append - 空の Utf8StringSequence を付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_EmptySequence_DoesNotAppend()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var sequence = new Utf8StringSequence();

            // Act
            builder.Append(in sequence);
            var result = builder.ToStringSequence();

            // Assert
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// Append - 単一セグメントの Utf8StringSequence を付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_SingleSegment_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var bytes = Encoding.UTF8.GetBytes("Hello");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            builder.Append(in sequence);
            var result = builder.ToStringSequence();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.Equal("Hello", result.ToString());
        }

        /// <summary>
        /// Append - 複数の Utf8StringSequence を順に付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_MultipleSequences_AppendsAll()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var sequence1 = new Utf8StringSequence(Encoding.UTF8.GetBytes("Hello"));
            var sequence2 = new Utf8StringSequence(Encoding.UTF8.GetBytes(" "));
            var sequence3 = new Utf8StringSequence(Encoding.UTF8.GetBytes("World"));

            // Act
            builder.Append(in sequence1);
            builder.Append(in sequence2);
            builder.Append(in sequence3);
            var result = builder.ToStringSequence();

            // Assert
            Assert.Equal(11, result.Length);
            Assert.Equal("Hello World", result.ToString());
        }

        /// <summary>
        /// Append - 多バイト文字を含む Utf8StringSequence を付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_MultiByteChars_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var bytes = Encoding.UTF8.GetBytes("こんにちは世界");
            var sequence = new Utf8StringSequence(bytes);

            // Act
            builder.Append(in sequence);
            var result = builder.ToStringSequence();

            // Assert
            Assert.Equal("こんにちは世界", result.ToString());
        }

        /// <summary>
        /// Append - 空の Utf8StringSequence と有効な Utf8StringSequence を混合して付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_EmptyAndValidMixed_AppendsValidOnly()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var emptySequence = new Utf8StringSequence();
            var validSequence = new Utf8StringSequence(Encoding.UTF8.GetBytes("Test"));

            // Act
            builder.Append(in emptySequence);
            builder.Append(in validSequence);
            builder.Append(in emptySequence);
            var result = builder.ToStringSequence();

            // Assert
            Assert.Equal(4, result.Length);
            Assert.Equal("Test", result.ToString());
        }

        #endregion

        #region ToStringSequence()

        /// <summary>
        /// ToStringSequence - 何も追加していない場合、空のシーケンスを返す
        /// </summary>
        [Fact]
        public void ToStringSequence_NoContent_ReturnsEmptySequence()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            var result = builder.ToStringSequence();

            // Assert
            Assert.Empty(result);
            Assert.True(result.IsEmpty);
        }

        /// <summary>
        /// ToStringSequence - コンテンツを追加した場合、正しいシーケンスを返す
        /// </summary>
        [Fact]
        public void ToStringSequence_WithContent_ReturnsCorrectSequence()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append(new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello World")));

            // Act
            var result = builder.ToStringSequence();

            // Assert
            Assert.Equal(11, result.Length);
            Assert.Equal("Hello World", result.ToString());
        }

        /// <summary>
        /// ToStringSequence - 複数回呼び出した場合、2 回目は ObjectDisposedException をスローする
        /// </summary>
        [Fact]
        public void ToStringSequence_MultipleCalls_ThrowsExceptionOnSecondCall()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append(new Utf8StringSpan(Encoding.UTF8.GetBytes("Hello")));

            // Act
            var result1 = builder.ToStringSequence();

            // Assert 1 回目は正常
            Assert.Equal("Hello", result1.ToString());

            // Assert 2 回目は例外
            Assert.Throws<ObjectDisposedException>(() => builder.ToStringSequence());
        }

        /// <summary>
        /// ToStringSequence - 複数の Append 後、シーケンスを作成した場合
        /// </summary>
        [Fact]
        public void ToStringSequence_AfterMultipleAppends_ReturnsAccumulatedContent()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append((byte)0x48); // 'H'
            builder.Append('e');
            builder.Append(new Rune('l'));
            builder.Append(new Utf8StringSpan(Encoding.UTF8.GetBytes("lo")));

            // Act
            var result = builder.ToStringSequence();

            // Assert
            Assert.Equal("Hello", result.ToString());
        }

        #endregion

        #region Large Data Tests (3MB)

        /// <summary>
        /// Append - 3MB のバイトデータを付加した場合（大規模データ）
        /// </summary>
        [Fact]
        public void Append_ByteValue_LargeData_3MB_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var size3MB = 3 * 1024 * 1024; // 3MB
            var data = new byte[size3MB];
            for (int i = 0; i < size3MB; i++)
            {
                data[i] = (byte)('A' + (i % 26)); // A-Z を繰り返す
            }

            // Act
            foreach (var b in data)
            {
                builder.Append(b);
            }
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(size3MB, sequence.Length);
            Assert.Equal(size3MB, sequence.ToArray().Length);
            Assert.Equal(data, sequence.ToArray());
        }

        /// <summary>
        /// Append - 3MB の Utf8StringSpan を付加した場合（大規模データ）
        /// </summary>
        [Fact]
        public void Append_Utf8StringSpan_LargeData_3MB_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var size3MB = 3 * 1024 * 1024; // 3MB
            var data = new byte[size3MB];
            for (int i = 0; i < size3MB; i++)
            {
                data[i] = (byte)('A' + (i % 26));
            }
            var span = new Utf8StringSpan(data);

            // Act
            builder.Append(span);
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(size3MB, sequence.Length);
            Assert.Equal(size3MB, sequence.ToArray().Length);
            Assert.Equal(data, sequence.ToArray());
        }

        /// <summary>
        /// Append - 3MB の Utf8StringSequence を付加した場合（大規模データ）
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_LargeData_3MB_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var size3MB = 3 * 1024 * 1024; // 3MB
            var data = new byte[size3MB];
            for (int i = 0; i < size3MB; i++)
            {
                data[i] = (byte)('A' + (i % 26));
            }
            var sequence = new Utf8StringSequence(data);

            // Act
            builder.Append(in sequence);
            var result = builder.ToStringSequence();

            // Assert
            Assert.Equal(size3MB, result.Length);
            Assert.Equal(size3MB, result.ToArray().Length);
            Assert.Equal(data, sequence.ToArray());
        }

        /// <summary>
        /// Append - 複数の 1MB データを付加して合計 3MB を構築した場合
        /// </summary>
        [Fact]
        public void Append_Multiple1MBData_CombinedTo3MB_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var size1MB = 1024 * 1024 + 1; // 1MB
            var data1 = new byte[size1MB];
            var data2 = new byte[size1MB];
            var data3 = new byte[size1MB];
            for (int i = 0; i < size1MB; i++)
            {
                data1[i] = (byte)('A' + (i % 26));
                data2[i] = (byte)('B' + (i % 26));
                data3[i] = (byte)('C' + (i % 26));
            }

            // Act
            builder.Append(new Utf8StringSpan(data1));
            builder.Append(new Utf8StringSpan(data2));
            builder.Append(new Utf8StringSpan(data3));
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(3 * size1MB, sequence.Length);
            Assert.Equal(3 * size1MB, sequence.ToArray().Length);
            Assert.Equal(data1, sequence.Slice(0, size1MB).ToArray());
            Assert.Equal(data2, sequence.Slice(size1MB, size1MB).ToArray());
            Assert.Equal(data3, sequence.Slice(size1MB * 2, size1MB).ToArray());
        }

        #endregion


        /// <summary>
        /// Append - 複数の 16.5MB データを付加して合計 3GB を構築した場合
        /// </summary>
        [Fact]
        public void Append_Multiple16_5MBData_CombinedTo3GB_AppendsSuccessfully()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var size3GB = 1024L * 1024 * 1024 * 6; // 3GB
            var size16_5MB = 1024 * 1024 * 16  + 1000 * 500; // 16.5MB
            var stream = new LazyMemoryStream(size3GB + size16_5MB);
            var data1 = new byte[size16_5MB];

            for (long len = 0; len < size3GB; )
            {
                var span = new Span<byte>(data1);
                span = span.Slice(0, Random.Shared.Next(data1.Length + 1));
                Random.Shared.NextBytes(span);
                stream.Write(span);

                // Act
                builder.Append(span);
                len += span.Length;
            }

            // Act
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(stream.Length, sequence.Length);
            Assert.True(((Utf8StringSequence)stream.AsSequence()).Equals(sequence));
        }


    }
}
