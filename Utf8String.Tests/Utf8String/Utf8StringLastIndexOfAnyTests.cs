// Copyright (c) 2026 Qwen (AI)

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Unit tests for the <c>YuuSaku.Text.Utf8String.LastIndexOfAny</c> overloads that take <see cref="Utf8SearchValues"/>,
    /// namely <c>LastIndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> and
    /// <c>LastIndexOfAny(in Utf8StringSequence, Utf8SearchValues, out int)</c>.
    /// Each method returns the byte offset at which a search value matches completely for the last time inside the source,
    /// together with the index of the matched search value inside the <see cref="Utf8SearchValues"/> set, or -1 when nothing
    /// matches.<br/>
    /// <c>YuuSaku.Text.Utf8String.LastIndexOfAny</c> のうち <see cref="Utf8SearchValues"/> を受け取る
    /// <c>LastIndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> と
    /// <c>LastIndexOfAny(in Utf8StringSequence, Utf8SearchValues, out int)</c> の単体テスト。
    /// いずれのメソッドも検索値が完全に一致した最後のバイト位置と集合内の一致した検索値のインデックスを返し、
    /// 一致しない場合は -1 を返す。
    /// </summary>
    /// <remarks>
    /// Both overloads always delegate to <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper"/>, which matches the
    /// last byte of every search value with SIMD and verifies the whole value only on a hit. The 64 byte
    /// <c>LastIndexOfAnyVector512</c> path, the 32 byte <c>LastIndexOfAnyVector256</c> path and the 16 byte
    /// <c>LastIndexOfAnyVector128</c> path are selected from the hardware capability flags, so the chunk boundaries to
    /// verify are the 64th and 128th byte with <c>is512Supported</c>, the 32nd and 64th byte with <c>is256Supported</c>,
    /// and the 16th and 32nd byte when neither is set.<br/>
    /// 両メソッドとも <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper"/> に処理を委譲する。ヘルパーは各検索値の
    /// 末尾バイトを SIMD で照合し、ヒットした位置でのみ検索値全体を検証する。64 バイト単位の
    /// <c>LastIndexOfAnyVector512</c> 経路、32 バイト単位の <c>LastIndexOfAnyVector256</c> 経路、16 バイト単位の
    /// <c>LastIndexOfAnyVector128</c> 経路はハードウェアのサポート状況で選ばれるため、確認するチャンク境界は
    /// <c>is512Supported</c> で 64 と 128 バイト目、<c>is256Supported</c> で 32 と 64 バイト目、どちらも <c>false</c> で
    /// 16 と 32 バイト目。
    /// <para/>
    /// <c>is256Supported</c> / <c>is512Supported</c> are writable <c>static</c> fields only in a DEBUG build, so the tests
    /// that force a specific path are wrapped in <c>#if DEBUG</c>. Because the fields are static, every mutation is
    /// restored in a <c>finally</c> block and the whole class is placed in a non-parallelized collection so that no other
    /// test observes a temporary value.<br/>
    /// <c>is256Supported</c> / <c>is512Supported</c> は DEBUG ビルドでのみ書き込み可能な静的フィールドなので、経路を強制する
    /// テストは <c>#if DEBUG</c> で囲んでいる。静的フィールドであるため変更は必ず <c>finally</c> で復元し、クラス全体を
    /// 並列実行しないコレクションに配置して、他のテストが一時的な値を観測しないようにしている。
    /// <para/>
    /// Both overloads are <c>internal</c> and no public extension method routes to them, so they are exercised through the
    /// <c>InternalsVisibleTo</c> relationship between the Utf8String assembly and this test assembly, which is the same
    /// approach the sibling <c>Utf8StringIndexOfAnyTests</c> uses.<br/>
    /// 両メソッドは <c>internal</c> であり公開の拡張メソッドから呼ばれないため、Utf8String アセンブリと本テスト アセンブリ間の
    /// <c>InternalsVisibleTo</c> 設定を通じて直接呼び出している。これは兄弟クラスの <c>Utf8StringIndexOfAnyTests</c> と同じ方針。
    /// </remarks>
    [Collection(Utf8StringLastIndexOfAnyTestsCollection.Name)]
    public class Utf8StringLastIndexOfAnyTests
    {
        /// <summary>The byte used to fill the source so that no search value matches it. / 検索値が一致しない、ソースを埋めるバイト。</summary>
        private const byte FillByte = (byte)'x';

        /// <summary>The segment length used when a source is split into many segments. / ソースを多数のセグメントへ分割するときのセグメント長。</summary>
        private const int SmallSegmentLength = 7;

        #region internal static int LastIndexOfAny(Utf8StringSpan source, Utf8SearchValues searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 検索値がソースの先頭にしか無い場合、位置 0 と一致した検索値のインデックス 0 を返す。<br/>
        /// Returns offset 0 and match index 0 when the only occurrence of the search value is at the start of the source.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SingleSearchValueAtStart_ReturnsZeroAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 0);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値がソースの末尾にある場合、その開始位置とインデックス 0 を返す。<br/>
        /// Returns the start offset and match index 0 when the search value sits at the very end of the source.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SingleSearchValueAtEnd_ReturnsStartOffsetAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 30);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(30, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 同じ検索値が複数回現れる場合、最初の一致ではなく最後の一致の位置を返す。<br/>
        /// Returns the position of the last occurrence instead of the first one when the same search value appears twice.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SameSearchValueOccursTwice_ReturnsLastOccurrence()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(64);
            var span = new Utf8StringSpan(source);
            PlaceMarker(source, "Qz", 5);
            PlaceMarker(source, "Qz", 40);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(40, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 2 つの検索値のうち 1 番目が後に一致する場合、その位置とインデックス 0 を返す。<br/>
        /// Returns the offset and match index 0 when the first search value is the one that matches last.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_TwoSearchValuesLastMatchIsFirstValue_ReturnsIndexAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(64);
            var span = new Utf8StringSpan(source);
            PlaceMarker(source, "Zq", 10);
            PlaceMarker(source, "Qz", 30);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(30, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 2 つの検索値のうち 2 番目が後に一致する場合、その位置とインデックス 1 を返す。<br/>
        /// Returns the offset and match index 1 when the second search value is the one that matches last.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_TwoSearchValuesLastMatchIsSecondValue_ReturnsIndexAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(64);
            var span = new Utf8StringSpan(source);
            PlaceMarker(source, "Qz", 10);
            PlaceMarker(source, "Zq", 30);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(30, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - マルチバイトの UTF-8 検索値が一致する場合、文字ではなくバイト単位の開始位置を返す。<br/>
        /// Returns a byte based (not character based) start offset when a multi-byte UTF-8 search value matches.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_MultiByteUtf8SearchValue_ReturnsByteOffset()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "日本", 8);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("日本");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(8, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイトの絵文字を 2 つ検索する場合、最後に現れる絵文字のバイト位置とインデックスを返す。<br/>
        /// Returns the byte offset and match index of the last occurring emoji when four byte emojis are searched for.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_TwoEmojiSearchValues_ReturnsLastEmojiOffset()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("😀😁😂😃");
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("😃", "😂");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(12, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 末尾バイトが同じ 2 つの検索値のうち、実際に完全に一致した方だけを最後の一致として返す。<br/>
        /// Returns only the fully matching value as the last match when two search values share their last byte.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SearchValuesSharingLastByte_ReturnsFullyMatchingValue()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(16);
            var span = new Utf8StringSpan(source);
            PlaceMarker(source, "ab", 2);
            PlaceMarker(source, "cb", 6);
            Utf8SearchValues searchValues = CreateSearchValues("ab", "cb");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(6, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 3 つでシャッフル経路が有効でも、すべて 1 バイトなら最後に一致した値を返す。<br/>
        /// Returns the last matching value even though three search values enable the shuffle path, because every value is one byte.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ThreeSingleByteSearchValues_ReturnsLastMatch()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(48, "k", 20);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "z", "k");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(20, index);
            Assert.Equal(2, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 17 個の 1 バイト検索値のうち最後に一致した値の位置とインデックスを返す。<br/>
        /// Returns the offset and match index of the value that matches last out of 17 single byte search values.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SeventeenSingleByteSearchValues_ReturnsLastMatch()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(140, "j", 100);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "a", "s", "d", "f", "g", "h", "j");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(100, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値がソース全体と完全に一致する場合、位置 0 を返す。<br/>
        /// Returns offset 0 when the search value matches the whole source.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueEqualsWholeSource_ReturnsZero()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("Qz");
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が重なり合って連続して現れる場合、最後に完全に一致する開始位置を返す。<br/>
        /// Returns the start offset of the last complete match when overlapping occurrences of the search value repeat.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_OverlappingOccurrences_ReturnsLastCompleteStartIndex()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("aaaaaaaa");
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("aa");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(6, index);
            Assert.Equal(0, matchIndex);
        }

        // ------------------------------------------------------------------
        // 否定系 / Negative cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - どの検索値もソースに存在しない場合、-1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 together with a match index of -1 when none of the search values exists in the source.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_NoSearchValueMatches_ReturnsMinusOneAndMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(64);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - ソースが空の場合、例外ではなく -1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 and a match index of -1, rather than throwing, when the source is empty.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_EmptySource_ReturnsMinusOneAndMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値の方がソースより長い場合、一致せず -1 を返す。<br/>
        /// Returns -1 without matching when a search value is longer than the source.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "Qz", 0);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("QzQzQz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - ソース末尾で検索値の一部しか入らない場合、完全一致ではないので -1 を返す。<br/>
        /// Returns -1 because a partial search value at the end of the source is not a complete match.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_PartialSearchValueAtEnd_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(63);
            var span = new Utf8StringSpan(source);
            PlaceMarker(source, "Qz", 62);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 異常系 / Exception cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 検索値の集合が null の場合、<see cref="NullReferenceException"/> が発生する。<br/>
        /// A <see cref="NullReferenceException"/> is thrown when the search value set is null.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_NullSearchValues_ThrowsNullReferenceException()
        {
            // Arrange &amp; Act &amp; Assert
            Assert.Throws<NullReferenceException>(() => YuuSaku.Text.Utf8String.LastIndexOfAny(new Utf8StringSpan(CreateSourceWithoutMarker(32)), (Utf8SearchValues)null!, out _));
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索値集合は <see cref="Utf8SearchValues"/> のコンストラクタで拒否されるため、
        /// 検索値が 0 個のケースは作れない。<br/>
        /// An empty search value set is rejected by the <see cref="Utf8SearchValues"/> constructor, so the case of zero
        /// search values cannot be produced.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_EmptySearchValuesSet_ThrowsArgumentOutOfRangeException()
        {
            // Arrange &amp; Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<Utf8StringMemory>()));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        // ------------------------------------------------------------------
        // 境界値 / Boundary cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 16 バイト目から 129 バイト目までの境界位置に一致する場合、正しい開始位置を返す。<br/>
        /// Returns the correct start offset when the match sits on the 16th to 129th byte boundaries of the scan chunks.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the two byte marker at. <br/>
        /// 2 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(15)]
        [InlineData(16)]
        [InlineData(31)]
        [InlineData(32)]
        [InlineData(63)]
        [InlineData(64)]
        [InlineData(127)]
        [InlineData(128)]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_MarkerOnChunkBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(130, "cd", markerIndex);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("cd", "ab");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(markerIndex, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - ソース長が 1 バイトで 1 バイトの検索値が一致する場合、位置 0 を返す。<br/>
        /// Returns offset 0 when the source is one byte long and the one byte search value matches it.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_OneByteSourceAndOneByteSearchValue_ReturnsZero()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("q");
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "z");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - ソース長 1 から 200 まで、全位置に 2 バイトの検索値を置いた総当たりで開始位置が一致する。<br/>
        /// Sweeps every position for source lengths 1 to 200 with a two byte search value and verifies the returned start offset.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_AllPositionsUpToTwoHundredBytesWithTwoByteValue_ReturnsMarkerIndex()
        {
            // Arrange &amp; Act &amp; Assert
            AssertSpanSweep(new[] { "cd", "ef" }, "cd", 0, 200);
        }

        /// <summary>
        /// LastIndexOfAny - ソース長 1 から 200 まで、全位置に 3 バイトおよび 4 バイトの検索値を置いた総当たりで開始位置が一致する。<br/>
        /// Sweeps every position for source lengths 1 to 200 with three byte and four byte search values and verifies the
        /// returned start offset.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_AllPositionsWithThreeAndFourByteValues_ReturnsMarkerIndex()
        {
            // Arrange &amp; Act &amp; Assert
            AssertSpanSweep(new[] { "cde", "fgh" }, "cde", 0, 200);
            AssertSpanSweep(new[] { "abcd", "efgh" }, "abcd", 0, 200);
        }

        /// <summary>
        /// LastIndexOfAny - 9 個の 1 バイト検索値でソース長 1 から 80 までの全位置を総当たりし、開始位置とインデックスが一致する。<br/>
        /// Sweeps every position for source lengths 1 to 80 with nine single byte search values and verifies the returned
        /// start offset and match index.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_AllPositionsWithNineSingleByteValues_ReturnsMarkerIndexAndMatchIndex()
        {
            // Arrange &amp; Act &amp; Assert
            AssertSpanSweep(new[] { "q", "w", "e", "r", "t", "y", "u", "i", "o" }, "o", 8, 80);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイトのソースに、末尾バイトを共有する 3 バイトの検索値1 と 1 バイトの検索値2 を渡すと、
        /// ソースに収まらない検索値1 は候補から除外され、検索値2 が 0 バイト目で一致する。結果は (0, 1)。<br/>
        /// Given a two byte source and a three byte search value 1 that shares its last byte with the one byte search
        /// value 2, the value that cannot fit is discarded and search value 2 matches at byte 0. The result is (0, 1).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ThreeByteAndOneByteValues_OneByteValueMatchesAtStart_ReturnsZeroAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 0);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("abz", "z");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイトのソースに、末尾バイトを共有する 3 バイトの検索値1 と 1 バイトの検索値2 を渡すと、
        /// ソースに収まらない検索値1 は候補から除外され、検索値2 が 1 バイト目で一致する。結果は (1, 1)。<br/>
        /// Given a two byte source and a three byte search value 1 that shares its last byte with the one byte search
        /// value 2, the value that cannot fit is discarded and search value 2 matches at byte 1. The result is (1, 1).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ThreeByteAndOneByteValues_OneByteValueMatchesAtEnd_ReturnsOneAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 1);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("abz", "z");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(1, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値の並びを 1 バイト、3 バイトへ入れ替えても、末尾バイトが共通なら同じ位置が返り、
        /// 一致した検索値のインデックスが 0 になる。結果は (0, 0)。<br/>
        /// Swapping the search values to one byte then three bytes still returns the same offset when the last byte is
        /// shared, with index 0 for the matched search value. The result is (0, 0).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_OneByteAndThreeByteValues_OneByteValueMatchesAtStart_ReturnsZeroAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 0);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("z", "abz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値の並びを 1 バイト、3 バイトへ入れ替えた場合も、末尾バイトが共通なら 1 バイト目が返り、
        /// 一致した検索値のインデックスが 0 になる。結果は (1, 0)。<br/>
        /// Swapping the search values to one byte then three bytes still returns byte 1 when the last byte is shared,
        /// with index 0 for the matched search value. The result is (1, 0).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_OneByteAndThreeByteValues_OneByteValueMatchesAtEnd_ReturnsOneAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 1);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("z", "abz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(1, index);
            Assert.Equal(0, matchIndex);
        }

#if DEBUG
        // ------------------------------------------------------------------
        // 境界値: SIMD 経路を強制して 16 / 32 / 64 バイト目の境界を確認する
        // Boundary: force each SIMD path and verify the 16, 32 and 64 byte boundaries
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 512 ビット経路を有効にしたとき、64 バイト目と 128 バイト目の境界で正しい開始位置を返す。<br/>
        /// Returns the correct start offset at the 64th and 128th byte boundaries when the 512 bit path is enabled.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the two byte marker at. <br/>
        /// 2 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(62)]
        [InlineData(63)]
        [InlineData(64)]
        [InlineData(126)]
        [InlineData(127)]
        [InlineData(128)]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512PathOnBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(130, "cd", markerIndex);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("cd", "ab");

            // Act
            (int index, int matchIndex) = LastIndexOfAnyWithFlags(span, searchValues, false, true);

            // Assert
            Assert.Equal(markerIndex, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 256 ビット経路を有効にしたとき、32 バイト目と 64 バイト目の境界で正しい開始位置を返す。<br/>
        /// Returns the correct start offset at the 32nd and 64th byte boundaries when the 256 bit path is enabled.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the two byte marker at. <br/>
        /// 2 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(30)]
        [InlineData(31)]
        [InlineData(32)]
        [InlineData(62)]
        [InlineData(63)]
        [InlineData(64)]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256PathOnBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(70, "cd", markerIndex);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("cd", "ab");

            // Act
            (int index, int matchIndex) = LastIndexOfAnyWithFlags(span, searchValues, true, false);

            // Assert
            Assert.Equal(markerIndex, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - どの SIMD も使わない 128 ビット経路で、16 バイト目と 32 バイト目の境界を確認する。<br/>
        /// Verifies the 16th and 32nd byte boundaries on the 128 bit path used when neither wider SIMD path is enabled.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the two byte marker at. <br/>
        /// 2 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(14)]
        [InlineData(15)]
        [InlineData(16)]
        [InlineData(30)]
        [InlineData(31)]
        [InlineData(32)]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128PathOnBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "cd", markerIndex);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("cd", "ab");

            // Act
            (int index, int matchIndex) = LastIndexOfAnyWithFlags(span, searchValues, false, false);

            // Assert
            Assert.Equal(markerIndex, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 128 ビット経路を強制したとき、全位置の総当たりで開始位置が一致する。<br/>
        /// Sweeps every position with the 128 bit path forced and verifies the returned start offset.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ForcedVector128PathAllPositions_ReturnsMarkerIndex()
        {
            // Arrange &amp; Act &amp; Assert
            AssertSpanSweepWithFlags(new[] { "cd", "ef" }, "cd", 0, 120, false, false);
        }
#endif

        // ------------------------------------------------------------------
        // 回帰テスト: 過去に報告した不具合の再現条件。修正済みのため通常どおり実行する
        // Regression tests: reproductions of previously reported defects, now fixed and executed normally
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 検索値が 3 つ以上でマルチバイトを含む場合でも、末尾バイト用のテーブルを使うため一致を見逃さない。
        /// 結果は (20, 0)。<br/>
        /// A multi-byte match is still found when three or more search values are used because the helper uses the end byte
        /// nibble tables. The result is (20, 0).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ThreeSearchValuesWithMultiByteValue_ReturnsLastMatch()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "cd", 20);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("cd", "ab", "ef");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(20, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - ソース先頭付近で検索値の末尾バイトが見つかり、その前に検索値全体が収まらない場合、
        /// 例外なく一致なしの (-1, -1) を返す。<br/>
        /// Returns (-1, -1) without throwing when the last byte of a search value is found near the start of the source
        /// and the whole value does not fit before it.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_LastByteHitNearSourceStartWithoutFullMatch_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(20, "ad", 0);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("abcd", "xy");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - オフセット 0 に検索値の末尾バイトだけがある最小の再現条件でも、例外なく一致なしの (-1, -1) を返す。<br/>
        /// Even the smallest reproduction, where only the last byte of the search value sits at offset 0, returns (-1, -1)
        /// without throwing.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_OnlyLastByteOfSearchValueAtStart_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(32);
            var span = new Utf8StringSpan(source);
            source[0] = (byte)'z';
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        #endregion

        #region internal static long LastIndexOfAny(in Utf8StringSequence source, Utf8SearchValues searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - シーケンスの先頭にしか検索値が無い場合、位置 0 と一致した検索値のインデックス 0 を返す。<br/>
        /// Returns offset 0 and match index 0 when the only occurrence of the search value is at the start of the sequence.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SingleSearchValueAtStart_ReturnsZeroAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 0);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - シーケンスの末尾に検索値がある場合、その開始位置とインデックス 0 を返す。<br/>
        /// Returns the start offset and match index 0 when the search value sits at the very end of the sequence.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SingleSearchValueAtEnd_ReturnsStartOffsetAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 30);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(30L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 同じ検索値が複数回現れる場合、最初の一致ではなく最後の一致の位置を返す。<br/>
        /// Returns the position of the last occurrence instead of the first one when the same search value appears twice.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SameSearchValueOccursTwice_ReturnsLastOccurrence()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(200);
            PlaceMarker(source, "Qz", 5);
            PlaceMarker(source, "Qz", 150);
            Utf8StringSequence sequence = CreateSegmentedSequence(source, 60, 120);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(150L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 2 つの検索値のうち 1 番目が後に一致する場合、その位置とインデックス 0 を返す。<br/>
        /// Returns the offset and match index 0 when the first search value is the one that matches last.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_TwoSearchValuesLastMatchIsFirstValue_ReturnsIndexAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(200);
            PlaceMarker(source, "Zq", 20);
            PlaceMarker(source, "Qz", 130);
            Utf8StringSequence sequence = CreateSegmentedSequence(source, 60, 120);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(130L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 2 つの検索値のうち 2 番目が後に一致する場合、その位置とインデックス 1 を返す。<br/>
        /// Returns the offset and match index 1 when the second search value is the one that matches last.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_TwoSearchValuesLastMatchIsSecondValue_ReturnsIndexAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(200);
            PlaceMarker(source, "Qz", 20);
            PlaceMarker(source, "Zq", 130);
            Utf8StringSequence sequence = CreateSegmentedSequence(source, 60, 120);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(130L, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値が 2 つのセグメントにまたがる場合、通算のバイト位置とインデックスを返す。<br/>
        /// Returns the cumulative byte offset and match index when the search value straddles two segments.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueStraddlesSegmentBoundary_ReturnsStartOffset()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qz", 19);
            Utf8StringSequence sequence = CreateSegmentedSequence(source, 20);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(19L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 多数のセグメントからなるシーケンスの最終セグメントに一致する場合、通算位置を返す。<br/>
        /// Returns the cumulative offset when the match is in the last segment of a sequence made of many segments.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_MatchInLastOfManySegments_ReturnsCumulativeOffset()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(300);
            PlaceMarker(source, "Qz", 290);
            Utf8StringSequence sequence = CreateSegmentedSequence(source, CreateSplitOffsets(source.Length, SmallSegmentLength));
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(290L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 4 バイトの絵文字を 2 つ検索する場合、最後に現れる絵文字のバイト位置とインデックスを返す。<br/>
        /// Returns the byte offset and match index of the last occurring emoji when four byte emojis are searched for.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_TwoEmojiSearchValues_ReturnsLastEmojiOffset()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("😀😁😂😃");
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("😃", "😂");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(12L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 17 個の 1 バイト検索値のうち最後に一致した値の位置とインデックスを返す。<br/>
        /// Returns the offset and match index of the value that matches last out of 17 single byte search values.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SeventeenSingleByteSearchValues_ReturnsLastMatch()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(140, "j", 100);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "a", "s", "d", "f", "g", "h", "j");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(100L, index);
            Assert.Equal(16, matchIndex);
        }

        // ------------------------------------------------------------------
        // 否定系 / Negative cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - どの検索値もシーケンスに存在しない場合、-1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 together with a match index of -1 when none of the search values exists in the sequence.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_NoSearchValueMatches_ReturnsMinusOneAndMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(200);
            Utf8StringSequence sequence = CreateSegmentedSequence(source, 60, 120);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1L, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - シーケンスが空の場合、例外ではなく -1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 and a match index of -1, rather than throwing, when the sequence is empty.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_EmptySequence_ReturnsMinusOneAndMinusOne()
        {
            // Arrange
            Utf8StringSequence sequence = new Utf8StringSequence(Array.Empty<byte>());
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1L, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値の方がシーケンスより長い場合、一致せず -1 を返す。<br/>
        /// Returns -1 without matching when a search value is longer than the sequence.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueLongerThanSource_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "Qz", 0);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("QzQzQz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1L, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - シーケンス末尾で検索値の一部しか入らない場合、完全一致ではないので -1 を返す。<br/>
        /// Returns -1 because a partial search value at the end of the sequence is not a complete match.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_PartialSearchValueAtEnd_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(63);
            PlaceMarker(source, "Qz", 62);
            Utf8StringSequence sequence = CreateSegmentedSequence(source, 20, 40);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1L, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - シーケンスの先頭で検索値の末尾バイトだけが見つかる場合、完全一致ではないので -1 を返す。<br/>
        /// Returns -1 because only the last byte of the search value is found at the start of the sequence, which is not a
        /// complete match.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_OnlyLastByteOfSearchValueAtStart_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(32);
            source[0] = (byte)'z';
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1L, index);
            Assert.Equal(-1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 異常系 / Exception cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 検索値の集合が null の場合、<see cref="NullReferenceException"/> が発生する。<br/>
        /// A <see cref="NullReferenceException"/> is thrown when the search value set is null.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_NullSearchValues_ThrowsNullReferenceException()
        {
            // Arrange &amp; Act &amp; Assert
            Assert.Throws<NullReferenceException>(() => YuuSaku.Text.Utf8String.LastIndexOfAny(new Utf8StringSequence(CreateSourceWithoutMarker(32)), (Utf8SearchValues)null!, out _));
        }

        /// <summary>
        /// LastIndexOfAny - 空の検索値集合は <see cref="Utf8SearchValues"/> のコンストラクタで拒否されるため、
        /// 検索値が 0 個のケースは作れない。<br/>
        /// An empty search value set is rejected by the <see cref="Utf8SearchValues"/> constructor, so the case of zero
        /// search values cannot be produced.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_EmptySearchValuesSet_ThrowsArgumentOutOfRangeException()
        {
            // Arrange &amp; Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<Utf8StringMemory>()));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        // ------------------------------------------------------------------
        // 境界値 / Boundary cases
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 16 バイト目から 129 バイト目までの境界位置に一致する場合、正しい開始位置を返す。<br/>
        /// Returns the correct start offset when the match sits on the 16th to 129th byte boundaries of the scan chunks.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the one byte marker at. <br/>
        /// 1 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(15)]
        [InlineData(16)]
        [InlineData(31)]
        [InlineData(32)]
        [InlineData(63)]
        [InlineData(64)]
        [InlineData(127)]
        [InlineData(128)]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_MarkerOnChunkBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(130, "q", markerIndex);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "z");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal((long)markerIndex, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - シーケンス長が 1 バイトで 1 バイトの検索値が一致する場合、位置 0 を返す。<br/>
        /// Returns offset 0 when the sequence is one byte long and the one byte search value matches it.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_OneByteSourceAndOneByteSearchValue_ReturnsZero()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("q");
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "z");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - シーケンス長 1 から 200 まで、全位置に 1 バイトの検索値を置いた総当たりで開始位置が一致する。<br/>
        /// Sweeps every position for sequence lengths 1 to 200 with a one byte search value and verifies the returned start offset.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_AllPositionsUpToTwoHundredBytesWithOneByteValue_ReturnsMarkerIndex()
        {
            // Arrange &amp; Act &amp; Assert
            AssertSequenceSweep(new[] { "q", "z" }, "q", 0, 200);
        }

        /// <summary>
        /// LastIndexOfAny - 7 バイトごとに区切った複数セグメントのシーケンスで、全位置の総当たりを行い通算位置が一致する。<br/>
        /// Sweeps every position on a sequence split into seven byte segments and verifies the returned cumulative offset.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_AllPositionsWithSegmentedSource_ReturnsMarkerIndex()
        {
            // Arrange &amp; Act &amp; Assert
            AssertSequenceSweep(new[] { "q", "z" }, "q", 0, 80, SmallSegmentLength);
        }

        /// <summary>
        /// LastIndexOfAny - 9 個の 1 バイト検索値でシーケンス長 1 から 80 までの全位置を総当たりし、開始位置とインデックスが一致する。<br/>
        /// Sweeps every position for sequence lengths 1 to 80 with nine single byte search values and verifies the returned
        /// start offset and match index.
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_AllPositionsWithNineSingleByteValues_ReturnsMarkerIndexAndMatchIndex()
        {
            // Arrange &amp; Act &amp; Assert
            AssertSequenceSweep(new[] { "q", "w", "e", "r", "t", "y", "u", "i", "o" }, "o", 8, 80);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイトのシーケンスに、末尾バイトを共有する 3 バイトの検索値1 と 1 バイトの検索値2 を渡すと、
        /// シーケンスに収まらない検索値1 は候補から除外され、検索値2 が 0 バイト目で一致する。結果は (0, 1)。<br/>
        /// Given a two byte sequence and a three byte search value 1 that shares its last byte with the one byte search
        /// value 2, the value that cannot fit is discarded and search value 2 matches at byte 0. The result is (0, 1).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ThreeByteAndOneByteValues_OneByteValueMatchesAtStart_ReturnsZeroAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 0);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("abz", "z");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0L, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 2 バイトのシーケンスに、末尾バイトを共有する 3 バイトの検索値1 と 1 バイトの検索値2 を渡すと、
        /// シーケンスに収まらない検索値1 は候補から除外され、検索値2 が 1 バイト目で一致する。結果は (1, 1)。<br/>
        /// Given a two byte sequence and a three byte search value 1 that shares its last byte with the one byte search
        /// value 2, the value that cannot fit is discarded and search value 2 matches at byte 1. The result is (1, 1).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ThreeByteAndOneByteValues_OneByteValueMatchesAtEnd_ReturnsOneAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 1);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("abz", "z");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(1L, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値の並びを 1 バイト、3 バイトへ入れ替えても、末尾バイトが共通なら同じ位置が返り、
        /// 一致した検索値のインデックスが 0 になる。結果は (0, 0)。<br/>
        /// Swapping the search values to one byte then three bytes still returns the same offset when the last byte is
        /// shared, with index 0 for the matched search value. The result is (0, 0).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_OneByteAndThreeByteValues_OneByteValueMatchesAtStart_ReturnsZeroAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 0);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("z", "abz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 検索値の並びを 1 バイト、3 バイトへ入れ替えた場合も、末尾バイトが共通なら 1 バイト目が返り、
        /// 一致した検索値のインデックスが 0 になる。結果は (1, 0)。<br/>
        /// Swapping the search values to one byte then three bytes still returns byte 1 when the last byte is shared,
        /// with index 0 for the matched search value. The result is (1, 0).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_OneByteAndThreeByteValues_OneByteValueMatchesAtEnd_ReturnsOneAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(2, "z", 1);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("z", "abz");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(1L, index);
            Assert.Equal(0, matchIndex);
        }

#if DEBUG
        // ------------------------------------------------------------------
        // 境界値: SIMD 経路を強制して 16 / 32 / 64 バイト目の境界を確認する
        // Boundary: force each SIMD path and verify the 16, 32 and 64 byte boundaries
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 512 ビット経路を有効にしたとき、64 バイト目と 128 バイト目の境界で正しい開始位置を返す。<br/>
        /// Returns the correct start offset at the 64th and 128th byte boundaries when the 512 bit path is enabled.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the one byte marker at. <br/>
        /// 1 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(62)]
        [InlineData(63)]
        [InlineData(64)]
        [InlineData(126)]
        [InlineData(127)]
        [InlineData(128)]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512PathOnBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(130, "q", markerIndex);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "z");

            // Act
            (long index, int matchIndex) = LastIndexOfAnyWithFlags(sequence, searchValues, false, true);

            // Assert
            Assert.Equal((long)markerIndex, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - 256 ビット経路を有効にしたとき、32 バイト目と 64 バイト目の境界で正しい開始位置を返す。<br/>
        /// Returns the correct start offset at the 32nd and 64th byte boundaries when the 256 bit path is enabled.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the one byte marker at. <br/>
        /// 1 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(30)]
        [InlineData(31)]
        [InlineData(32)]
        [InlineData(62)]
        [InlineData(63)]
        [InlineData(64)]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256PathOnBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(70, "q", markerIndex);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "z");

            // Act
            (long index, int matchIndex) = LastIndexOfAnyWithFlags(sequence, searchValues, true, false);

            // Assert
            Assert.Equal((long)markerIndex, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - どの SIMD も使わない 128 ビット経路で、16 バイト目と 32 バイト目の境界を確認する。<br/>
        /// Verifies the 16th and 32nd byte boundaries on the 128 bit path used when neither wider SIMD path is enabled.
        /// </summary>
        /// <param name="markerIndex">The byte offset to place the one byte marker at. <br/>
        /// 1 バイトのマーカーを配置するバイト位置。</param>
        [Theory]
        [InlineData(14)]
        [InlineData(15)]
        [InlineData(16)]
        [InlineData(30)]
        [InlineData(31)]
        [InlineData(32)]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128PathOnBoundary_ReturnsMarkerIndex(int markerIndex)
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "q", markerIndex);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("q", "z");

            // Act
            (long index, int matchIndex) = LastIndexOfAnyWithFlags(sequence, searchValues, false, false);

            // Assert
            Assert.Equal((long)markerIndex, index);
            Assert.Equal(0, matchIndex);
        }
#endif

        // ------------------------------------------------------------------
        // 回帰テスト: 過去に報告した不具合の再現条件。修正済みのため通常どおり実行する
        // Regression tests: reproductions of previously reported defects, now fixed and executed normally
        // ------------------------------------------------------------------

        /// <summary>
        /// LastIndexOfAny - 検索値が 3 つ以上でマルチバイトを含む場合でも、末尾バイト用のテーブルを使うため一致を見逃さない。
        /// 結果は (20, 0)。<br/>
        /// A multi-byte match is still found when three or more search values are used because the helper uses the end byte
        /// nibble tables. The result is (20, 0).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ThreeSearchValuesWithMultiByteValue_ReturnsLastMatch()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "cd", 20);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("cd", "ab", "ef");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(20L, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// LastIndexOfAny - ソース長を 16 で割った余りが検索値の長さより小さく、かつ一致が最後のバイトで終わる場合でも、
        /// 末尾チャンクにある一致を見つける。結果は (15, 0)。<br/>
        /// A match in the trailing chunk is still found when the source length modulo 16 is smaller than the search value
        /// length and the match ends at the very last byte. The result is (15, 0).
        /// </summary>
        [Fact]
        public void LastIndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_TwoByteMatchEndingAtLastByteOfShortTrailingChunk_ReturnsStartOffset()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(17, "cd", 15);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("cd", "ab");

            // Act
            long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(15L, index);
            Assert.Equal(0, matchIndex);
        }

        #endregion

        // ------------------------------------------------------------------
        // ヘルパー / Helpers
        // ------------------------------------------------------------------

        /// <summary>
        /// UTF-8 エンコードされた文字列から <see cref="Utf8SearchValues"/> を作成する。<br/>
        /// Creates a <see cref="Utf8SearchValues"/> instance from UTF-8 encoded strings.
        /// </summary>
        /// <param name="values">The strings to search for. <br/>
        /// 検索する文字列。</param>
        /// <returns>The constructed <see cref="Utf8SearchValues"/>. <br/>
        /// 構築された <see cref="Utf8SearchValues"/>。</returns>
        private static Utf8SearchValues CreateSearchValues(params string[] values)
        {
            var searchValues = new Utf8StringMemory[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                searchValues[i] = new Utf8StringMemory(Encoding.UTF8.GetBytes(values[i]));
            }

            return new Utf8SearchValues(searchValues);
        }

        /// <summary>
        /// <see cref="FillByte"/> で埋めた長さのソースを作り、指定位置にマーカーを配置する。<br/>
        /// Creates a source of the requested length filled with <see cref="FillByte"/> and copies the marker to the given offset.
        /// </summary>
        /// <param name="length">The source length in bytes. <br/>
        /// ソースのバイト長。</param>
        /// <param name="marker">The marker to place. <br/>
        /// 配置するマーカー。</param>
        /// <param name="markerIndex">The byte offset to place the marker at. <br/>
        /// マーカーを配置するバイト位置。</param>
        /// <returns>The created source bytes. <br/>
        /// 作成されたソースのバイト配列。</returns>
        private static byte[] CreateSourceWithMarker(int length, string marker, int markerIndex)
        {
            byte[] source = CreateSourceWithoutMarker(length);
            PlaceMarker(source, marker, markerIndex);
            return source;
        }

        /// <summary>
        /// 既存のソース配列にマーカーを書き込む。はみ出した分は切り捨てられる。<br/>
        /// Writes the marker into an existing source array, truncating whatever does not fit.
        /// </summary>
        /// <param name="source">The source to modify. <br/>
        /// 変更するソース。</param>
        /// <param name="marker">The marker to place. <br/>
        /// 配置するマーカー。</param>
        /// <param name="markerIndex">The byte offset to place the marker at. <br/>
        /// マーカーを配置するバイト位置。</param>
        private static void PlaceMarker(byte[] source, string marker, int markerIndex)
        {
            byte[] markerBytes = Encoding.UTF8.GetBytes(marker);
            markerBytes.AsSpan(0, Math.Min(markerBytes.Length, source.Length - markerIndex)).CopyTo(source.AsSpan(markerIndex));
        }

        /// <summary>
        /// どの検索値とも一致しない <see cref="FillByte"/> のみで構成されたソースを作る。<br/>
        /// Creates a source consisting only of <see cref="FillByte"/>, which matches none of the search values.
        /// </summary>
        /// <param name="length">The source length in bytes. <br/>
        /// ソースのバイト長。</param>
        /// <returns>The created source bytes. <br/>
        /// 作成されたソースのバイト配列。</returns>
        private static byte[] CreateSourceWithoutMarker(int length)
        {
            byte[] source = new byte[length];
            Array.Fill(source, FillByte);
            return source;
        }

        /// <summary>
        /// ソースを指定オフセットで分割した複数セグメントの <see cref="Utf8StringSequence"/> を作る。<br/>
        /// Creates a multi-segment <see cref="Utf8StringSequence"/> by splitting the source at the given offsets.
        /// </summary>
        /// <param name="source">The source bytes. <br/>
        /// ソースのバイト配列。</param>
        /// <param name="splitOffsets">The offsets at which a new segment starts. <br/>
        /// 新しいセグメントが始まるオフセット。</param>
        /// <returns>The created sequence. <br/>
        /// 作成されたシーケンス。</returns>
        private static Utf8StringSequence CreateSegmentedSequence(byte[] source, params int[] splitOffsets)
        {
            if (splitOffsets.Length == 0)
            {
                return new Utf8StringSequence(source);
            }

            Utf8StringSequenceSegment first = new Utf8StringSequenceSegment(new Utf8StringMemory(source.AsMemory(0, splitOffsets[0])));
            Utf8StringSequenceSegment last = first;
            int start = splitOffsets[0];
            for (int i = 1; i < splitOffsets.Length; i++)
            {
                last = last.Append(new Utf8StringMemory(source.AsMemory(start, splitOffsets[i] - start)));
                start = splitOffsets[i];
            }

            last = last.Append(new Utf8StringMemory(source.AsMemory(start, source.Length - start)));
            return new Utf8StringSequence(first, 0, last, last.Memory.Length);
        }

        /// <summary>
        /// ソースを <paramref name="segmentLength"/> バイトごとに分割するためのオフセットを作る。<br/>
        /// Creates the offsets that split the source into <paramref name="segmentLength"/> byte segments.
        /// </summary>
        /// <param name="length">The source length in bytes. <br/>
        /// ソースのバイト長。</param>
        /// <param name="segmentLength">The length of every segment except the last one. <br/>
        /// 最後のセグメントを除く、各セグメントの長さ。</param>
        /// <returns>The split offsets. <br/>
        /// 分割オフセット。</returns>
        private static int[] CreateSplitOffsets(int length, int segmentLength)
        {
            var offsets = new List<int>();
            for (int offset = segmentLength; offset < length; offset += segmentLength)
            {
                offsets.Add(offset);
            }

            return offsets.ToArray();
        }

        /// <summary>
        /// ソース長 1 から <paramref name="maxLength"/> まで、マーカーを置ける全位置で
        /// <c>LastIndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> を実行し、期待した開始位置とインデックスが
        /// 返されることを確認する。<br/>
        /// Runs <c>LastIndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> for every source length from 1 to
        /// <paramref name="maxLength"/> and every position the marker can occupy, verifying the expected start offset and
        /// match index.
        /// </summary>
        /// <param name="values">The search values. <br/>
        /// 検索値の集合。</param>
        /// <param name="marker">The search value placed into the source. <br/>
        /// ソースに埋め込む検索値。</param>
        /// <param name="expectedMatchIndex">The index of <paramref name="marker"/> within <paramref name="values"/>. <br/>
        /// <paramref name="values"/> 内の <paramref name="marker"/> のインデックス。</param>
        /// <param name="maxLength">The longest source to test. <br/>
        /// 検証する最長のソース長。</param>
        private static void AssertSpanSweep(string[] values, string marker, int expectedMatchIndex, int maxLength)
        {
            int markerLength = Encoding.UTF8.GetByteCount(marker);
            List<string> failures = CollectSpanFailures(values, marker, expectedMatchIndex, maxLength, markerLength);
            Assert.Empty(failures);
        }

        /// <summary>
        /// ソース長 1 から <paramref name="maxLength"/> まで、マーカーを置ける全位置で
        /// <c>LastIndexOfAny(in Utf8StringSequence, Utf8SearchValues, out int)</c> を実行し、期待した開始位置とインデックスが
        /// 返されることを確認する。<paramref name="segmentLength"/> が正の値のときはセグメントへ分割する。<br/>
        /// Runs <c>LastIndexOfAny(in Utf8StringSequence, Utf8SearchValues, out int)</c> for every sequence length from 1 to
        /// <paramref name="maxLength"/> and every position the marker can occupy, verifying the expected start offset and
        /// match index. A positive <paramref name="segmentLength"/> splits the source into segments.
        /// </summary>
        /// <param name="values">The search values. <br/>
        /// 検索値の集合。</param>
        /// <param name="marker">The search value placed into the source. <br/>
        /// ソースに埋め込む検索値。</param>
        /// <param name="expectedMatchIndex">The index of <paramref name="marker"/> within <paramref name="values"/>. <br/>
        /// <paramref name="values"/> 内の <paramref name="marker"/> のインデックス。</param>
        /// <param name="maxLength">The longest source to test. <br/>
        /// 検証する最長のソース長。</param>
        /// <param name="segmentLength">The segment length, or 0 to keep a single segment. <br/>
        /// セグメント長。0 の場合は単一セグメント。</param>
        private static void AssertSequenceSweep(string[] values, string marker, int expectedMatchIndex, int maxLength, int segmentLength = 0)
        {
            int markerLength = Encoding.UTF8.GetByteCount(marker);
            List<string> failures = new List<string>();
            for (int length = 1; length <= maxLength && failures.Count < 10; length++)
            {
                for (int position = 0; position + markerLength <= length; position++)
                {
                    byte[] source = CreateSourceWithMarker(length, marker, position);
                    Utf8StringSequence sequence = CreateSegmentedSequence(source, segmentLength > 0 ? CreateSplitOffsets(length, segmentLength) : Array.Empty<int>());
                    Utf8SearchValues searchValues = CreateSearchValues(values);
                    long index = YuuSaku.Text.Utf8String.LastIndexOfAny(sequence, searchValues, out int matchIndex);
                    if (index != position || matchIndex != expectedMatchIndex)
                    {
                        failures.Add($"len={length} p={position} got=({index},{matchIndex})");
                        if (failures.Count >= 10)
                        {
                            break;
                        }
                    }
                }
            }

            Assert.Empty(failures);
        }

#if DEBUG
        /// <summary>
        /// ソース長 1 から <paramref name="maxLength"/> まで、マーカーを置ける全位置で SIMD 経路を強制して実行し、
        /// 期待した開始位置とインデックスが返されることを確認する。<br/>
        /// Runs the span overload with a forced SIMD path for every source length from 1 to <paramref name="maxLength"/>
        /// and every position the marker can occupy, verifying the expected start offset and match index.
        /// </summary>
        /// <param name="values">The search values. <br/>
        /// 検索値の集合。</param>
        /// <param name="marker">The search value placed into the source. <br/>
        /// ソースに埋め込む検索値。</param>
        /// <param name="expectedMatchIndex">The index of <paramref name="marker"/> within <paramref name="values"/>. <br/>
        /// <paramref name="values"/> 内の <paramref name="marker"/> のインデックス。</param>
        /// <param name="maxLength">The longest source to test. <br/>
        /// 検証する最長のソース長。</param>
        /// <param name="is256Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/> に設定する値。</param>
        /// <param name="is512Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/> に設定する値。</param>
        private static void AssertSpanSweepWithFlags(string[] values, string marker, int expectedMatchIndex, int maxLength, bool is256Supported, bool is512Supported)
        {
            int markerLength = Encoding.UTF8.GetByteCount(marker);
            List<string> failures = new List<string>();
            for (int length = 1; length <= maxLength && failures.Count < 10; length++)
            {
                for (int position = 0; position + markerLength <= length; position++)
                {
                    byte[] source = CreateSourceWithMarker(length, marker, position);
                    var span = new Utf8StringSpan(source);
                    Utf8SearchValues searchValues = CreateSearchValues(values);
                    (int index, int matchIndex) = LastIndexOfAnyWithFlags(span, searchValues, is256Supported, is512Supported);
                    if (index != position || matchIndex != expectedMatchIndex)
                    {
                        failures.Add($"len={length} p={position} got=({index},{matchIndex})");
                        if (failures.Count >= 10)
                        {
                            break;
                        }
                    }
                }
            }

            Assert.Empty(failures);
        }

        /// <summary>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/> と
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/> を一時的に書き換えて
        /// <c>LastIndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> を実行し、必ず元の値へ復元する。<br/>
        /// Temporarily overwrites <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/> and
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/>, runs
        /// <c>LastIndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c>, and always restores the original values so a
        /// specific SIMD scan path is exercised.
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 検索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values to look for. <br/>
        /// 検索する値の集合。</param>
        /// <param name="is256Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/> に設定する値。</param>
        /// <param name="is512Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/> に設定する値。</param>
        /// <returns>The returned offset and matched search value index. <br/>
        /// 返された位置と一致した検索値のインデックス。</returns>
        private static (int Index, int MatchIndex) LastIndexOfAnyWithFlags(Utf8StringSpan source, Utf8SearchValues searchValues, bool is256Supported, bool is512Supported)
        {
            bool originalIs256Supported = YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported;
            bool originalIs512Supported = YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported;
            try
            {
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported = is256Supported;
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported = is512Supported;
                int index = YuuSaku.Text.Utf8String.LastIndexOfAny(source, searchValues, out int matchIndex);
                return (index, matchIndex);
            }
            finally
            {
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported = originalIs256Supported;
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported = originalIs512Supported;
            }
        }

        /// <summary>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/> と
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/> を一時的に書き換えて
        /// <c>LastIndexOfAny(in Utf8StringSequence, Utf8SearchValues, out int)</c> を実行し、必ず元の値へ復元する。<br/>
        /// Temporarily overwrites <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/> and
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/>, runs
        /// <c>LastIndexOfAny(in Utf8StringSequence, Utf8SearchValues, out int)</c>, and always restores the original values
        /// so a specific SIMD scan path is exercised.
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 検索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values to look for. <br/>
        /// 検索する値の集合。</param>
        /// <param name="is256Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported"/> に設定する値。</param>
        /// <param name="is512Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported"/> に設定する値。</param>
        /// <returns>The returned offset and matched search value index. <br/>
        /// 返された位置と一致した検索値のインデックス。</returns>
        private static (long Index, int MatchIndex) LastIndexOfAnyWithFlags(Utf8StringSequence source, Utf8SearchValues searchValues, bool is256Supported, bool is512Supported)
        {
            bool originalIs256Supported = YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported;
            bool originalIs512Supported = YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported;
            try
            {
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported = is256Supported;
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported = is512Supported;
                long index = YuuSaku.Text.Utf8String.LastIndexOfAny(source, searchValues, out int matchIndex);
                return (index, matchIndex);
            }
            finally
            {
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is256Supported = originalIs256Supported;
                YuuSaku.Text.Utf8String.LastIndexOfAnyHelper.is512Supported = originalIs512Supported;
            }
        }
#endif

        /// <summary>
        /// ソース長 1 から <paramref name="maxLength"/> までの全位置でスパン版を実行し、期待と異なる結果を収集する。<br/>
        /// Runs the span overload for every source length from 1 to <paramref name="maxLength"/> and every marker position,
        /// collecting the results that differ from the expectation.
        /// </summary>
        /// <param name="values">The search values. <br/>
        /// 検索値の集合。</param>
        /// <param name="marker">The search value placed into the source. <br/>
        /// ソースに埋め込む検索値。</param>
        /// <param name="expectedMatchIndex">The index of <paramref name="marker"/> within <paramref name="values"/>. <br/>
        /// <paramref name="values"/> 内の <paramref name="marker"/> のインデックス。</param>
        /// <param name="maxLength">The longest source to test. <br/>
        /// 検証する最長のソース長。</param>
        /// <param name="markerLength">The UTF-8 byte length of <paramref name="marker"/>. <br/>
        /// <paramref name="marker"/> の UTF-8 バイト長。</param>
        /// <returns>The first ten mismatches, or an empty list when every case matched. <br/>
        /// 不一致のうち先頭 10 件、すべて一致した場合は空のリスト。</returns>
        private static List<string> CollectSpanFailures(string[] values, string marker, int expectedMatchIndex, int maxLength, int markerLength)
        {
            List<string> failures = new List<string>();
            for (int length = 1; length <= maxLength && failures.Count < 10; length++)
            {
                for (int position = 0; position + markerLength <= length; position++)
                {
                    byte[] source = CreateSourceWithMarker(length, marker, position);
                    var span = new Utf8StringSpan(source);
                    Utf8SearchValues searchValues = CreateSearchValues(values);
                    int index = YuuSaku.Text.Utf8String.LastIndexOfAny(span, searchValues, out int matchIndex);
                    if (index != position || matchIndex != expectedMatchIndex)
                    {
                        failures.Add($"len={length} p={position} got=({index},{matchIndex})");
                        if (failures.Count >= 10)
                        {
                            break;
                        }
                    }
                }
            }

            return failures;
        }
    }

    /// <summary>
    /// A collection that disables parallelization so that the DEBUG only static SIMD capability flags mutated by
    /// <see cref="Utf8StringLastIndexOfAnyTests"/> are never observed by a test running on another thread.<br/>
    /// <see cref="Utf8StringLastIndexOfAnyTests"/> が変更する DEBUG 限定の静的な SIMD サポートフラグを、
    /// 別スレッドで実行されるテストが観測しないよう、並列実行を無効化したコレクション。
    /// </summary>
    [CollectionDefinition(Name, DisableParallelization = true)]
    public class Utf8StringLastIndexOfAnyTestsCollection
    {
        /// <summary>The collection name. / コレクション名。</summary>
        public const string Name = nameof(Utf8StringLastIndexOfAnyTests);
    }
}

