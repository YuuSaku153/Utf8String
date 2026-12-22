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

        #region Length

        /// <summary>
        /// Length - 初期化直後の場合
        /// </summary>
        [Fact]
        public void Length_Initial_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            var length = builder.Length;

            // Assert
            Assert.Equal(0L, length);
        }

        /// <summary>
        /// Length - ASCII 文字列を複数回付加した場合
        /// </summary>
        [Fact]
        public void Length_MultipleAsciiAppends_ReturnsTotalByteCount()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            builder.Append("Hello");
            builder.Append(" ");
            builder.Append("World");

            // Assert
            Assert.Equal(11L, builder.Length);
        }

        /// <summary>
        /// Length - マルチバイト文字列を付加した場合
        /// </summary>
        [Fact]
        public void Length_MultiByteAppends_ReturnsByteCountNotCharCount()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            builder.Append("あ");

            // Assert
            Assert.Equal(3L, builder.Length);
        }

        /// <summary>
        /// Length - 空文字列を付加した場合
        /// </summary>
        [Fact]
        public void Length_EmptyStringAppend_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            builder.Append(string.Empty);

            // Assert
            Assert.Equal(0L, builder.Length);
        }

        #endregion

        #region Clear

        /// <summary>
        /// Clear - データが追加された状態で呼び出した場合
        /// </summary>
        [Fact]
        public void Clear_AfterAppend_ResetsLengthAndContent()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");

            // Act
            builder.Clear();

            // Assert
            Assert.Equal(0L, builder.Length);
            Assert.Equal(string.Empty, builder.ToString());
        }

        /// <summary>
        /// Clear - 呼び出し後にビルダーを再利用した場合
        /// </summary>
        [Fact]
        public void Clear_ThenAppend_ReusesBuilder()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("First");
            builder.Clear();

            // Act
            builder.Append("Second");

            // Assert
            Assert.Equal(6L, builder.Length);
            Assert.Equal("Second", builder.ToString());
        }

        /// <summary>
        /// Clear - 空の状態で呼び出した場合
        /// </summary>
        [Fact]
        public void Clear_EmptyBuilder_DoesNotThrow()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act & Assert
            builder.Clear();
            Assert.Equal(0L, builder.Length);
        }

        /// <summary>
        /// Clear - 大量データで.large バッファを使用した後に呼び出した場合
        /// </summary>
        [Fact]
        public void Clear_AfterLargeAppend_ResetsBuilder()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var large = new string('あ', 2000);
            builder.Append(large);

            // Act
            builder.Clear();

            // Assert
            Assert.Equal(0L, builder.Length);
            Assert.Equal(string.Empty, builder.ToString());
        }

        /// <summary>
        /// Clear - 破棄後に呼び出した場合
        /// </summary>
        [Fact]
        public void Clear_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Clear());
        }

        #endregion

        #region Append(string)

        /// <summary>
        /// Append(string) - ASCII 文字列を付加した場合
        /// </summary>
        [Fact]
        public void Append_String_AppendsAsciiText()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            builder.Append("Hello");

            // Assert
            Assert.Equal("Hello", builder.ToString());
        }

        /// <summary>
        /// Append(string) - 複数回付加して連結される場合
        /// </summary>
        [Fact]
        public void Append_String_MultipleCalls_Concatenates()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            builder.Append("Hello");
            builder.Append(", ");
            builder.Append("World");
            builder.Append('!');

            // Assert
            Assert.Equal("Hello, World!", builder.ToString());
        }

        /// <summary>
        /// Append(string) - マルチバイト文字列を付加した場合
        /// </summary>
        [Fact]
        public void Append_String_AppendsMultiByteText()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            builder.Append("こんにちは");

            // Assert
            Assert.Equal(15L, builder.Length);
            Assert.Equal("こんにちは", builder.ToString());
        }

        /// <summary>
        /// Append(string) - 空文字列を付加した場合
        /// </summary>
        [Fact]
        public void Append_String_Empty_IsNoOp()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");

            // Act
            builder.Append(string.Empty);

            // Assert
            Assert.Equal(5L, builder.Length);
            Assert.Equal("Hello", builder.ToString());
        }

        /// <summary>
        /// Append(string) - null を付加した場合は何も追加されない
        /// </summary>
        [Fact]
        public void Append_String_Null_AppendsNothing()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            string? value = null;

            // Act
            builder.Append(value);

            // Assert
            Assert.Equal(0L, builder.Length);
            Assert.Equal(string.Empty, builder.ToString());
        }

        /// <summary>
        /// Append(string) - null 許容の文字列変数をキャストせずに付加した場合
        /// </summary>
        [Fact]
        public void Append_String_NullableVariable_NeedsNoCast()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            string? value = "Hello";

            // Act
            builder.Append(value);

            // Assert
            Assert.Equal(5L, builder.Length);
            Assert.Equal("Hello", builder.ToString());
        }

        /// <summary>
        /// Append(string) - 大きな文字列を付加した場合
        /// </summary>
        [Fact]
        public void Append_String_LargeText_AppendsAllBytes()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var text = new string('あ', 200);

            // Act
            builder.Append(text);

            // Assert
            Assert.Equal(600L, builder.Length);
            Assert.Equal(text, builder.ToString());
        }

        /// <summary>
        /// Append(string) - 破棄後に付加した場合
        /// </summary>
        [Fact]
        public void Append_String_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Append("Hello"));
        }

        #endregion

        #region CopyTo(Span<byte>)

        /// <summary>
        /// CopyTo - 十分なサイズの転送先にコピーした場合
        /// </summary>
        [Fact]
        public void CopyTo_SufficientDestination_CopiesAllBytes()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            var destination = new byte[5];

            // Act
            var written = builder.CopyTo(destination);

            // Assert
            Assert.Equal(5, written);
            Assert.Equal("Hello", Encoding.UTF8.GetString(destination));
        }

        /// <summary>
        /// CopyTo - 余剰のある転送先にコピーした場合
        /// </summary>
        [Fact]
        public void CopyTo_LargerDestination_CopiesOnlyLengthBytes()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("abc");
            var destination = new byte[10];

            // Act
            var written = builder.CopyTo(destination);

            // Assert
            Assert.Equal(3, written);
            Assert.Equal("abc", Encoding.UTF8.GetString(destination, 0, written));
        }

        /// <summary>
        /// CopyTo - 空のビルダーからコピーした場合
        /// </summary>
        [Fact]
        public void CopyTo_EmptyBuilder_ReturnsZero()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            var written = builder.CopyTo(Span<byte>.Empty);

            // Assert
            Assert.Equal(0, written);
        }

        /// <summary>
        /// CopyTo - 短すぎる転送先にコピーした場合
        /// </summary>
        [Fact]
        public void CopyTo_DestinationTooShort_ThrowsArgumentException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            var destination = new byte[3];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => builder.CopyTo(destination));
        }

        /// <summary>
        /// CopyTo - 複数回呼び出しても内容が変わらない場合
        /// </summary>
        [Fact]
        public void CopyTo_CalledTwice_IsNotDestructive()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            var first = new byte[5];
            var second = new byte[5];

            // Act
            var firstWritten = builder.CopyTo(first);
            var secondWritten = builder.CopyTo(second);

            // Assert
            Assert.Equal(firstWritten, secondWritten);
            Assert.Equal(first, second);
        }

        /// <summary>
        /// CopyTo - 大量データを含む場合
        /// </summary>
        [Fact]
        public void CopyTo_LargeContent_CopiesAllBytes()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var text = new string('あ', 2000);
            builder.Append(text);
            var destination = new byte[(int)builder.Length];

            // Act
            var written = builder.CopyTo(destination);

            // Assert
            Assert.Equal((int)builder.Length, written);
            Assert.Equal(text, Encoding.UTF8.GetString(destination, 0, written));
        }

        /// <summary>
        /// CopyTo - 破棄後に呼び出した場合
        /// </summary>
        [Fact]
        public void CopyTo_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.CopyTo(stackalloc byte[1]));
        }

        #endregion

        #region ToString

        /// <summary>
        /// ToString - 蓄積されたバイトがデコードされる場合
        /// </summary>
        [Fact]
        public void ToString_AfterAppend_ReturnsDecodedText()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            builder.Append(" ");
            builder.Append("世界");

            // Act
            var result = builder.ToString();

            // Assert
            Assert.Equal("Hello 世界", result);
        }

        /// <summary>
        /// ToString - 複数回呼び出した場合
        /// </summary>
        [Fact]
        public void ToString_CalledTwice_IsNotDestructive()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");

            // Act
            var first = builder.ToString();
            var second = builder.ToString();

            // Assert
            Assert.Equal("Hello", first);
            Assert.Equal(first, second);
            Assert.Equal(5L, builder.Length);
        }

        /// <summary>
        /// ToString - 空のビルダーの場合
        /// </summary>
        [Fact]
        public void ToString_EmptyBuilder_ReturnsEmptyString()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act
            var result = builder.ToString();

            // Assert
            Assert.Equal(string.Empty, result);
        }

        /// <summary>
        /// ToString - 大量データの場合
        /// </summary>
        [Fact]
        public void ToString_LargeContent_ReturnsDecodedText()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var text = new string('あ', 2000);
            builder.Append(text);

            // Act
            var result = builder.ToString();

            // Assert
            Assert.Equal(text, result);
        }

        /// <summary>
        /// ToString - 破棄後に呼び出した場合
        /// </summary>
        [Fact]
        public void ToString_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.ToString());
        }

        #endregion

        #region ToStringSequence() - 消費と破棄

        /// <summary>
        /// ToStringSequence - 破棄後に呼び出した場合
        /// </summary>
        [Fact]
        public void ToStringSequence_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.ToStringSequence());
        }

        /// <summary>
        /// ToStringSequence - 2 回呼び出すと 2 回目は ObjectDisposedException
        /// </summary>
        /// <remarks>
        /// ToStringSequence はビルダーを消費する（内部で disposed フラグを立てる）ため、
        /// 生成済みのシーケンスは有効だがビルダー自体は二度と使えない。
        /// </remarks>
        [Fact]
        public void ToStringSequence_CalledTwice_SecondCallThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            var first = builder.ToStringSequence();

            // Act
            var second = Assert.Throws<ObjectDisposedException>(() => builder.ToStringSequence());

            // Assert: 最初に生成したシーケンスはそのまま有効
            Assert.Equal("Hello", Encoding.UTF8.GetString(first.ToArray()));
            Assert.Equal("Utf8StringCloningBuilder", second.ObjectName);
        }

        /// <summary>
        /// ToStringSequence - 消費後は Clear / CopyTo / ToString も使用できない
        /// </summary>
        [Fact]
        public void ToStringSequence_ConsumesBuilder_OtherMembersThrow()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            builder.ToStringSequence();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Clear());
            Assert.Throws<ObjectDisposedException>(() => builder.CopyTo(new byte[16]));
            Assert.Throws<ObjectDisposedException>(() => builder.ToString());
        }

        /// <summary>
        /// ToStringSequence - Length は消費後も保持される
        /// </summary>
        [Fact]
        public void ToStringSequence_AfterConsume_LengthIsPreserved()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");

            // Act
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(5L, builder.Length);
            Assert.Equal(5L, sequence.Length);
        }

        /// <summary>
        /// ToStringSequence - キューバッファを複数またいだ内容が正確に返る
        /// </summary>
        [Fact]
        public void ToStringSequence_AcrossMultipleQueueBuffers_ReturnsExactContent()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var expected = new StringBuilder();
            for (int i = 0; i < 5; i++)
            {
                var chunk = new string((char)('a' + i), 100);
                builder.Append(chunk);
                expected.Append(chunk);
            }

            // Act
            var sequence = builder.ToStringSequence();

            // Assert
            Assert.Equal(500L, sequence.Length);
            Assert.Equal(expected.ToString(), Encoding.UTF8.GetString(sequence.ToArray()));
        }

        /// <summary>
        /// CopyTo - キューバッファを複数またいだ内容が正確にコピーされる
        /// </summary>
        [Fact]
        public void CopyTo_AcrossMultipleQueueBuffers_CopiesExactContent()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            var expected = new StringBuilder();
            for (int i = 0; i < 5; i++)
            {
                var chunk = new string((char)('a' + i), 100);
                builder.Append(chunk);
                expected.Append(chunk);
            }
            var destination = new byte[500];

            // Act
            var written = builder.CopyTo(destination);

            // Assert
            Assert.Equal(500, written);
            Assert.Equal(expected.ToString(), Encoding.UTF8.GetString(destination));
        }

        #endregion

        #region 破棄後の Append 各オーバーロード

        /// <summary>
        /// Append(byte) - 破棄後に付加した場合
        /// </summary>
        [Fact]
        public void Append_ByteValue_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Append((byte)0x41));
        }

        /// <summary>
        /// Append(char) - 破棄後に付加した場合
        /// </summary>
        [Fact]
        public void Append_CharValue_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Append('A'));
        }

        /// <summary>
        /// Append(Rune) - 破棄後に付加した場合
        /// </summary>
        [Fact]
        public void Append_RuneValue_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Append(new Rune(0x1F600)));
        }

        /// <summary>
        /// Append(Utf8StringSpan) - 破棄後に付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSpan_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();
            var bytes = Encoding.UTF8.GetBytes("Hello");

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Append(new Utf8StringSpan(bytes)));
        }

        /// <summary>
        /// Append(Utf8StringSequence) - 破棄後に付加した場合
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_AfterDispose_ThrowsObjectDisposedException()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();
            Utf8StringSequence sequence = new Utf8StringMemory(Encoding.UTF8.GetBytes("Hello"));

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => builder.Append(in sequence));
        }

        /// <summary>
        /// Append(string) - 破棄後に null / 空文字列を付加すると早期 return で例外にならない
        /// </summary>
        /// <remarks>
        /// null / 空文字列は内部の Append(Utf8StringSpan) まで到達しないため、
        /// disposed チェックを通過して何も起きない。付加操作として無害なので許容される挙動。
        /// </remarks>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Append_String_EmptyAfterDispose_IsNoOp(string? value)
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();

            // Act & Assert
            var exception = Record.Exception(() => builder.Append(value));
            Assert.Null(exception);
        }

        /// <summary>
        /// Append(Utf8StringSequence) - 破棄後に空シーケンスを付加すると早期 return で例外にならない
        /// </summary>
        [Fact]
        public void Append_Utf8StringSequence_EmptyAfterDispose_IsNoOp()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Dispose();
            Utf8StringSequence sequence = new Utf8StringMemory(Array.Empty<byte>());

            // Act & Assert
            var exception = Record.Exception(() => builder.Append(in sequence));
            Assert.Null(exception);
        }

        #endregion

        #region Dispose

        /// <summary>
        /// Dispose - 2 回呼び出しても例外にならない
        /// </summary>
        [Fact]
        public void Dispose_CalledTwice_DoesNotThrow()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");

            // Act & Assert
            builder.Dispose();
            var exception = Record.Exception(() => builder.Dispose());
            Assert.Null(exception);
        }

        /// <summary>
        /// Dispose - 何も付加していない状態でも例外にならない
        /// </summary>
        [Fact]
        public void Dispose_WithoutAnyAppend_DoesNotThrow()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();

            // Act & Assert
            var exception = Record.Exception(() => builder.Dispose());
            Assert.Null(exception);
        }

        /// <summary>
        /// Dispose - 大容量バッファ使用後も例外にならない
        /// </summary>
        [Fact]
        public void Dispose_AfterLargeAppend_DoesNotThrow()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append(new string('A', 2 * 1024 * 1024));

            // Act & Assert
            var exception = Record.Exception(() => builder.Dispose());
            Assert.Null(exception);
        }

        /// <summary>
        /// Dispose - ToStringSequence 消費後に呼び出しても例外にならない
        /// </summary>
        [Fact]
        public void Dispose_AfterToStringSequence_DoesNotThrow()
        {
            // Arrange
            var builder = new Utf8StringCloningBuilder();
            builder.Append("Hello");
            builder.ToStringSequence();

            // Act & Assert
            var exception = Record.Exception(() => builder.Dispose());
            Assert.Null(exception);
        }

        /// <summary>
        /// Dispose - using でusing パターンが成立する場合
        /// </summary>
        [Fact]
        public void Dispose_UsingDeclaration_ReleasesBuilder()
        {
            // Arrange & Act
            Utf8StringSequence sequence;
            using (var builder = new Utf8StringCloningBuilder())
            {
                builder.Append("Hello");
                sequence = builder.ToStringSequence();
            }

            // Assert
            Assert.Equal("Hello", Encoding.UTF8.GetString(sequence.ToArray()));
        }

        #endregion


    }
}
