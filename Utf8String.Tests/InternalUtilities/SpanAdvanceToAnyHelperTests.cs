// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// <see cref="SpanAdvanceToAnyHelper"/> クラスの単体テスト。
    /// ターゲットのチャンク読み込み（128/256/512 ビット）と検索値のチャンク分割（ニブルテーブル）の
    /// 両経路について、正常系・否定系・境界値を網羅している。
    /// SIMD サポート構成の違いは <c>#if DEBUG</c> 下で <c>is256Supported</c> / <c>is512Supported</c> を書き換えて検証する。
    /// </summary>
    public class SpanAdvanceToAnyHelperTests
    {
        #region public static int GetWorkMemoryLength(in Span<byte> searchValues)

        /// <summary>
        /// GetWorkMemoryLength - 検索値が空の場合、アライメント用の 1 ベクトル分（64 バイト）を返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_EmptySearchValues_ReturnsAlignmentVectorOnly()
        {
            // Arrange
            Span<byte> searchValues = stackalloc byte[0];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(64, actual);
        }

        /// <summary>
        /// GetWorkMemoryLength - 検索値 1 個の場合、チャンク 1 つ分とアライメント用で 128 バイトを返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_SingleSearchValue_ReturnsOneChunkWithoutNibbleTables()
        {
            // Arrange
            byte[] searchValues = [(byte)'.'];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(128, actual);
        }

        /// <summary>
        /// GetWorkMemoryLength - 検索値 2 個（シャッフル閾値の直前）の場合、ニブルテーブルは確保されず 128 バイトを返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_TwoSearchValues_BelowShuffleThreshold_Returns128()
        {
            // Arrange
            byte[] searchValues = [(byte)'.', (byte)','];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(128, actual);
        }

        /// <summary>
        /// GetWorkMemoryLength - 検索値 3 個（シャッフル閾値）の場合、ニブルテーブルが追加され 160 バイトを返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_ThreeSearchValues_AtShuffleThreshold_Returns160()
        {
            // Arrange
            byte[] searchValues = [(byte)'.', (byte)',', (byte)'-'];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(160, actual);
        }

        /// <summary>
        /// GetWorkMemoryLength - 検索値 8 個（1 チャンクの上限）の場合、160 バイトを返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_EightSearchValues_UpperBoundOfSingleChunk_Returns160()
        {
            // Arrange
            byte[] searchValues = [.. "abcdefgh"u8.ToArray()];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(160, actual);
        }

        /// <summary>
        /// GetWorkMemoryLength - 検索値 9 個（2 チャンク目へ切り替わる境界）の場合、256 バイトを返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_NineSearchValues_CrossesIntoSecondChunk_Returns256()
        {
            // Arrange
            byte[] searchValues = new byte[9];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(256, actual);
        }

        /// <summary>
        /// GetWorkMemoryLength - 検索値 16 個（2 チャンクの上限）の場合、256 バイトを返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_SixteenSearchValues_UpperBoundOfTwoChunks_Returns256()
        {
            // Arrange
            byte[] searchValues = new byte[16];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(256, actual);
        }

        /// <summary>
        /// GetWorkMemoryLength - 検索値 17 個（3 チャンク目へ切り替わる境界）の場合、352 バイトを返す
        /// </summary>
        [Fact]
        public void GetWorkMemoryLength_SeventeenSearchValues_CrossesIntoThirdChunk_Returns352()
        {
            // Arrange
            byte[] searchValues = new byte[17];

            // Act
            int actual = SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues);

            // Assert
            Assert.Equal(352, actual);
        }

        #endregion

        #region public SpanAdvanceToAnyHelper(in ReadOnlySpan<byte> targetBytes, in ReadOnlySpan<byte> searchValues, in Span<byte> workMemory)

        /// <summary>
        /// コンストラクタ - 正常な引数を指定した場合、位置がターゲット先頭（Consumed=0）で初期化される
        /// </summary>
        [Fact]
        public void Constructor_ValidArguments_InitializesPositionAtTargetStart()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];

            // Act
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Assert
            Assert.Equal(5, helper.Length);
            Assert.Equal(5, helper.Remaining);
            Assert.Equal(0, helper.Consumed);
        }

        /// <summary>
        /// コンストラクタ - 空のターゲットを指定した場合、Length と Remaining が 0 で初期化される
        /// </summary>
        [Fact]
        public void Constructor_EmptyTarget_InitializesWithZeroLength()
        {
            // Arrange
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];

            // Act
            var helper = new SpanAdvanceToAnyHelper(ReadOnlySpan<byte>.Empty, searchValues, workMemory);

            // Assert
            Assert.Equal(0, helper.Length);
            Assert.Equal(0, helper.Remaining);
            Assert.Equal(0, helper.Consumed);
        }

        /// <summary>
        /// コンストラクタ - 作業メモリが空の場合、アライメント計算で先頭要素にアクセスできず IndexOutOfRangeException を投げる
        /// </summary>
        [Fact]
        public void Constructor_EmptyWorkMemory_ThrowsIndexOutOfRangeException()
        {
            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(CreateWithEmptyWorkMemory);
        }

        /// <summary>
        /// コンストラクタ - 必要長より大きい作業メモリを指定した場合も正常に初期化され、走査できる
        /// </summary>
        [Fact]
        public void Constructor_ExtraWorkMemory_InitializesAndScansCorrectly()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues) + 64];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// コンストラクタ - 検索値 17 個（3 チャンク）を指定した場合、必要長 352 バイトで例外なく初期化される
        /// </summary>
        [Fact]
        public void Constructor_SeventeenSearchValues_InitializesThreeChunks()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = new byte[17];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];

            // Act
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Assert
            Assert.Equal(5, helper.Length);
            Assert.Equal(0, helper.Consumed);
        }

        /// <summary>
        /// コンストラクタ - ターゲットが作業メモリより長くても、作業メモリは検索値のテーブル用であり影響しない
        /// </summary>
        [Fact]
        public void Constructor_TargetLongerThanWorkMemory_InitializesSuccessfully()
        {
            // Arrange
            byte[] target = new byte[256];
            Array.Fill(target, (byte)'x');
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];

            // Act
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Assert
            Assert.Equal(256, helper.Length);
            Assert.Equal(256, helper.Remaining);
        }

        #endregion

        #region public readonly int Length { get; }

        /// <summary>
        /// Length - 10 バイトのターゲットを指定した場合、10 を返す
        /// </summary>
        [Fact]
        public void Length_TenByteTarget_ReturnsTen()
        {
            // Arrange
            ReadOnlySpan<byte> target = "0123456789"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            int actual = helper.Length;

            // Assert
            Assert.Equal(10, actual);
        }

        /// <summary>
        /// Length - 空のターゲットの場合、0 を返す
        /// </summary>
        [Fact]
        public void Length_EmptyTarget_ReturnsZero()
        {
            // Arrange
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(ReadOnlySpan<byte>.Empty, searchValues, workMemory);

            // Act
            int actual = helper.Length;

            // Assert
            Assert.Equal(0, actual);
        }

        /// <summary>
        /// Length - 全一致を走査し尽くした後もターゲット長を示し続けて変化しない
        /// </summary>
        [Fact]
        public void Length_AfterExhaustingTarget_IsUnchanged()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b.c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            while (helper.TryAdvanceToAny(resultValues))
            {
            }

            // Assert
            Assert.Equal(5, helper.Length);
        }

        #endregion

        #region public readonly int Remaining { get; }

        /// <summary>
        /// Remaining - 初期状態では Length と同じ値を返す
        /// </summary>
        [Fact]
        public void Remaining_InitialState_EqualsLength()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            int actual = helper.Remaining;

            // Assert
            Assert.Equal(5, actual);
            Assert.Equal(helper.Length, actual);
        }

        /// <summary>
        /// Remaining - 一致位置まで進めた後、消費分だけ減少した値を返す
        /// </summary>
        [Fact]
        public void Remaining_AfterFirstMatch_DecreasedByConsumedBytes()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.Equal(4, helper.Remaining);
            Assert.Equal(helper.Length - helper.Consumed, helper.Remaining);
        }

        /// <summary>
        /// Remaining - 一致が無くターゲット末尾まで進んだ場合、0 を返す
        /// </summary>
        [Fact]
        public void Remaining_NoMatch_ReturnsZero()
        {
            // Arrange
            ReadOnlySpan<byte> target = "abcdef"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(found);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// Remaining - 空のターゲットの場合、0 を返す
        /// </summary>
        [Fact]
        public void Remaining_EmptyTarget_ReturnsZero()
        {
            // Arrange
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(ReadOnlySpan<byte>.Empty, searchValues, workMemory);

            // Act
            int actual = helper.Remaining;

            // Assert
            Assert.Equal(0, actual);
        }

        #endregion

        #region public readonly int Consumed { get; }

        /// <summary>
        /// Consumed - 初期状態では 0 を返す
        /// </summary>
        [Fact]
        public void Consumed_InitialState_ReturnsZero()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            int actual = helper.Consumed;

            // Assert
            Assert.Equal(0, actual);
        }

        /// <summary>
        /// Consumed - ターゲットの先頭バイトが一致した場合、0 のまま true が返る
        /// </summary>
        [Fact]
        public void Consumed_MatchAtFirstByte_ReturnsZero()
        {
            // Arrange
            ReadOnlySpan<byte> target = ".abc"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(0, helper.Consumed);
        }

        /// <summary>
        /// Consumed - 中間のバイトが一致した場合、その一致位置を返す
        /// </summary>
        [Fact]
        public void Consumed_MatchInMiddle_ReturnsMatchIndex()
        {
            // Arrange
            ReadOnlySpan<byte> target = "abc.def"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(3, helper.Consumed);
        }

        /// <summary>
        /// Consumed - ターゲット末尾のバイトが一致した場合、最終インデックスを返す
        /// </summary>
        [Fact]
        public void Consumed_MatchAtLastByte_ReturnsLastIndex()
        {
            // Arrange
            ReadOnlySpan<byte> target = "abc."u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(3, helper.Consumed);
        }

        /// <summary>
        /// Consumed - 一致が無い場合、Consumed がターゲット長まで進み false が返る
        /// </summary>
        [Fact]
        public void Consumed_NoMatch_ReturnsTargetLength()
        {
            // Arrange
            ReadOnlySpan<byte> target = "abcdef"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(found);
            Assert.Equal(6, helper.Consumed);
        }

        /// <summary>
        /// Consumed - 複数回 Advance した場合、一致位置が順に返し尽くされる
        /// </summary>
        [Fact]
        public void Consumed_AcrossSuccessiveAdvances_ReturnsMatchesInOrder()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b.c.d"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool first = helper.TryAdvanceToAny(resultValues);
            int firstConsumed = helper.Consumed;
            bool second = helper.TryAdvanceToAny(resultValues);
            int secondConsumed = helper.Consumed;
            bool third = helper.TryAdvanceToAny(resultValues);
            int thirdConsumed = helper.Consumed;
            bool fourth = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(first);
            Assert.Equal(1, firstConsumed);
            Assert.True(second);
            Assert.Equal(3, secondConsumed);
            Assert.True(third);
            Assert.Equal(5, thirdConsumed);
            Assert.False(fourth);
            Assert.Equal(7, helper.Consumed);
        }

        #endregion

        #region public readonly bool IsNext(in ReadOnlySpan<byte> value)

        /// <summary>
        /// IsNext - 現在位置のデータが指定バイト列で始まる場合、入力を消費せずに true を返す
        /// </summary>
        [Fact]
        public void IsNext_ValueMatchesRemainingStart_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext("a"u8);

            // Assert
            Assert.True(actual);
            Assert.Equal(0, helper.Consumed);
        }

        /// <summary>
        /// IsNext - 現在位置のデータが指定バイト列と一致しない場合、false を返す
        /// </summary>
        [Fact]
        public void IsNext_ValueDoesNotMatch_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext("."u8);

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsNext - 空のバイト列を指定した場合、常に true を返す
        /// </summary>
        [Fact]
        public void IsNext_EmptyValue_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext(ReadOnlySpan<byte>.Empty);

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsNext - 複数バイトのプレフィックスが一致する場合、true を返す
        /// </summary>
        [Fact]
        public void IsNext_MultiByteValueMatches_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext("a.b"u8);

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsNext - 指定バイト列が残りのデータとちょうど一致する場合、true を返す
        /// </summary>
        [Fact]
        public void IsNext_ValueExactlyEqualsRemaining_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext("a.b,c"u8);

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsNext - 指定バイト列が残りの長さより長い場合、false を返す
        /// </summary>
        [Fact]
        public void IsNext_ValueLongerThanRemaining_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext("a.b,c.d.e.f"u8);

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsNext - 空のターゲットで空のバイト列を指定した場合、true を返す
        /// </summary>
        [Fact]
        public void IsNext_EmptyTargetAndEmptyValue_ReturnsTrue()
        {
            // Arrange
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(ReadOnlySpan<byte>.Empty, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext(ReadOnlySpan<byte>.Empty);

            // Assert
            Assert.True(actual);
        }

        /// <summary>
        /// IsNext - 空のターゲットで空でないバイト列を指定した場合、false を返す
        /// </summary>
        [Fact]
        public void IsNext_EmptyTargetAndNonEmptyValue_ReturnsFalse()
        {
            // Arrange
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            var helper = new SpanAdvanceToAnyHelper(ReadOnlySpan<byte>.Empty, searchValues, workMemory);

            // Act
            bool actual = helper.IsNext("a"u8);

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsNext - TryAdvanceToAny で一致位置まで進んだ後、その位置のバイト列が一致すれば true を返す
        /// </summary>
        [Fact]
        public void IsNext_AfterTryAdvanceToAny_PeeksAtMatchedPosition_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            bool actual = helper.IsNext(".b,c"u8);

            // Assert
            Assert.Equal(1, helper.Consumed);
            Assert.True(actual);
        }

        /// <summary>
        /// IsNext - TryAdvanceToAny で一致位置まで進んだ後、その位置のデータと異なる場合は false を返す
        /// </summary>
        [Fact]
        public void IsNext_AfterTryAdvanceToAny_DifferentValue_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            bool actual = helper.IsNext("a"u8);

            // Assert
            Assert.False(actual);
        }

        /// <summary>
        /// IsNext - TryAdvanceToAny で一致位置まで進んだ後、複数回 IsNext を呼んでも入力を消費しない
        /// </summary>
        [Fact]
        public void IsNext_AfterTryAdvanceToAny_DoesNotConsumeInput()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.TryAdvanceToAny(resultValues);
            int consumedBefore = helper.Consumed;

            // Act
            bool first = helper.IsNext("."u8);
            bool second = helper.IsNext("."u8);
            int consumedAfter = helper.Consumed;

            // Assert
            Assert.True(first);
            Assert.True(second);
            Assert.Equal(consumedBefore, consumedAfter);
        }

        /// <summary>
        /// IsNext - TryAdvanceToAny を 2 回進めた後、2 番目の一致位置を先読みできる
        /// </summary>
        [Fact]
        public void IsNext_AfterTwoTryAdvanceToAny_PeeksAtSecondMatchedPosition_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.', (byte)','];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            helper.TryAdvanceToAny(resultValues);
            bool actual = helper.IsNext(",c"u8);

            // Assert
            Assert.Equal(3, helper.Consumed);
            Assert.True(actual);
        }

        /// <summary>
        /// IsNext - TryAdvanceToAny が false を返してターゲットを枯渇させた後、残りのデータは無いので常に false
        /// </summary>
        [Fact]
        public void IsNext_AfterTargetExhausted_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.TryAdvanceToAny(resultValues);

            // Act
            bool advanced = helper.TryAdvanceToAny(resultValues);
            bool atMatchedByte = helper.IsNext("."u8);
            bool afterMatchedByte = helper.IsNext("c"u8);

            // Assert
            Assert.False(advanced);
            Assert.Equal(0, helper.Remaining);
            Assert.False(atMatchedByte);
            Assert.False(afterMatchedByte);
        }

        /// <summary>
        /// IsNext - ターゲットを枯渇させた後も空のバイト列は残りのデータの先頭と一致するため true
        /// </summary>
        [Fact]
        public void IsNext_AfterTargetExhausted_EmptyValue_ReturnsTrue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            while (helper.TryAdvanceToAny(resultValues))
            {
            }

            // Act
            bool actual = helper.IsNext(default);

            // Assert
            Assert.Equal(0, helper.Remaining);
            Assert.True(actual);
        }

        /// <summary>
        /// IsNext - 検索値が一つも一致しないターゲットで TryAdvanceToAny が false を返した後、先頭バイトでも false
        /// </summary>
        [Fact]
        public void IsNext_AfterTargetExhaustedWithNoMatches_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> target = "abcdef"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool advanced = helper.TryAdvanceToAny(resultValues);
            bool actual = helper.IsNext("a"u8);

            // Assert
            Assert.False(advanced);
            Assert.Equal(6, helper.Consumed);
            Assert.False(actual);
        }

        /// <summary>
        /// IsNext - 64 バイトを超えるターゲットを最後まで走査して枯渇させた後、末尾の一致バイトでも false
        /// </summary>
        [Fact]
        public void IsNext_AfterTargetExhaustedForLongTarget_ReturnsFalse()
        {
            // Arrange
            byte[] target = new byte[65];
            target.AsSpan().Fill((byte)'x');
            target[64] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            bool advanced = helper.TryAdvanceToAny(resultValues);
            bool atMatchedByte = helper.IsNext("."u8);
            bool atLeadingByte = helper.IsNext("x"u8);

            // Assert
            Assert.False(advanced);
            Assert.Equal(65, helper.Consumed);
            Assert.False(atMatchedByte);
            Assert.False(atLeadingByte);
        }

        #if DEBUG
        /// <summary>
        /// IsNext - Vector128 のみの構成で TryAdvanceToAny が進んだ一致位置を先読みできる
        /// </summary>
        [Fact]
        public void IsNext_AfterTryAdvanceToAny_Vector128OnlyPath_PeeksAtMatchedPosition_ReturnsTrue()
        {
            // Arrange
            byte[] target = CreateTarget(40, (byte)'x', (byte)'.', 20);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            bool advanced = helper.TryAdvanceToAny(resultValues);
            bool atMatchedPosition = helper.IsNext(".xxx"u8);
            bool beforeMatchedPosition = helper.IsNext("x"u8);

            // Assert
            Assert.True(advanced);
            Assert.Equal(20, helper.Consumed);
            Assert.True(atMatchedPosition);
            Assert.False(beforeMatchedPosition);
        }
        #endif

        #endregion

        #region public bool TryAdvanceToAny(Span<byte> resultValues)

        /// <summary>
        /// TryAdvanceToAny - 単一の検索値が中間で一致した場合、その位置へ進み true と一致フラグを返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_SingleSearchValue_MatchInMiddle_ReturnsTrueAndFlag()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b.c"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - 単一の検索値がどこにも一致しない場合、false を返し Consumed が末尾まで進む
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_SingleSearchValue_NoMatch_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> target = "abcdef"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(found);
            Assert.Equal(6, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - 空のターゲットの場合、一致無しで false を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_EmptyTarget_ReturnsFalse()
        {
            // Arrange
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(ReadOnlySpan<byte>.Empty, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(found);
            Assert.Equal(0, helper.Consumed);
        }

        /// <summary>
        /// TryAdvanceToAny - 1 バイトのターゲットが一致する場合、Consumed=0 で true を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_SingleByteTargetMatching_ReturnsTrueAtZero()
        {
            // Arrange
            ReadOnlySpan<byte> target = "."u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(0, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 2 個（シャッフル無効）の場合、一致した検索値に対応するビットが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TwoSearchValues_SetsBitPerMatchedValue()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c"u8;
            byte[] searchValues = [(byte)'.', (byte)','];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool first = helper.TryAdvanceToAny(resultValues);
            int firstConsumed = helper.Consumed;
            byte dotFlags = resultValues[0];
            bool second = helper.TryAdvanceToAny(resultValues);
            int secondConsumed = helper.Consumed;
            byte commaFlags = resultValues[0];
            bool third = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(first);
            Assert.Equal(1, firstConsumed);
            Assert.Equal(0b01, dotFlags);
            Assert.True(second);
            Assert.Equal(3, secondConsumed);
            Assert.Equal(0b10, commaFlags);
            Assert.False(third);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 3 個（シャッフル有効の閾値）の場合、各検索値に対応するビットが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_ThreeSearchValues_AtShuffleThreshold_ReturnsPerValueFlags()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b,c-d"u8;
            byte[] searchValues = [.. ".,-"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            byte dotFlags = resultValues[0];
            helper.TryAdvanceToAny(resultValues);
            byte commaFlags = resultValues[0];
            helper.TryAdvanceToAny(resultValues);
            byte hyphenFlags = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.Equal(0b001, dotFlags);
            Assert.Equal(0b010, commaFlags);
            Assert.Equal(0b100, hyphenFlags);
            Assert.False(exhausted);
            Assert.Equal(7, helper.Consumed);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 8 個（1 チャンクの上限）の場合、8 ビットすべてを使ったフラグを返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_EightSearchValues_UpperBoundOfSingleChunk_ReturnsPerValueFlags()
        {
            // Arrange
            ReadOnlySpan<byte> target = "zazbzc"u8;
            byte[] searchValues = [.. "abcdefgh"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            byte aFlags = resultValues[0];
            helper.TryAdvanceToAny(resultValues);
            byte bFlags = resultValues[0];
            helper.TryAdvanceToAny(resultValues);
            byte cFlags = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.Equal(0b0000_0001, aFlags);
            Assert.Equal(0b0000_0010, bFlags);
            Assert.Equal(0b0000_0100, cFlags);
            Assert.False(exhausted);
        }

        /// <summary>
        /// TryAdvanceToAny - 重複した検索値を指定した場合、一致位置で重複分のビットがすべて立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_DuplicateSearchValues_SetsAllMatchingBits()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b"u8;
            byte[] searchValues = [(byte)'.', (byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, helper.Consumed);
            Assert.Equal(0b11, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値に byte.MinValue を指定した場合、0x00 の位置で一致する
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_ByteMinValue_MatchesZeroByte()
        {
            // Arrange
            byte[] target = [(byte)'a', byte.MinValue, (byte)'b'];
            byte[] searchValues = [byte.MinValue];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値に byte.MaxValue を指定した場合、0xFF の位置で一致する
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_ByteMaxValue_Matches255Byte()
        {
            // Arrange
            byte[] target = [(byte)'a', byte.MaxValue, (byte)'b'];
            byte[] searchValues = [byte.MaxValue];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - 全バイトが一致するターゲットの場合、先頭から順に全位置を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_AllBytesMatch_ReturnsEveryPositionInOrder()
        {
            // Arrange
            ReadOnlySpan<byte> target = "...."u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            int third = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            int fourth = helper.Consumed;
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.Equal(0, first);
            Assert.Equal(1, second);
            Assert.Equal(2, third);
            Assert.Equal(3, fourth);
            Assert.False(exhausted);
        }

        /// <summary>
        /// TryAdvanceToAny - 事前に埋めた resultValues は一致フラグで上書きされる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_PreFilledResultBuffer_OverwrittenWithMatchFlags()
        {
            // Arrange
            ReadOnlySpan<byte> target = "a.b"u8;
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            resultValues.Fill(0xFF);
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - resultValues がチャンク数より短い場合、フラグ書き込みで IndexOutOfRangeException を投げる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_ResultValuesShorterThanChunkCount_ThrowsIndexOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<IndexOutOfRangeException>(AdvanceWithTooShortResultBuffer);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 15（Vector128 の 1 チャンク内）で末尾が一致する場合、true を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength15_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = new byte[15];
            target.AsSpan().Fill((byte)'x');
            target[14] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(14, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 16（Vector128 のチャンク境界）で末尾が一致する場合、true を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength16_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = new byte[16];
            target.AsSpan().Fill((byte)'x');
            target[15] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(15, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 17（Vector256 経路の入口）で末尾が一致する場合、true を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength17_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = new byte[17];
            target.AsSpan().Fill((byte)'x');
            target[16] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(16, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 32（Vector256 のチャンク境界）で末尾が一致する場合、true を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength32_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = new byte[32];
            target.AsSpan().Fill((byte)'x');
            target[31] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(31, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 33（Vector512 経路の入口）で末尾が一致する場合、true を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength33_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = new byte[33];
            target.AsSpan().Fill((byte)'x');
            target[32] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(32, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 64（Vector512 のチャンク境界）で末尾が一致する場合、true を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength64_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = new byte[64];
            target.AsSpan().Fill((byte)'x');
            target[63] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(63, helper.Consumed);
            Assert.Equal(1, resultValues[0]);
        }

        // --- ターゲットが 1 チャンク（64 バイト）を超える場合 ---

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 65 で 2 チャンク目の先頭（index 64）が一致した場合、
        /// チャンク先頭ではなくターゲット上の絶対位置を Consumed に返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength65_MatchInSecondChunk_ReturnsAbsolutePosition()
        {
            // Arrange
            byte[] target = new byte[65];
            target.AsSpan().Fill((byte)'x');
            target[64] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, resultValues[0]);
            Assert.Equal(64, helper.Consumed);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 100 で最終バイト（index 99）が一致した場合、
        /// 2 回目のチャンク読み込みでの絶対位置を Consumed に返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength100_MatchAtLastIndex_ReturnsAbsolutePosition()
        {
            // Arrange
            byte[] target = new byte[100];
            target.AsSpan().Fill((byte)'x');
            target[99] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(99, helper.Consumed);
            Assert.Equal(1, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - ターゲット長 129 でチャンク読み込みを 3 回またいで一致した場合、
        /// 一致位置が昇順に返り、最後は false となる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength129_MatchesAcrossChunkLoads_ReturnsAscendingPositions()
        {
            // Arrange
            byte[] target = new byte[129];
            target.AsSpan().Fill((byte)'x');
            target[0] = (byte)'.';
            target[64] = (byte)'.';
            target[128] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            bool secondFound = helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            bool thirdFound = helper.TryAdvanceToAny(resultValues);
            int third = helper.Consumed;
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(0, first);
            Assert.True(secondFound);
            Assert.Equal(64, second);
            Assert.True(thirdFound);
            Assert.Equal(128, third);
            Assert.False(exhausted);
            Assert.Equal(129, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - 1 チャンクを超えるターゲットに一致が無い場合、
        /// false を返し Consumed がターゲット末尾まで進む
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength200_NoMatch_ReturnsFalseAndConsumesAll()
        {
            // Arrange
            byte[] target = new byte[200];
            target.AsSpan().Fill((byte)'x');
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(found);
            Assert.Equal(200, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - 1 チャンクを超えるターゲットに複数一致がある場合、
        /// 各チャンクの絶対位置が順に返り、最後は false となる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength130_MatchesInMultipleChunks_ReturnsAscendingPositions()
        {
            // Arrange
            byte[] target = new byte[130];
            target.AsSpan().Fill((byte)'x');
            target[10] = (byte)'.';
            target[70] = (byte)'.';
            target[120] = (byte)'.';
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            int third = helper.Consumed;
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.Equal(10, first);
            Assert.Equal(70, second);
            Assert.Equal(120, third);
            Assert.False(exhausted);
            Assert.Equal(130, helper.Consumed);
        }

        /// <summary>
        /// TryAdvanceToAny - 1 チャンクを超えるターゲットで複数の検索値に一致した場合、
        /// 各一致位置に該当する検索値のビットだけが resultValues[0] に立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_TargetLength130_MultipleSearchValuesAcrossChunks_ReturnsFlagsPerMatch()
        {
            // Arrange
            byte[] target = new byte[130];
            target.AsSpan().Fill((byte)'x');
            target[5] = (byte)'.';
            target[80] = (byte)',';
            target[125] = (byte)'-';
            byte[] searchValues = [.. ".,-"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            byte firstFlags = resultValues[0];
            int first = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            byte secondFlags = resultValues[0];
            int second = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            byte thirdFlags = resultValues[0];
            int third = helper.Consumed;

            // Assert
            Assert.Equal(0b001, firstFlags);
            Assert.Equal(5, first);
            Assert.Equal(0b010, secondFlags);
            Assert.Equal(80, second);
            Assert.Equal(0b100, thirdFlags);
            Assert.Equal(125, third);
        }

        // --- 検索値が複数チャンクにわたる場合 ---

        /// <summary>
        /// TryAdvanceToAny - 検索値 9 個（チャンク数 2）で 1 チャンク目の値が一致した場合、
        /// 1 チャンク目のビットだけが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_NineSearchValues_MatchInFirstChunk_SetsOnlyFirstChunkFlag()
        {
            // Arrange
            ReadOnlySpan<byte> target = "zaz"u8;
            byte[] searchValues = [.. "abcdefgh1"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(found);
            Assert.Equal(1, helper.Consumed);
            Assert.Equal(0b1, resultValues[0]);
            Assert.Equal(0, resultValues[1]);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 9 個（チャンク数 2）で 2 チャンク目の値が一致した場合、
        /// 2 チャンク目のビットだけが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_NineSearchValues_MatchInSecondChunk_SetsOnlySecondChunkFlag()
        {
            // Arrange
            ReadOnlySpan<byte> target = "za1"u8;
            byte[] searchValues = [.. "abcdefgh1"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            byte firstFlags0 = resultValues[0];
            byte firstFlags1 = resultValues[1];
            bool secondFound = helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            byte secondFlags0 = resultValues[0];
            byte secondFlags1 = resultValues[1];

            // Assert
            Assert.Equal(0b1, firstFlags0);
            Assert.Equal(0, firstFlags1);
            Assert.True(secondFound);
            Assert.Equal(2, second);
            Assert.Equal(0, secondFlags0);
            Assert.Equal(0b1, secondFlags1);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 9 個（チャンク数 2）で検索値が 2 チャンク目だけの場合、
        /// 検索値ではないニブル近傍のバイトは誤検出しない
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_NineSearchValues_SecondChunkOnlyValues_DoNotMatchOtherBytes()
        {
            // Arrange
            ReadOnlySpan<byte> target = "zqz"u8;
            byte[] searchValues = [.. "12345678z"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            byte firstFlags1 = resultValues[1];
            bool secondFound = helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            bool thirdFound = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(0, first);
            Assert.Equal(0, firstFlags0);
            Assert.Equal(0b1, firstFlags1);
            Assert.True(secondFound);
            Assert.Equal(2, second);
            Assert.False(thirdFound);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 9 個（チャンク数 2）で一致が無い場合、false を返し全体を消費する
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_NineSearchValues_NoMatch_ReturnsFalse()
        {
            // Arrange
            ReadOnlySpan<byte> target = "xyz"u8;
            byte[] searchValues = [.. "abcdefgh1"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            bool found = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(found);
            Assert.Equal(3, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 16 個（チャンク数 2）で 1 チャンク目の値に連続一致した場合、
        /// 毎回 1 チャンク目のビットだけが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_SixteenSearchValues_MatchesInFirstChunk_SetsOnlyFirstChunkFlag()
        {
            // Arrange
            ReadOnlySpan<byte> target = "zazbz"u8;
            byte[] searchValues = [.. "abcdefghABCDEFGH"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            byte firstFlags0 = resultValues[0];
            byte firstFlags1 = resultValues[1];
            helper.TryAdvanceToAny(resultValues);
            byte secondFlags0 = resultValues[0];
            byte secondFlags1 = resultValues[1];

            // Assert
            Assert.Equal(0b1, firstFlags0);
            Assert.Equal(0, firstFlags1);
            Assert.Equal(0b10, secondFlags0);
            Assert.Equal(0, secondFlags1);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 16 個（チャンク数 2）で 1・2 チャンク目の値に一致した場合、
        /// それぞれのチャンクのビットだけが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_SixteenSearchValues_MatchesInBothChunks_SetsOwningChunkFlag()
        {
            // Arrange
            ReadOnlySpan<byte> target = "zAzB"u8;
            byte[] searchValues = [.. "abcdefghABCDEFGH"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            byte firstFlags0 = resultValues[0];
            byte firstFlags1 = resultValues[1];
            int first = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            byte secondFlags0 = resultValues[0];
            byte secondFlags1 = resultValues[1];
            int second = helper.Consumed;

            // Assert
            Assert.Equal(1, first);
            Assert.Equal(0, firstFlags0);
            Assert.Equal(0b1, firstFlags1);
            Assert.Equal(3, second);
            Assert.Equal(0, secondFlags0);
            Assert.Equal(0b10, secondFlags1);
        }

        /// <summary>
        /// TryAdvanceToAny - 検索値 17 個（チャンク数 3）で各チャンクの値に一致した場合、
        /// 一致したチャンクのビットだけが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_SeventeenSearchValues_ThreeChunks_SetsOwningChunkFlag()
        {
            // Arrange
            ReadOnlySpan<byte> target = "zA1"u8;
            byte[] searchValues = [.. "abcdefghABCDEFGH1"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);

            // Act
            helper.TryAdvanceToAny(resultValues);
            byte firstFlags0 = resultValues[0];
            byte firstFlags1 = resultValues[1];
            byte firstFlags2 = resultValues[2];
            int first = helper.Consumed;
            helper.TryAdvanceToAny(resultValues);
            byte secondFlags0 = resultValues[0];
            byte secondFlags1 = resultValues[1];
            byte secondFlags2 = resultValues[2];
            int second = helper.Consumed;
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.Equal(1, first);
            Assert.Equal(0, firstFlags0);
            Assert.Equal(0b1, firstFlags1);
            Assert.Equal(0, firstFlags2);
            Assert.Equal(2, second);
            Assert.Equal(0, secondFlags0);
            Assert.Equal(0, secondFlags1);
            Assert.Equal(0b1, secondFlags2);
            Assert.False(exhausted);
        }

        #if DEBUG
        // ------------------------------------------------------------------
        // SIMD ハードウェア非対応時のフォールバック経路。
        // is256Supported / is512Supported は DEBUG ビルドでのみ書き込み可能。
        // ------------------------------------------------------------------

        /// <summary>
        /// TryAdvanceToAny - Vector512 非対応・Vector256 対応の構成で、長いターゲット中間の一致位置を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector256OnlyPath_MatchInMiddleOfLongTarget_ReturnsAbsolutePosition()
        {
            // Arrange
            byte[] target = CreateTarget(40, (byte)'x', (byte)'.', 20);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = true;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(20, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(40, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector512 非対応・Vector256 対応の構成で、17 バイトのターゲット末尾の一致を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector256OnlyPath_TargetLength17_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = CreateTarget(17, (byte)'x', (byte)'.', 16);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = true;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(16, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(17, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector512 非対応・Vector256 対応の構成で、Vector128 へ切り替わった後の 33 バイト目の一致を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector256OnlyPath_TargetLength33_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = CreateTarget(33, (byte)'x', (byte)'.', 32);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = true;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(32, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(33, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector512 非対応・Vector256 対応の構成で、一致がなければ false を返し末尾まで消費する
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector256OnlyPath_NoMatch_ReturnsFalseAndConsumesAll()
        {
            // Arrange
            byte[] target = CreateTarget(40, (byte)'x', (byte)'x');
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = true;

            // Act
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(exhausted);
            Assert.Equal(40, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
            Assert.Equal(40, helper.Length);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector512 非対応・Vector256 対応の構成で、チャンク境界をまたぐ複数の一致を昇順で返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector256OnlyPath_MatchesAcrossChunkBoundary_ReturnsAscendingPositions()
        {
            // Arrange
            byte[] target = CreateTarget(100, (byte)'x', (byte)'.', 5, 31, 32, 70, 99);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = true;

            // Act
            var positions = new List<int>();
            while (helper.TryAdvanceToAny(resultValues))
            {
                positions.Add(helper.Consumed);
            }

            // Assert
            Assert.Equal([5, 31, 32, 70, 99], positions);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector512 非対応・Vector256 対応の構成で、複数の検索値のうち一致したものだけのフラグを立てる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector256OnlyPath_TwoSearchValues_SetsBitPerMatchedValue()
        {
            // Arrange
            byte[] target = CreateTarget(20, (byte)'x', (byte)'.', 1);
            target[3] = (byte)',';
            byte[] searchValues = [(byte)'.', (byte)','];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = true;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool secondFound = helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            byte secondFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(1, first);
            Assert.Equal(0b01, firstFlags0);
            Assert.True(secondFound);
            Assert.Equal(3, second);
            Assert.Equal(0b10, secondFlags0);
            Assert.False(exhausted);
            Assert.Equal(20, helper.Consumed);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector512 非対応・Vector256 対応の構成で、2 チャンク目の検索値に一致すると 2 チャンク目だけのフラグが立つ
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector256OnlyPath_NineSearchValues_MatchInSecondChunk_SetsOnlySecondChunkFlag()
        {
            // Arrange
            byte[] target = CreateTarget(20, (byte)'x', (byte)'Z', 10);
            byte[] searchValues = [.. "abcdefghZ"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = true;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            byte firstFlags1 = resultValues[1];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(10, first);
            Assert.Equal(0, firstFlags0);
            Assert.Equal(0b1, firstFlags1);
            Assert.False(exhausted);
            Assert.Equal(20, helper.Consumed);
        }

        // ------------------------------------------------------------------
        // Vector256 / Vector512 のどちらも非対応 = Vector128 のみの構成
        // ------------------------------------------------------------------

        /// <summary>
        /// TryAdvanceToAny - Vector128 のみの構成で、長いターゲット中間の一致位置を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector128OnlyPath_MatchInMiddleOfLongTarget_ReturnsAbsolutePosition()
        {
            // Arrange
            byte[] target = CreateTarget(40, (byte)'x', (byte)'.', 20);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(20, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(40, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector128 のみの構成で、17 バイトのターゲット末尾の一致を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector128OnlyPath_TargetLength17_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = CreateTarget(17, (byte)'x', (byte)'.', 16);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(16, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(17, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector128 のみの構成で、65 バイトのターゲット末尾の一致を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector128OnlyPath_TargetLength65_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = CreateTarget(65, (byte)'x', (byte)'.', 64);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(64, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(65, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector128 のみの構成で、一致がなければ false を返し末尾まで消費する
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector128OnlyPath_NoMatch_ReturnsFalseAndConsumesAll()
        {
            // Arrange
            byte[] target = CreateTarget(40, (byte)'x', (byte)'x');
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.False(exhausted);
            Assert.Equal(40, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
            Assert.Equal(40, helper.Length);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector128 のみの構成で、チャンク境界をまたぐ複数の一致を昇順で返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector128OnlyPath_MatchesAcrossChunkBoundary_ReturnsAscendingPositions()
        {
            // Arrange
            byte[] target = CreateTarget(100, (byte)'x', (byte)'.', 15, 16, 31, 64, 99);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            var positions = new List<int>();
            while (helper.TryAdvanceToAny(resultValues))
            {
                positions.Add(helper.Consumed);
            }

            // Assert
            Assert.Equal([15, 16, 31, 64, 99], positions);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector128 のみの構成で、複数の検索値のうち一致したものだけのフラグを立てる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector128OnlyPath_TwoSearchValues_SetsBitPerMatchedValue()
        {
            // Arrange
            byte[] target = CreateTarget(40, (byte)'x', (byte)'.', 1);
            target[3] = (byte)',';
            byte[] searchValues = [(byte)'.', (byte)','];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool secondFound = helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            byte secondFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(1, first);
            Assert.Equal(0b01, firstFlags0);
            Assert.True(secondFound);
            Assert.Equal(3, second);
            Assert.Equal(0b10, secondFlags0);
            Assert.False(exhausted);
            Assert.Equal(40, helper.Consumed);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector128 のみの構成で、3 チャンク分の検索値のうち各チャンクのフラグだけを正しく立てる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector128OnlyPath_SeventeenSearchValues_ThreeChunks_SetsOwningChunkFlag()
        {
            // Arrange
            byte[] target = CreateTarget(20, (byte)'x', (byte)'a', 1);
            target[3] = (byte)'B';
            target[5] = (byte)'1';
            byte[] searchValues = [.. "abcdefghABCDEFGH1"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = false;
            helper.is256Supported = false;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            byte firstFlags1 = resultValues[1];
            byte firstFlags2 = resultValues[2];
            bool secondFound = helper.TryAdvanceToAny(resultValues);
            int second = helper.Consumed;
            byte secondFlags0 = resultValues[0];
            byte secondFlags1 = resultValues[1];
            byte secondFlags2 = resultValues[2];
            bool thirdFound = helper.TryAdvanceToAny(resultValues);
            int third = helper.Consumed;
            byte thirdFlags0 = resultValues[0];
            byte thirdFlags1 = resultValues[1];
            byte thirdFlags2 = resultValues[2];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(1, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.Equal(0, firstFlags1);
            Assert.Equal(0, firstFlags2);
            Assert.True(secondFound);
            Assert.Equal(3, second);
            Assert.Equal(0, secondFlags0);
            Assert.Equal(0b10, secondFlags1);
            Assert.Equal(0, secondFlags2);
            Assert.True(thirdFound);
            Assert.Equal(5, third);
            Assert.Equal(0, thirdFlags0);
            Assert.Equal(0, thirdFlags1);
            Assert.Equal(0b1, thirdFlags2);
            Assert.False(exhausted);
            Assert.Equal(20, helper.Consumed);
        }

        // ------------------------------------------------------------------
        // Vector512 は対応だが Vector256 は非対応 = Vector256 経路を飛ばす構成
        // ------------------------------------------------------------------

        /// <summary>
        /// TryAdvanceToAny - Vector512 対応・Vector256 非対応の構成では 32 バイト以下が Vector128 で処理される
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector512WithoutVector256_TargetLength32_FallsBackToVector128_ReturnsTrue()
        {
            // Arrange
            byte[] target = CreateTarget(32, (byte)'x', (byte)'.', 31);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = true;
            helper.is256Supported = false;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(31, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(32, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - Vector512 対応・Vector256 非対応の構成で、33 バイト以上のターゲット末尾の一致を返す
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_Vector512WithoutVector256_TargetLength33_MatchAtLastIndex_ReturnsTrue()
        {
            // Arrange
            byte[] target = CreateTarget(33, (byte)'x', (byte)'.', 32);
            byte[] searchValues = [(byte)'.'];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[4];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is512Supported = true;
            helper.is256Supported = false;

            // Act
            bool firstFound = helper.TryAdvanceToAny(resultValues);
            int first = helper.Consumed;
            byte firstFlags0 = resultValues[0];
            bool exhausted = helper.TryAdvanceToAny(resultValues);

            // Assert
            Assert.True(firstFound);
            Assert.Equal(32, first);
            Assert.Equal(0b1, firstFlags0);
            Assert.False(exhausted);
            Assert.Equal(33, helper.Consumed);
            Assert.Equal(0, helper.Remaining);
        }

        /// <summary>
        /// TryAdvanceToAny - どの SIMD サポート構成でも一致位置と検索値フラグが同一になる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_AllSimdSupportCombinations_ReturnIdenticalMatches()
        {
            // Arrange
            byte[] target = CreateTarget(100, (byte)'x', (byte)'.', 5, 15, 16, 31, 32, 33, 63, 64, 99);
            target[17] = (byte)',';
            target[70] = (byte)',';
            byte[] searchValues = [(byte)'.', (byte)','];
            (int Consumed, byte Flags0, byte Flags1)[] expected =
            [
                (5, 0b01, 0), (15, 0b01, 0), (16, 0b01, 0), (17, 0b10, 0), (31, 0b01, 0), (32, 0b01, 0),
                (33, 0b01, 0), (63, 0b01, 0), (64, 0b01, 0), (70, 0b10, 0), (99, 0b01, 0),
            ];

            // Act
            List<(int Consumed, byte Flags0, byte Flags1)> all = AdvanceToEnd(target, searchValues, true, true);
            List<(int Consumed, byte Flags0, byte Flags1)> vector256Only = AdvanceToEnd(target, searchValues, true, false);
            List<(int Consumed, byte Flags0, byte Flags1)> vector128Only = AdvanceToEnd(target, searchValues, false, false);
            List<(int Consumed, byte Flags0, byte Flags1)> vector512Without256 = AdvanceToEnd(target, searchValues, false, true);

            // Assert
            Assert.Equal(expected, all);
            Assert.Equal(expected, vector256Only);
            Assert.Equal(expected, vector128Only);
            Assert.Equal(expected, vector512Without256);
        }

        /// <summary>
        /// TryAdvanceToAny - 2 チャンク分の検索値を使う場合も、どの SIMD サポート構成でも一致位置とフラグが同一になる
        /// </summary>
        [Fact]
        public void TryAdvanceToAny_AllSimdSupportCombinations_WithTwoSearchValueChunks_ReturnIdenticalMatches()
        {
            // Arrange
            byte[] target = CreateTarget(100, (byte)'x', (byte)'a', 4, 33, 99);
            target[16] = (byte)'Z';
            target[64] = (byte)'Z';
            byte[] searchValues = [.. "abcdefghZ"u8.ToArray()];
            (int Consumed, byte Flags0, byte Flags1)[] expected =
            [
                (4, 0b1, 0), (16, 0, 0b1), (33, 0b1, 0), (64, 0, 0b1), (99, 0b1, 0),
            ];

            // Act
            List<(int Consumed, byte Flags0, byte Flags1)> all = AdvanceToEnd(target, searchValues, true, true);
            List<(int Consumed, byte Flags0, byte Flags1)> vector256Only = AdvanceToEnd(target, searchValues, true, false);
            List<(int Consumed, byte Flags0, byte Flags1)> vector128Only = AdvanceToEnd(target, searchValues, false, false);
            List<(int Consumed, byte Flags0, byte Flags1)> vector512Without256 = AdvanceToEnd(target, searchValues, false, true);

            // Assert
            Assert.Equal(expected, all);
            Assert.Equal(expected, vector256Only);
            Assert.Equal(expected, vector128Only);
            Assert.Equal(expected, vector512Without256);
        }
        #endif

        #endregion

        /// <summary>
        /// チャンク数より短い resultValues を渡すと IndexOutOfRangeException になることを確認するためのヘルパー。
        /// </summary>
        private static object AdvanceWithTooShortResultBuffer()
        {
            ReadOnlySpan<byte> target = "zAzBz"u8;
            byte[] searchValues = [.. "abcdefghABCDEFGH"u8.ToArray()];
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[1];

            return new SpanAdvanceToAnyHelper(target, searchValues, workMemory).TryAdvanceToAny(resultValues);
        }

        /// <summary>
        /// 空の作業メモリを渡すと IndexOutOfRangeException になることを確認するためのヘルパー。
        /// </summary>
        private static object CreateWithEmptyWorkMemory()
        {
            Span<byte> workMemory = stackalloc byte[0];

            return new SpanAdvanceToAnyHelper("a.b,c"u8, [(byte)'.'], workMemory).Length;
        }

        /// <summary>
        /// length バイトを fill で埋め、indexes の位置だけ marker に置き換えたターゲットを作るヘルパー。
        /// </summary>
        private static byte[] CreateTarget(int length, byte fill, byte marker, params int[] indexes)
        {
            var target = new byte[length];
            target.AsSpan().Fill(fill);
            foreach (int index in indexes)
            {
                target[index] = marker;
            }

            return target;
        }

        #if DEBUG
        /// <summary>
        /// 指定した SIMD サポート設定でターゲットを最後まで進み、一致した位置ごとの (Consumed, Flags0, Flags1) の列を返すヘルパー。
        /// Flags0 と Flags1 は resultValues の先頭 2 バイト（検索値のチャンク 0 個目と 1 個目のフラグ）で、呼び出しごとにクリアしてから取得している。
        /// </summary>
        private static List<(int Consumed, byte Flags0, byte Flags1)> AdvanceToEnd(
            ReadOnlySpan<byte> target,
            byte[] searchValues,
            bool is256Supported,
            bool is512Supported)
        {
            var matches = new List<(int Consumed, byte Flags0, byte Flags1)>();
            Span<byte> workMemory = stackalloc byte[SpanAdvanceToAnyHelper.GetWorkMemoryLength(searchValues)];
            Span<byte> resultValues = stackalloc byte[Math.Max(2, searchValues.Length)];
            var helper = new SpanAdvanceToAnyHelper(target, searchValues, workMemory);
            helper.is256Supported = is256Supported;
            helper.is512Supported = is512Supported;

            while (true)
            {
                resultValues.Clear();
                if (!helper.TryAdvanceToAny(resultValues))
                {
                    break;
                }

                matches.Add((helper.Consumed, resultValues[0], resultValues[1]));
            }

            return matches;
        }
        #endif
    }
}
