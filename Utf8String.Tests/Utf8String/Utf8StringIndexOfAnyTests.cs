// Copyright (c) 2026 Qwen (AI)

using System;
using System.Runtime.InteropServices;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Unit tests for the <c>YuuSaku.Text.Utf8String.IndexOfAny</c> overloads that take <see cref="Utf8SearchValues"/>,
    /// namely <c>IndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> and
    /// <c>IndexOfAny(Utf8StringSequence, Utf8SearchValues, out int)</c>.
    /// Each method returns the byte offset of the first complete match of any search value inside the source,
    /// together with the index of the matched search value inside the <see cref="Utf8SearchValues"/> set.<br/>
    /// <c>YuuSaku.Text.Utf8String.IndexOfAny</c> のうち <see cref="Utf8SearchValues"/> を受け取る
    /// <c>IndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> と
    /// <c>IndexOfAny(Utf8StringSequence, Utf8SearchValues, out int)</c> の単体テスト。
    /// いずれのメソッドも <see cref="Utf8SearchValues"/> のいずれかの検索値がソース内で完全に一致した最初のバイト位置と、
    /// 集合内の一致した検索値のインデックスを返す。
    /// </summary>
    /// <remarks>
    /// The internal dispatcher uses <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper"/> only when
    /// <c>source.Length &gt;= 32</c> or the search value count is greater than 16; below both thresholds it uses the
    /// <c>IndexOfAnyShort</c> path. Inside the helper the 64 byte <c>IndexOfAnyVector512</c> path, the 32 byte
    /// <c>IndexOfAnyVector256</c> path or the 16 byte <c>IndexOfAnyVector128</c> path is selected from the hardware
    /// capability flags, so the chunk boundaries to verify are the 64th and 128th byte with <c>is512Supported</c>,
    /// the 64th and 96th byte with <c>is256Supported</c>, and the 48th and 64th byte when neither is set.<br/>
    /// 内部のディスパッチャは <c>source.Length &gt;= 32</c> または検索値が 16 個を超えるときのみ
    /// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper"/> を使い、どちらも下回るときは <c>IndexOfAnyShort</c> 経路を使う。
    /// ヘルパー内部ではハードウェアのサポート状況により 64 バイト単位の <c>IndexOfAnyVector512</c> 経路、
    /// 32 バイト単位の <c>IndexOfAnyVector256</c> 経路、16 バイト単位の <c>IndexOfAnyVector128</c> 経路が選ばれるため、
    /// 確認するチャンク境界は <c>is512Supported</c> で 64 と 128 バイト目、<c>is256Supported</c> で 64 と 96 バイト目、
    /// どちらも <c>false</c> で 48 と 64 バイト目。
    /// <para/>
    /// <c>is256Supported</c> / <c>is512Supported</c> are writable <c>static</c> fields only in a DEBUG build, so the
    /// boundary tests are wrapped in <c>#if DEBUG</c>. Because the fields are static (unlike the instance fields used
    /// by <c>SpanAdvanceToAnyHelperTests</c>), every mutation is restored in a <c>finally</c> block and the whole class
    /// is placed in a non-parallelized collection so that no other test observes a temporary value.<br/>
    /// <c>is256Supported</c> / <c>is512Supported</c> は DEBUG ビルドでのみ書き込み可能な <c>static</c> フィールド
    /// （<c>SpanAdvanceToAnyHelperTests</c> のインスタンス フィールドとは異なる）なので、境界テストは
    /// <c>#if DEBUG</c> で囲んでいる。さらに静的フィールドであるため、変更は必ず <c>finally</c> で復元し、
    /// クラス全体を並列実行しないコレクションに配置して、他のテストが一時的な値を観測しないようにしている。
    /// </remarks>
    [Collection(Utf8StringIndexOfAnyTestsCollection.Name)]
    public class Utf8StringIndexOfAnyTests
    {
        /// <summary>The byte used to fill the source so that no search value matches it. / 検索値が一致しない、ソースを埋めるバイト。</summary>
        private const byte FillByte = (byte)'x';

        /// <summary>The length of a single segment used to build a source longer than <see cref="int.MaxValue"/>. / <see cref="int.MaxValue"/> を超えるソースを作るときの 1 セグメント長。</summary>
        private const int HugeSegmentLength = 1 << 20;

        /// <summary>The marker placed at the end of a huge source. / 巨大なソースの末尾に置くマーカー。</summary>
        private const string HugeMarker = "Qz";

        /// <summary>The UTF-8 byte length of <see cref="HugeMarker"/>. <see cref="HugeMarker"/> is ASCII, so it is two bytes.</summary>
        private const int HugeMarkerLength = 2;

        #region internal static int IndexOfAny(Utf8StringSpan source, Utf8SearchValues searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 検索値がソースの先頭にある場合、位置 0 と一致した検索値のインデックス 0 を返す。<br/>
        /// Returns offset 0 and match index 0 when the search value is at the start of the source.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SingleSearchValueAtStart_ReturnsZeroAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 0);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 1 番目の検索値が 2 番目より先に一致する場合、その位置とインデックス 0 を返す。<br/>
        /// Returns the offset and match index 0 when the first search value matches before the second one.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_FirstSearchValueMatchesBeforeSecond_ReturnsIndexAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 10);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(10, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 2 番目の検索値が 1 番目より先に一致する場合、その位置とインデックス 1 を返す。<br/>
        /// Returns the offset and match index 1 when the second search value matches before the first one.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SecondSearchValueMatchesBeforeFirst_ReturnsIndexAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Zq", 4);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(4, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - マルチバイトの UTF-8 検索値が一致する場合、文字ではなくバイト単位の位置を返す。<br/>
        /// Returns a byte based (not character based) offset when a multi-byte UTF-8 search value matches.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_MultiByteUtf8SearchValueMatches_ReturnsByteOffsetAndMatchIndex()
        {
            // Arrange
            // "😀😁" は 8 バイト、"😂" は 4 バイトなので "😂" はバイト位置 8 に現れる。 / "😀😁" is 8 bytes, so the 4 byte "😂" starts at byte 8.
            byte[] source = Encoding.UTF8.GetBytes("😀😁😂😃");
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("😃", "😂");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(8, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値がソースの末尾に一致する場合、最後の一致位置を返す。<br/>
        /// Returns the last offset when the search value matches at the end of the source.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueAtEndOfSource_ReturnsLastOffsetAndMatchIndex()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qz", 38);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(38, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 2 つの検索値が同じ位置で一致する場合、集合内で先行する検索値のインデックスを返す。<br/>
        /// Returns the index of the earlier search value in the set when two search values match at the same position.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_TwoSearchValuesMatchSamePosition_ReturnsLowerMatchIndex()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qz", 12);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Q");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(12, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 先頭バイトが同じで後続が異なる検索値のうち、完全に一致する方のインデックスを返す。<br/>
        /// Among search values sharing the same first byte, returns the index of the one that matches completely.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SameStartByteDifferentTail_ReturnsIndexOfFullyMatchingSearchValue()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qy", 20);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qx", "Qy", "Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(20, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 9 個（チャンク 2 個目）で 9 番目が一致する場合、インデックス 8 を返す。<br/>
        /// Returns match index 8 when the set holds nine search values (two chunks) and the ninth one matches.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_NinthSearchValueMatches_ReturnsMatchIndexEight()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "v8", 40);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("v0", "v1", "v2", "v3", "v4", "v5", "v6", "v7", "v8");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(40, index);
            Assert.Equal(8, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 17 個（チャンク 3 個目）で 17 番目が一致する場合、インデックス 16 を返す。<br/>
        /// Returns match index 16 when the set holds seventeen search values (three chunks) and the seventeenth one matches.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SeventeenthSearchValueMatches_ReturnsMatchIndexSixteen()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(80, "w16#", 55);
            var span = new Utf8StringSpan(source);
            string[] values = new string[17];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(55, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - SIMD サポートフラグを変更しない既定構成でも一致位置とインデックスを正しく返す。<br/>
        /// Returns the correct offset and match index with the default hardware capability flags.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_DefaultHardwareFlags_MatchIsFound()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(200, "Qz", 137);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Zq", "Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(137, index);
            Assert.Equal(1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 否定系 / Negative cases
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 長いソースに検索値が一切存在しない場合、-1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 and match index -1 when the long source contains none of the search values.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_NoOccurrenceInLongSource_ReturnsMinusOneAndMatchIndexMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(256);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 空のソースを検索した場合、-1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 and match index -1 when the source is empty.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_EmptySource_ReturnsMinusOneAndMatchIndexMinusOne()
        {
            // Arrange
            var span = new Utf8StringSpan(Array.Empty<byte>());
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値の先頭バイトだけが一致し全体が一致しない場合、-1 を返す。<br/>
        /// Returns -1 when only the first byte of the search value matches and the whole value does not.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_OnlyFirstByteOfSearchValueMatches_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Q", 5);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値がソース末尾からはみ出す位置でしか一致しない場合、-1 を返す。<br/>
        /// Returns -1 when the search value only matches at a position that overruns the end of the source.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueExtendsPastEndOfSource_ReturnsMinusOne()
        {
            // Arrange
            // "Qz" の先頭 'Q' は最後のバイト（39 番目）に存在するが、後続の 'z' がない。 / 'Q' of "Qz" sits at the last byte (39) and no 'z' follows it.
            byte[] source = CreateSourceWithMarker(40, "Q", 39);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが検索値より短い場合、-1 を返す。<br/>
        /// Returns -1 when the source is shorter than the search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceShorterThanSearchValue_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("QzQ");
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("QzQzQz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 完全一致しない候補ヒットを通過した後に現れる一致位置を返す。<br/>
        /// Returns the offset of the real match that appears after candidate hits which fail full verification.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_MatchFollowsFailedCandidates_ReturnsRealMatchOffset()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(80);
            source[3] = (byte)'Q';
            source[31] = (byte)'Q';
            CreateSourceWithMarker(2, "Qz", 0).CopyTo(source, 60);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(60, index);
            Assert.Equal(0, matchIndex);
        }

        // ------------------------------------------------------------------
        // 異常系 / Exception cases
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 検索値を 0 個で作成しようとすると <see cref="ArgumentOutOfRangeException"/> になる。<br/>
        /// Building the search values with zero entries throws <see cref="ArgumentOutOfRangeException"/>.
        /// Since <see cref="Utf8SearchValues"/> never allows an empty set to be constructed, the
        /// <c>StartBytes.Length &lt;= 0</c> guard at the top of the method is unreachable through the public API.<br/>
        /// <see cref="Utf8SearchValues"/> は空の集合を作成できないため、メソッド冒頭の
        /// <c>StartBytes.Length &lt;= 0</c> ガードは公開 API 経由では到達不能である。
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_EmptySearchValuesSet_ThrowsArgumentOutOfRangeException()
        {
            // Arrange / Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<Utf8StringMemory>()));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        /// <summary>
        /// IndexOfAny - 長さ 0 の検索値を指定すると <see cref="ArgumentOutOfRangeException"/> になる。<br/>
        /// Specifying a search value whose length is zero throws <see cref="ArgumentOutOfRangeException"/>.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ZeroLengthSearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange / Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new Utf8StringMemory(Array.Empty<byte>())));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        /// <summary>
        /// IndexOfAny - 検索値に null を指定すると <see cref="NullReferenceException"/> になる。<br/>
        /// Passing null as the search values throws <see cref="NullReferenceException"/>.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_NullSearchValues_ThrowsNullReferenceException()
        {
            // Arrange / Act / Assert
            // A ref struct cannot be captured by a lambda, so it is created inside the lambda. / ref 構造体はラムダで捕捉できないため、ラムダ内で生成する。
            Assert.Throws<NullReferenceException>(() => YuuSaku.Text.Utf8String.IndexOfAny(new Utf8StringSpan(CreateSourceWithoutMarker(32)), (Utf8SearchValues)null!, out _));
        }

        #if DEBUG
        // ------------------------------------------------------------------
        // 境界値: is512Supported = true -> IndexOfAnyVector512 (64 / 128 バイト目境界)
        // Boundary: is512Supported = true -> IndexOfAnyVector512 (64 and 128 byte boundaries)
        // ソースは 32 バイト以上で IndexOfAnyHelper 経路になるため、すべての境界テストは 32 バイト以上を使う。
        // Every boundary test uses at least 32 bytes so that the IndexOfAnyHelper path is selected.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 64 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 64 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchEndsAtByte64Boundary_ReturnsOffset62()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 62);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 64 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 64 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStartsAfterByte64Boundary_ReturnsOffset64()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 64);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(64, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 64 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 64 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStraddlesByte64Boundary_ReturnsOffset63()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 63);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(63, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 128 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 128 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchEndsAtByte128Boundary_ReturnsOffset126()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(192, "Qz", 126);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(126, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で検索値が 128 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 128 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStraddlesByte128Boundary_ReturnsOffset127()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(192, "Qz", 127);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(127, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 128 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 128 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStartsAfterByte128Boundary_ReturnsOffset128()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(192, "Qz", 128);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(128, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で残りが 16 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector512 path matches only inside a tail shorter than 16 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512TailShorterThanVector128_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(70, "Qz", 68);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(68, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で残りが 16 バイト以上 32 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector512 path matches only inside a tail of at least 16 but less than 32 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512TailBetweenVector128AndVector256_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(84, "Qz", 80);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(80, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 192 バイト中に検索値が存在しない場合、-1 を返す。<br/>
        /// Returns -1 when the Vector512 path scans 192 bytes without finding any search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512NoMatchIn192Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(192);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 9 個の検索値のうち 9 番目が一致する場合、インデックス 8 を返す。<br/>
        /// Returns match index 8 when the ninth of nine search values matches on the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512NinthSearchValueMatches_ReturnsMatchIndexEight()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(200, "v8", 130);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("v0", "v1", "v2", "v3", "v4", "v5", "v6", "v7", "v8");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(130, index);
            Assert.Equal(8, matchIndex);
        }

        /// <summary>
        /// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/> と
        /// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/> を一時的に書き換えて
        /// <c>YuuSaku.Text.Utf8String.IndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> を実行し、必ず元の値へ復元する。<br/>
        /// Temporarily overwrites <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/> and
        /// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/>, runs
        /// <c>YuuSaku.Text.Utf8String.IndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c>, and always restores
        /// the original values so a specific SIMD scan path is exercised.
        /// </summary>
        /// <param name="source">The UTF-8 data to search. <br/>
        /// 検索対象の UTF-8 データ。</param>
        /// <param name="searchValues">The search values to look for. <br/>
        /// 検索する値の集合。</param>
        /// <param name="is256Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/> に設定する値。</param>
        /// <param name="is512Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/>. <br/>
        /// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/> に設定する値。</param>
        /// <returns>The returned offset and matched search value index. <br/>
        /// 返された位置と一致した検索値のインデックス。</returns>
        private static (int Index, int MatchIndex) IndexOfAnyWithFlags(Utf8StringSpan source, Utf8SearchValues searchValues, bool is256Supported, bool is512Supported)
        {
            bool originalIs256Supported = YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported;
            bool originalIs512Supported = YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported;
            try
            {
                YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported = is256Supported;
                YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported = is512Supported;
                int index = YuuSaku.Text.Utf8String.IndexOfAny(source, searchValues, out int matchIndex);
                return (index, matchIndex);
            }
            finally
            {
                YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported = originalIs256Supported;
                YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported = originalIs512Supported;
            }
        }

        // ------------------------------------------------------------------
        // 境界値: is512Supported = false, is256Supported = true -> IndexOfAnyVector256 (64 / 96 バイト目境界)
        // Boundary: is512Supported = false, is256Supported = true -> IndexOfAnyVector256 (64 and 96 byte boundaries)
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - Vector256 経路で 64 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 64 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchEndsAtByte64Boundary_ReturnsOffset62()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 62);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で検索値が 64 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 64 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStraddlesByte64Boundary_ReturnsOffset63()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 63);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(63, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 64 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 64 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStartsAfterByte64Boundary_ReturnsOffset64()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 64);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(64, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 96 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 96 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchEndsAtByte96Boundary_ReturnsOffset94()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 94);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(94, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で検索値が 96 バイト目境界をまたぐ場合、その位置を返す。<br/>
        /// Returns the offset when the search value straddles the 96 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStraddlesByte96Boundary_ReturnsOffset95()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 95);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(95, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 96 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 96 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStartsAfterByte96Boundary_ReturnsOffset96()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 96);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(96, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で残りが 16 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector256 path matches only inside a tail shorter than 16 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256TailShorterThanVector128_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qz", 38);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(38, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で残りが 16 バイト以上 32 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector256 path matches only inside a tail of at least 16 but less than 32 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256TailBetweenVector128AndVector256_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(48, "Qz", 40);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(40, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 96 バイト中に検索値が存在しない場合、-1 を返す。<br/>
        /// Returns -1 when the Vector256 path scans 96 bytes without finding any search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256NoMatchIn96Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(96);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 境界値: is512Supported = false, is256Supported = false -> IndexOfAnyVector128 (48 / 64 バイト目境界)
        // Boundary: both flags false -> IndexOfAnyVector128 (48 and 64 byte boundaries)
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - Vector128 経路で 48 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 48 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchEndsAtByte48Boundary_ReturnsOffset46()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 46);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(46, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で検索値が 48 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 48 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStraddlesByte48Boundary_ReturnsOffset47()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 47);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(47, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 48 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 48 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStartsAfterByte48Boundary_ReturnsOffset48()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 48);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(48, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 64 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 64 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchEndsAtByte64Boundary_ReturnsOffset62()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(96, "Qz", 62);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で検索値が 64 バイト目境界をまたぐ場合、その位置を返す。<br/>
        /// Returns the offset when the search value straddles the 64 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStraddlesByte64Boundary_ReturnsOffset63()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(96, "Qz", 63);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(63, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 64 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 64 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStartsAfterByte64Boundary_ReturnsOffset64()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(96, "Qz", 64);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(64, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で残りが 16 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector128 path matches only inside a tail shorter than 16 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128TailShorterThanVector128_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(36, "Qz", 34);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(34, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 64 バイト中に検索値が存在しない場合、-1 を返す。<br/>
        /// Returns -1 when the Vector128 path scans 64 bytes without finding any search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128NoMatchIn64Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(64);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }
#endif

        // ------------------------------------------------------------------
        // 境界値: source.Length < 32 かつ検索値 16 個以下 -> IndexOfAnyShort (チャンク単位の SIMD 不使用)
        // Boundary: source.Length < 32 with at most 16 search values -> IndexOfAnyShort (no chunked SIMD)
        // 注: IndexOfAnyShort は先頭バイトを 16 バイトの Vector128 にロードして 1 バイトずつ比較するため、
        //     検索値が 17 個を超えると IndexOfAnyHelper 経路になる。
        // Note: IndexOfAnyShort compares one byte at a time against a 16 byte Vector128 of start bytes, so a set of
        //       more than 16 search values is routed to the IndexOfAnyHelper path instead.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で 16 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match just before the 16 byte boundary of a 31 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathMatchBeforeByte16Boundary_ReturnsOffset15()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 15);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(15, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で 16 バイト目境界から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly at the 16 byte boundary of a 31 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathMatchAtByte16Boundary_ReturnsOffset16()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 16);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(16, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で末尾から 2 バイト目に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the last possible position of a 31 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathMatchAtLastPositionOf31ByteSource_ReturnsOffset29()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 29);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(29, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースで検索値が 16 個（IndexOfAnyShort が扱える上限）で 16 番目が一致する場合、インデックス 15 を返す。<br/>
        /// Returns match index 15 when a 31 byte source matches the sixteenth of sixteen search values, the maximum the short path accepts.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathSixteenthSearchValueMatches_ReturnsMatchIndexFifteen()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "w15#", 20);
            var span = new Utf8StringSpan(source);
            string[] values = new string[16];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(20, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 4 バイトのソースと 2 個以下の検索値で末尾に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the end of a 4 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathFourByteSourceMatchesAtEnd_ReturnsOffset2()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(4, "Qz", 2);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(2, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 3 バイトのソースと 2 個以下の検索値で中央に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match in the middle of a 3 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathThreeByteSourceMatchesInMiddle_ReturnsOffset1()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(3, "Qz", 1);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(1, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で一致が一切ない場合、-1 を返す。<br/>
        /// Returns -1 when a 31 byte source yields no match for any of the two search values on the short path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathNoMatchIn31Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(31);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 境界値: IndexOfAnyHelper を使うかの切り替え (32 バイト / 検索値 16 個)
        // Boundary: switching to IndexOfAnyHelper (32 bytes / 16 search values)
        // 組み合わせ: (32 バイト, 16 個) -> Helper / (31 バイト, 17 個) -> Helper / (31 バイト, 16 個) -> Short
        // Combinations: (32 bytes, 16 values) -> Helper / (31 bytes, 17 values) -> Helper / (31 bytes, 16 values) -> Short
        // 経路の選択結果は公開 API からは直接観測できないため、境界の直前と直後で同じ正しい結果になることを確認する。
        // Path selection is not observable through the public API, so each test asserts the same correct result.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - ソース長がちょうど 32 バイトで検索値が 2 個の場合、IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path (not the short path) is selected when the source is exactly 32 bytes with two search values, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthExactly32WithTwoSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 30);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(30, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 31 バイトで検索値が 2 個の場合、IndexOfAnyShort 経路が選ばれて一致する。<br/>
        /// The short path is still selected at 31 bytes with two search values, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength31WithTwoSearchValues_UsesShortPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 29);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(29, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長がちょうど 32 バイトで検索値が短縮経路の上限の 16 個の場合、長さの条件で IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path is selected at exactly 32 bytes even when the set holds the 16 search values the short path could handle, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength32WithSixteenSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "w15#", 28);
            var span = new Utf8StringSpan(source);
            string[] values = new string[16];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(28, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 31 バイトで検索値が短縮経路の上限の 16 個の場合、どちらの条件も下回るため IndexOfAnyShort 経路が選ばれて一致する。<br/>
        /// The short path is selected at 31 bytes with exactly 16 search values because neither threshold is exceeded, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength31WithSixteenSearchValues_UsesShortPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "w15#", 27);
            var span = new Utf8StringSpan(source);
            string[] values = new string[16];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(27, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 31 バイトでも検索値が 17 個の場合、個数の条件で IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path is selected at 31 bytes when more than 16 search values are supplied, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength31WithSeventeenSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "w16#", 27);
            var span = new Utf8StringSpan(source);
            string[] values = new string[17];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(27, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 16 バイトと短くても検索値が 17 個の場合、IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path is selected for a 16 byte source when more than 16 search values are supplied, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength16WithSeventeenSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(16, "w16#", 12);
            var span = new Utf8StringSpan(source);
            string[] values = new string[17];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(12, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が <see cref="int.MaxValue"/> (2147483647 バイト) で検索値が 9 個の場合、末尾に置いた
        /// 7 番目の検索値の位置と一致インデックス 6 を返す。<br/>
        /// Returns the offset of the seventh search value at the end of an <see cref="int.MaxValue"/> (2147483647)
        /// byte source, together with match index 6.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxAnd7SearchValues_SeventhValueAtEnd_ReturnsOffsetBeforeEndAndMatchIndex6()
        {
            // Arrange
            const int length = int.MaxValue;
            using HugeUtf8StringSource hugeSource = new(length, SearchValueMarker(8), length - SearchValueLength);
            Utf8SearchValues searchValues = CreateGeneratedSearchValues(9);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(hugeSource.Span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(length - SearchValueLength, index);
            Assert.Equal(8, matchIndex);
        }

        #endregion

        #region internal static int IndexOfAny(Utf8StringSequence source, Utf8SearchValues searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 検索値がソースの先頭にある場合、位置 0 と一致した検索値のインデックス 0 を返す。<br/>
        /// Returns offset 0 and match index 0 when the search value is at the start of the source.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SingleSearchValueAtStart_ReturnsZeroAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 0);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(0, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 1 番目の検索値が 2 番目より先に一致する場合、その位置とインデックス 0 を返す。<br/>
        /// Returns the offset and match index 0 when the first search value matches before the second one.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_FirstSearchValueMatchesBeforeSecond_ReturnsIndexAndMatchIndexZero()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 10);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(10, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 2 番目の検索値が 1 番目より先に一致する場合、その位置とインデックス 1 を返す。<br/>
        /// Returns the offset and match index 1 when the second search value matches before the first one.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SecondSearchValueMatchesBeforeFirst_ReturnsIndexAndMatchIndexOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Zq", 4);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(4, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - マルチバイトの UTF-8 検索値が一致する場合、文字ではなくバイト単位の位置を返す。<br/>
        /// Returns a byte based (not character based) offset when a multi-byte UTF-8 search value matches.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_MultiByteUtf8SearchValueMatches_ReturnsByteOffsetAndMatchIndex()
        {
            // Arrange
            // "😀😁" は 8 バイト、"😂" は 4 バイトなので "😂" はバイト位置 8 に現れる。 / "😀😁" is 8 bytes, so the 4 byte "😂" starts at byte 8.
            byte[] source = Encoding.UTF8.GetBytes("😀😁😂😃");
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("😃", "😂");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(8, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値がソースの末尾に一致する場合、最後の一致位置を返す。<br/>
        /// Returns the last offset when the search value matches at the end of the source.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueAtEndOfSource_ReturnsLastOffsetAndMatchIndex()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qz", 38);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(38, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 2 つの検索値が同じ位置で一致する場合、集合内で先行する検索値のインデックスを返す。<br/>
        /// Returns the index of the earlier search value in the set when two search values match at the same position.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_TwoSearchValuesMatchSamePosition_ReturnsLowerMatchIndex()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qz", 12);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Q");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(12, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 先頭バイトが同じで後続が異なる検索値のうち、完全に一致する方のインデックスを返す。<br/>
        /// Among search values sharing the same first byte, returns the index of the one that matches completely.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SameStartByteDifferentTail_ReturnsIndexOfFullyMatchingSearchValue()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qy", 20);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qx", "Qy", "Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(20, index);
            Assert.Equal(1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 9 個（チャンク 2 個目）で 9 番目が一致する場合、インデックス 8 を返す。<br/>
        /// Returns match index 8 when the set holds nine search values (two chunks) and the ninth one matches.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_NinthSearchValueMatches_ReturnsMatchIndexEight()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "v8", 40);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("v0", "v1", "v2", "v3", "v4", "v5", "v6", "v7", "v8");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(40, index);
            Assert.Equal(8, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 17 個（チャンク 3 個目）で 17 番目が一致する場合、インデックス 16 を返す。<br/>
        /// Returns match index 16 when the set holds seventeen search values (three chunks) and the seventeenth one matches.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SeventeenthSearchValueMatches_ReturnsMatchIndexSixteen()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(80, "w16#", 55);
            var sequence = new Utf8StringSequence(source);
            string[] values = new string[17];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(55, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - SIMD サポートフラグを変更しない既定構成でも一致位置とインデックスを正しく返す。<br/>
        /// Returns the correct offset and match index with the default hardware capability flags.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_DefaultHardwareFlags_MatchIsFound()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(200, "Qz", 137);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Zq", "Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(137, index);
            Assert.Equal(1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 否定系 / Negative cases
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 長いソースに検索値が一切存在しない場合、-1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 and match index -1 when the long source contains none of the search values.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_NoOccurrenceInLongSource_ReturnsMinusOneAndMatchIndexMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(256);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 空のソースを検索した場合、-1 と一致インデックス -1 を返す。<br/>
        /// Returns -1 and match index -1 when the source is empty.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_EmptySource_ReturnsMinusOneAndMatchIndexMinusOne()
        {
            // Arrange
            var sequence = new Utf8StringSequence(Array.Empty<byte>());
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値の先頭バイトだけが一致し全体が一致しない場合、-1 を返す。<br/>
        /// Returns -1 when only the first byte of the search value matches and the whole value does not.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_OnlyFirstByteOfSearchValueMatches_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Q", 5);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値がソース末尾からはみ出す位置でしか一致しない場合、-1 を返す。<br/>
        /// Returns -1 when the search value only matches at a position that overruns the end of the source.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SearchValueExtendsPastEndOfSource_ReturnsMinusOne()
        {
            // Arrange
            // "Qz" の先頭 'Q' は最後のバイト（39 番目）に存在するが、後続の 'z' がない。 / 'Q' of "Qz" sits at the last byte (39) and no 'z' follows it.
            byte[] source = CreateSourceWithMarker(40, "Q", 39);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが検索値より短い場合、-1 を返す。<br/>
        /// Returns -1 when the source is shorter than the search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceShorterThanSearchValue_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = Encoding.UTF8.GetBytes("QzQ");
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("QzQzQz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 完全一致しない候補ヒットを通過した後に現れる一致位置を返す。<br/>
        /// Returns the offset of the real match that appears after candidate hits which fail full verification.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_MatchFollowsFailedCandidates_ReturnsRealMatchOffset()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(80);
            source[3] = (byte)'Q';
            source[31] = (byte)'Q';
            CreateSourceWithMarker(2, "Qz", 0).CopyTo(source, 60);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(60, index);
            Assert.Equal(0, matchIndex);
        }

        // ------------------------------------------------------------------
        // 異常系 / Exception cases
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 検索値を 0 個で作成しようとすると <see cref="ArgumentOutOfRangeException"/> になる。<br/>
        /// Building the search values with zero entries throws <see cref="ArgumentOutOfRangeException"/>.
        /// Since <see cref="Utf8SearchValues"/> never allows an empty set to be constructed, the
        /// <c>StartBytes.Length &lt;= 0</c> guard at the top of the method is unreachable through the public API.<br/>
        /// <see cref="Utf8SearchValues"/> は空の集合を作成できないため、メソッド冒頭の
        /// <c>StartBytes.Length &lt;= 0</c> ガードは公開 API 経由では到達不能である。
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_EmptySearchValuesSet_ThrowsArgumentOutOfRangeException()
        {
            // Arrange / Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(Array.Empty<Utf8StringMemory>()));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        /// <summary>
        /// IndexOfAny - 長さ 0 の検索値を指定すると <see cref="ArgumentOutOfRangeException"/> になる。<br/>
        /// Specifying a search value whose length is zero throws <see cref="ArgumentOutOfRangeException"/>.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ZeroLengthSearchValue_ThrowsArgumentOutOfRangeException()
        {
            // Arrange / Act
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(new Utf8StringMemory(Array.Empty<byte>())));

            // Assert
            Assert.Equal("values", exception.ParamName);
        }

        /// <summary>
        /// IndexOfAny - 検索値に null を指定すると <see cref="NullReferenceException"/> になる。<br/>
        /// Passing null as the search values throws <see cref="NullReferenceException"/>.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_NullSearchValues_ThrowsNullReferenceException()
        {
            // Arrange / Act / Assert
            // 検索値に null を渡すことのみが失敗因子となるよう、シーケンスはラムダ内で生成する。 / The sequence is created inside the lambda so that the null search values are the only failure point.
            Assert.Throws<NullReferenceException>(() => YuuSaku.Text.Utf8String.IndexOfAny(new Utf8StringSequence(CreateSourceWithoutMarker(32)), (Utf8SearchValues)null!, out _));
        }

        #if DEBUG
        // ------------------------------------------------------------------
        // 境界値: is512Supported = true -> IndexOfAnyVector512 (64 / 128 バイト目境界)
        // Boundary: is512Supported = true -> IndexOfAnyVector512 (64 and 128 byte boundaries)
        // ソースは 32 バイト以上で IndexOfAnyHelper 経路になるため、すべての境界テストは 32 バイト以上を使う。
        // Every boundary test uses at least 32 bytes so that the IndexOfAnyHelper path is selected.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 64 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 64 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchEndsAtByte64Boundary_ReturnsOffset62()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 62);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 64 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 64 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStartsAfterByte64Boundary_ReturnsOffset64()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 64);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(64, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 検索値が 64 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 64 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStraddlesByte64Boundary_ReturnsOffset63()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 63);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(63, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 128 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 128 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchEndsAtByte128Boundary_ReturnsOffset126()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(192, "Qz", 126);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(126, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で検索値が 128 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 128 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStraddlesByte128Boundary_ReturnsOffset127()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(192, "Qz", 127);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(127, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 128 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 128 byte boundary of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchStartsAfterByte128Boundary_ReturnsOffset128()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(192, "Qz", 128);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(128, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で残りが 16 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector512 path matches only inside a tail shorter than 16 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512TailShorterThanVector128_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(70, "Qz", 68);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(68, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で残りが 16 バイト以上 32 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector512 path matches only inside a tail of at least 16 but less than 32 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512TailBetweenVector128AndVector256_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(84, "Qz", 80);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(80, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 192 バイト中に検索値が存在しない場合、-1 を返す。<br/>
        /// Returns -1 when the Vector512 path scans 192 bytes without finding any search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512NoMatchIn192Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(192);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector512 経路で 9 個の検索値のうち 9 番目が一致する場合、インデックス 8 を返す。<br/>
        /// Returns match index 8 when the ninth of nine search values matches on the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector512NinthSearchValueMatches_ReturnsMatchIndexEight()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(200, "v8", 130);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("v0", "v1", "v2", "v3", "v4", "v5", "v6", "v7", "v8");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(130, index);
            Assert.Equal(8, matchIndex);
        }

        // ------------------------------------------------------------------
        // 境界値: is512Supported = false, is256Supported = true -> IndexOfAnyVector256 (64 / 96 バイト目境界)
        // Boundary: is512Supported = false, is256Supported = true -> IndexOfAnyVector256 (64 and 96 byte boundaries)
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - Vector256 経路で 64 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 64 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchEndsAtByte64Boundary_ReturnsOffset62()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 62);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で検索値が 64 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 64 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStraddlesByte64Boundary_ReturnsOffset63()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 63);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(63, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 64 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 64 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStartsAfterByte64Boundary_ReturnsOffset64()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 64);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(64, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 96 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 96 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchEndsAtByte96Boundary_ReturnsOffset94()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 94);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(94, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で検索値が 96 バイト目境界をまたぐ場合、その位置を返す。<br/>
        /// Returns the offset when the search value straddles the 96 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStraddlesByte96Boundary_ReturnsOffset95()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 95);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(95, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 96 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 96 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStartsAfterByte96Boundary_ReturnsOffset96()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 96);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(96, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で残りが 16 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector256 path matches only inside a tail shorter than 16 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256TailShorterThanVector128_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(40, "Qz", 38);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(38, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で残りが 16 バイト以上 32 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector256 path matches only inside a tail of at least 16 but less than 32 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256TailBetweenVector128AndVector256_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(48, "Qz", 40);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(40, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 96 バイト中に検索値が存在しない場合、-1 を返す。<br/>
        /// Returns -1 when the Vector256 path scans 96 bytes without finding any search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector256NoMatchIn96Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(96);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 境界値: is512Supported = false, is256Supported = false -> IndexOfAnyVector128 (48 / 64 バイト目境界)
        // Boundary: both flags false -> IndexOfAnyVector128 (48 and 64 byte boundaries)
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - Vector128 経路で 48 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 48 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchEndsAtByte48Boundary_ReturnsOffset46()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 46);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(46, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で検索値が 48 バイト目境界をまたぐ場合、チャンクをまたいだ検証が成功しその位置を返す。<br/>
        /// Returns the offset when the search value straddles the 48 byte boundary, proving the cross chunk verification works.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStraddlesByte48Boundary_ReturnsOffset47()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 47);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(47, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 48 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 48 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStartsAfterByte48Boundary_ReturnsOffset48()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 48);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(48, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 64 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 64 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchEndsAtByte64Boundary_ReturnsOffset62()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(96, "Qz", 62);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で検索値が 64 バイト目境界をまたぐ場合、その位置を返す。<br/>
        /// Returns the offset when the search value straddles the 64 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStraddlesByte64Boundary_ReturnsOffset63()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(96, "Qz", 63);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(63, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 64 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 64 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStartsAfterByte64Boundary_ReturnsOffset64()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(96, "Qz", 64);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(64, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で残りが 16 バイト未満の末尾のみで一致する場合、その位置を返す。<br/>
        /// Returns the offset when the Vector128 path matches only inside a tail shorter than 16 bytes.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128TailShorterThanVector128_ReturnsOffsetInTail()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(36, "Qz", 34);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(34, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 64 バイト中に検索値が存在しない場合、-1 を返す。<br/>
        /// Returns -1 when the Vector128 path scans 64 bytes without finding any search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_Vector128NoMatchIn64Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(64);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Q", "Z", "Qz", "Zq");

            // Act
            (long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }
#endif

        // ------------------------------------------------------------------
        // 境界値: source.Length < 32 かつ検索値 16 個以下 -> IndexOfAnyShort (チャンク単位の SIMD 不使用)
        // Boundary: source.Length < 32 with at most 16 search values -> IndexOfAnyShort (no chunked SIMD)
        // 注: IndexOfAnyShort は先頭バイトを 16 バイトの Vector128 にロードして 1 バイトずつ比較するため、
        //     検索値が 17 個を超えると IndexOfAnyHelper 経路になる。
        // Note: IndexOfAnyShort compares one byte at a time against a 16 byte Vector128 of start bytes, so a set of
        //       more than 16 search values is routed to the IndexOfAnyHelper path instead.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で 16 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match just before the 16 byte boundary of a 31 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathMatchBeforeByte16Boundary_ReturnsOffset15()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 15);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(15, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で 16 バイト目境界から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly at the 16 byte boundary of a 31 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathMatchAtByte16Boundary_ReturnsOffset16()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 16);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(16, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で末尾から 2 バイト目に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the last possible position of a 31 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathMatchAtLastPositionOf31ByteSource_ReturnsOffset29()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 29);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(29, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースで検索値が 16 個（IndexOfAnyShort が扱える上限）で 16 番目が一致する場合、インデックス 15 を返す。<br/>
        /// Returns match index 15 when a 31 byte source matches the sixteenth of sixteen search values, the maximum the short path accepts.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathSixteenthSearchValueMatches_ReturnsMatchIndexFifteen()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "w15#", 20);
            var sequence = new Utf8StringSequence(source);
            string[] values = new string[16];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(20, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 4 バイトのソースと 2 個以下の検索値で末尾に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the end of a 4 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathFourByteSourceMatchesAtEnd_ReturnsOffset2()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(4, "Qz", 2);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(2, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 3 バイトのソースと 2 個以下の検索値で中央に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match in the middle of a 3 byte source handled by IndexOfAnyShort.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathThreeByteSourceMatchesInMiddle_ReturnsOffset1()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(3, "Qz", 1);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(1, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 31 バイトのソースと 2 個の検索値で一致が一切ない場合、-1 を返す。<br/>
        /// Returns -1 when a 31 byte source yields no match for any of the two search values on the short path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathNoMatchIn31Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(31);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 境界値: IndexOfAnyHelper を使うかの切り替え (32 バイト / 検索値 16 個)
        // Boundary: switching to IndexOfAnyHelper (32 bytes / 16 search values)
        // 組み合わせ: (32 バイト, 16 個) -> Helper / (31 バイト, 17 個) -> Helper / (31 バイト, 16 個) -> Short
        // Combinations: (32 bytes, 16 values) -> Helper / (31 bytes, 17 values) -> Helper / (31 bytes, 16 values) -> Short
        // 経路の選択結果は公開 API からは直接観測できないため、境界の直前と直後で同じ正しい結果になることを確認する。
        // Path selection is not observable through the public API, so each test asserts the same correct result.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - ソース長がちょうど 32 バイトで検索値が 2 個の場合、IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path (not the short path) is selected when the source is exactly 32 bytes with two search values, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthExactly32WithTwoSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 30);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(30, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 31 バイトで検索値が 2 個の場合、IndexOfAnyShort 経路が選ばれて一致する。<br/>
        /// The short path is still selected at 31 bytes with two search values, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength31WithTwoSearchValues_UsesShortPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "Qz", 29);
            var sequence = new Utf8StringSequence(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(29, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長がちょうど 32 バイトで検索値が短縮経路の上限の 16 個の場合、長さの条件で IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path is selected at exactly 32 bytes even when the set holds the 16 search values the short path could handle, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength32WithSixteenSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "w15#", 28);
            var sequence = new Utf8StringSequence(source);
            string[] values = new string[16];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(28, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 31 バイトで検索値が短縮経路の上限の 16 個の場合、どちらの条件も下回るため IndexOfAnyShort 経路が選ばれて一致する。<br/>
        /// The short path is selected at 31 bytes with exactly 16 search values because neither threshold is exceeded, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength31WithSixteenSearchValues_UsesShortPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "w15#", 27);
            var sequence = new Utf8StringSequence(source);
            string[] values = new string[16];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(27, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 31 バイトでも検索値が 17 個の場合、個数の条件で IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path is selected at 31 bytes when more than 16 search values are supplied, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength31WithSeventeenSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(31, "w16#", 27);
            var sequence = new Utf8StringSequence(source);
            string[] values = new string[17];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(27, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 16 バイトと短くても検索値が 17 個の場合、IndexOfAnyHelper 経路が選ばれて一致する。<br/>
        /// The IndexOfAnyHelper path is selected for a 16 byte source when more than 16 search values are supplied, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength16WithSeventeenSearchValues_UsesHelperPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(16, "w16#", 12);
            var sequence = new Utf8StringSequence(source);
            string[] values = new string[17];
            for (int i = 0; i < values.Length; i++)
            {
                // 検索値が互いの前置文字列にならないよう末尾に '#' を付ける。 / Append '#' so no search value is a prefix of another.
                values[i] = "w" + i.ToString() + "#";
            }

            Utf8SearchValues searchValues = CreateSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(12, index);
            Assert.Equal(16, matchIndex);
        }

		// ------------------------------------------------------------------
		// シーケンス固有: 複数セグメントにまたがるソース / Sequence specific: multi-segment sources
		// Utf8StringSequence は ReadOnlySequence<byte> をラップするため、検索値がセグメント境界をまたいでも一致しなければならない。
		// A Utf8StringSequence wraps a ReadOnlySequence<byte>, so a search value must still match when it straddles a segment boundary.
		// ------------------------------------------------------------------

		/// <summary>
		/// IndexOfAny - 検索値が 2 つのセグメントの境界をまたぐ場合、シーケンス先頭からの位置を返す。<br/>
		/// Returns the offset from the start of the sequence when a search value straddles the boundary between two segments.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_MarkerStraddlesSegmentBoundary_ReturnsOffset38()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Qz", 38);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 39);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(38, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - 検索値が 2 番目のセグメント内にだけ存在する場合、シーケンス先頭からの位置を返す。<br/>
		/// Returns the offset from the start of the sequence when the search value exists only inside the second segment.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_MarkerInsideSecondSegment_ReturnsOffset50()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Qz", 50);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 20);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(50, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - 32 バイト未満の複数セグメント ソースでは IndexOfAnyShort 経路でもセグメントを跨いだ一致が成立する。<br/>
		/// A source shorter than 32 bytes uses the IndexOfAnyShort path, which must still match across segment boundaries after copying.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_ShortPathSegmentedSource_ReturnsOffset10()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(24, "Qz", 10);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 12);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(10, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - 空の先頭セグメントを持つシーケンスでも正しい位置とインデックスを返す。<br/>
		/// Returns the correct offset and match index for a sequence whose first segment is empty.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_EmptyLeadingSegment_ReturnsOffset5()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(32, "Qz", 5);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 0, 16);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(5, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - 64 バイト目のチャンク境界とセグメント境界の両方をまたぐ検索値でも正しい位置を返す。<br/>
		/// Returns the correct offset when a search value straddles both the 64 byte chunk boundary and a segment boundary.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_MarkerStraddlesChunkAndSegmentBoundary_ReturnsOffset62()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(128, "Qz", 62);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 63);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(62, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - どの検索値も含まれない複数セグメントのソースでは -1 と -1 を返す。<br/>
		/// Returns -1 and -1 for a multi-segment source that contains none of the search values.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SegmentedSourceWithoutMatch_ReturnsMinusOne()
		{
			// Arrange
			byte[] source = CreateSourceWithoutMarker(96);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 10, 40);
			Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq");

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(-1, index);
			Assert.Equal(-1, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - 最後のセグメントの末尾で検索値の先頭バイトだけ一致する場合は -1 を返す。<br/>
		/// Returns -1 when only the first byte of a search value matches at the very end of the last segment.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_FirstByteAtSequenceEnd_ReturnsMinusOne()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Q", 63);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 48);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

			// Act
			long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(-1, index);
			Assert.Equal(-1, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - セグメントが 63 バイトと 1 バイトの 2 つからなり、1 バイトの検索値が最後のセグメントの末尾に
		/// だけ存在する場合、その位置と一致インデックス 0 を返す。<br/>
		/// Returns the offset and match index 0 when the source is made of a 63 byte segment and a 1 byte segment and a
		/// one byte search value exists only at the very end of the last segment.
		/// </summary>
		/// <remarks>
		/// ソース長が 64 バイトなので SIMD 経路が選ばれ、63 バイトのセグメントを走査した後に 1 バイトだけの最終セグメントへ
		/// 進む。最終セグメントに残るバイト数が検索値の長さとちょうど同じでも一致しなければならない。<br/>
		/// The 64 byte source selects the SIMD path, so the scan continues into the one byte final segment after the
		/// 63 byte segment. The search value must still match when the final segment holds exactly its remaining length.
		/// </remarks>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SegmentsOf63And1Bytes_OneByteValueAtSequenceEnd_ReturnsOffset63()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Q", 63);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 63);
			Utf8SearchValues searchValues = CreateSearchValues("Q");

			// Act
			long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(63, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - セグメントが 63 バイトと 1 バイトの 2 つからなり、2 バイトの検索値が最後のセグメント境界を
		/// またぐ場合、その位置と一致インデックス 0 を返す。<br/>
		/// Returns the offset and match index 0 when the source is made of a 63 byte segment and a 1 byte segment and a
		/// two byte search value straddles the boundary into the last segment.
		/// </summary>
		/// <remarks>
		/// 検索値の 1 バイト目は 63 バイトのセグメントの末尾に、2 バイト目は 1 バイトの最終セグメントに置かれる。<br/>
		/// The first byte of the search value sits at the end of the 63 byte segment while its second byte is the one
		/// byte final segment.
		/// </remarks>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SegmentsOf63And1Bytes_ValueStraddlesFinalSegmentBoundary_ReturnsOffset62()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Qz", 62);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 63);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

			// Act
			long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(62, index);
			Assert.Equal(0, matchIndex);
		}

#if DEBUG
		// ------------------------------------------------------------------
		// シーケンス固有: ハードウェアが対応していない場合の複数セグメント / Sequence specific: multi-segment sources on unsupported hardware
		// is512Supported と is256Supported を書き換えることで、このマシンが AVX2 や AVX512BW に対応していなくても
		// Vector256 経路と Vector128 経路のセグメント境界処理を同じ条件で検証できる。
		// Overwriting is512Supported and is256Supported exercises the Vector256 and Vector128 segment boundary handling
		// under the same conditions even when this machine does not accelerate AVX2 or AVX512BW.
		// ------------------------------------------------------------------

		/// <summary>
		/// IndexOfAny - is512Supported が false で is256Supported が true の Vector256 経路、セグメントが 63 バイトと
		/// 1 バイトの 2 つからなり、1 バイトの検索値が最後のセグメントの末尾にだけ存在する場合、その位置と一致インデックス 0 を返す。<br/>
		/// With the Vector256 path (<c>is512Supported</c> false and <c>is256Supported</c> true) and a source made of a
		/// 63 byte segment and a 1 byte segment, returns the offset and match index 0 for the one byte search value that
		/// exists only at the very end of the last segment.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SegmentsOf63And1BytesWithVector256_OneByteValueAtSequenceEnd_ReturnsOffset63()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Q", 63);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 63);
			Utf8SearchValues searchValues = CreateSearchValues("Q");

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

			// Assert
			Assert.Equal(63, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is512Supported が false で is256Supported が true の Vector256 経路、セグメントが 63 バイトと
		/// 1 バイトの 2 つからなり、2 バイトの検索値が最後のセグメント境界をまたぐ場合、その位置と一致インデックス 0 を返す。<br/>
		/// With the Vector256 path (<c>is512Supported</c> false and <c>is256Supported</c> true) and a source made of a
		/// 63 byte segment and a 1 byte segment, returns the offset and match index 0 for the two byte search value that
		/// straddles the boundary into the last segment.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SegmentsOf63And1BytesWithVector256_ValueStraddlesFinalSegmentBoundary_ReturnsOffset62()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Qz", 62);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 63);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

			// Assert
			Assert.Equal(62, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is512Supported と is256Supported がどちらも false の Vector128 経路、セグメントが 63 バイトと
		/// 1 バイトの 2 つからなり、1 バイトの検索値が最後のセグメントの末尾にだけ存在する場合、その位置と一致インデックス 0 を返す。<br/>
		/// With the Vector128 path (<c>is512Supported</c> and <c>is256Supported</c> both false) and a source made of a
		/// 63 byte segment and a 1 byte segment, returns the offset and match index 0 for the one byte search value that
		/// exists only at the very end of the last segment.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SegmentsOf63And1BytesWithVector128_OneByteValueAtSequenceEnd_ReturnsOffset63()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Q", 63);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 63);
			Utf8SearchValues searchValues = CreateSearchValues("Q");

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

			// Assert
			Assert.Equal(63, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is512Supported と is256Supported がどちらも false の Vector128 経路、セグメントが 63 バイトと
		/// 1 バイトの 2 つからなり、2 バイトの検索値が最後のセグメント境界をまたぐ場合、その位置と一致インデックス 0 を返す。<br/>
		/// With the Vector128 path (<c>is512Supported</c> and <c>is256Supported</c> both false) and a source made of a
		/// 63 byte segment and a 1 byte segment, returns the offset and match index 0 for the two byte search value that
		/// straddles the boundary into the last segment.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SegmentsOf63And1BytesWithVector128_ValueStraddlesFinalSegmentBoundary_ReturnsOffset62()
		{
			// Arrange
			byte[] source = CreateSourceWithMarker(64, "Qz", 62);
			Utf8StringSequence sequence = CreateSegmentedSequence(source, 63);
			Utf8SearchValues searchValues = CreateSearchValues("Qz");

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

			// Assert
			Assert.Equal(62, index);
			Assert.Equal(0, matchIndex);
		}
#endif

		// ------------------------------------------------------------------
		// 境界値: int.MaxValue を超える長さ / Boundary: sources longer than int.MaxValue
		// シーケンス経路は 1 回に Vector の幅ぶんだけ進めるため、2 GB 超のソースではインデックスが int を超える。
		// The sequence path advances one vector width per iteration, so the running index exceeds int on a 2 GB source.
		// 2147483648 は 16・32・64 のいずれでも割り切れるため、+16/+32/+64 は末尾の部分チャンク内に、
		// +17/+33/+65 は末尾の部分チャンクと 1 バイトの最終チャンクをまたぐ位置にマーカーが置かれる。
		// 2147483648 is divisible by 16, 32 and 64, so +16/+32/+64 keep the marker inside the trailing partial chunk while
		// +17/+33/+65 place it across the boundary between that chunk and the final one byte chunk.
		// ------------------------------------------------------------------

		/// <summary>
		/// IndexOfAny - ソース長が <see cref="int.MaxValue"/> (2147483647 バイト) で末尾 2 バイトに検索値がある場合、
		/// 最後の部分チャンク内のその位置を返す。<br/>
		/// Returns the offset inside the final partial chunk when the source is exactly <see cref="int.MaxValue"/>
		/// (2147483647) bytes long and the search value occupies its last two bytes.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32Max_MarkerAtEnd_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483647L;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - ソース長が <see cref="int.MaxValue"/> より 1 バイト多い 2147483648 バイトで末尾 2 バイトに検索値がある場合、
		/// 部分チャンクを作らずに最後まで走査してその位置を返す。<br/>
		/// Returns the offset of the last two bytes when the source is 2147483648 bytes, one byte more than
		/// <see cref="int.MaxValue"/>, so that the scan finishes on a full chunk without a trailing partial chunk.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxPlusOne_MarkerAtEnd_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483648L;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}

#if DEBUG
		/// <summary>
		/// IndexOfAny - is256Supported と is512Supported が false の Vector128 経路で、ソース長が 2147483648+16 バイトの場合、
		/// 16 バイトの末尾部分チャンク内のその位置を返す。<br/>
		/// With the Vector128 path (<c>is256Supported</c> and <c>is512Supported</c> both false) and a source of
		/// 2147483648+16 bytes, returns the offset held entirely inside the 16 byte trailing partial chunk.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxPlus16WithVector128_MarkerAtEndOfTailChunk_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483648L + 16;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is256Supported と is512Supported が false の Vector128 経路で、ソース長が 2147483648+17 バイトの場合、
		/// 16 バイトのチャンクと 1 バイトの最終チャンクをまたぐ検索値の位置を返す。<br/>
		/// With the Vector128 path and a source of 2147483648+17 bytes, returns the offset of the search value that
		/// straddles the 16 byte chunk and the final one byte chunk.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxPlus17WithVector128_MarkerStraddlesTailChunkBoundary_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483648L + 17;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: false, is512Supported: false);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is256Supported が true の Vector256 経路で、ソース長が 2147483648+32 バイトの場合、
		/// 32 バイトの末尾部分チャンク内のその位置を返す。<br/>
		/// With the Vector256 path (<c>is256Supported</c> true) and a source of 2147483648+32 bytes, returns the offset
		/// held entirely inside the 32 byte trailing partial chunk.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxPlus32WithVector256_MarkerAtEndOfTailChunk_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483648L + 32;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is256Supported が true の Vector256 経路で、ソース長が 2147483648+33 バイトの場合、
		/// 32 バイトのチャンクと 1 バイトの最終チャンクをまたぐ検索値の位置を返す。<br/>
		/// With the Vector256 path and a source of 2147483648+33 bytes, returns the offset of the search value that
		/// straddles the 32 byte chunk and the final one byte chunk.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxPlus33WithVector256_MarkerStraddlesTailChunkBoundary_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483648L + 33;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: false);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is512Supported が true の Vector512 経路で、ソース長が 2147483648+64 バイトの場合、
		/// 64 バイトの末尾部分チャンク内のその位置を返す。<br/>
		/// With the Vector512 path (<c>is512Supported</c> true) and a source of 2147483648+64 bytes, returns the offset
		/// held entirely inside the 64 byte trailing partial chunk.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxPlus64WithVector512_MarkerAtEndOfTailChunk_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483648L + 64;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}

		/// <summary>
		/// IndexOfAny - is512Supported が true の Vector512 経路で、ソース長が 2147483648+65 バイトの場合、
		/// 64 バイトのチャンクと 1 バイトの最終チャンクをまたぐ検索値の位置を返す。<br/>
		/// With the Vector512 path and a source of 2147483648+65 bytes, returns the offset of the search value that
		/// straddles the 64 byte chunk and the final one byte chunk.
		/// </summary>
		[Fact]
		public void IndexOfAny_Utf8StringSequenceAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthIsInt32MaxPlus65WithVector512_MarkerStraddlesTailChunkBoundary_ReturnsOffsetBeforeEnd()
		{
			// Arrange
			const long length = 2147483648L + 65;
			Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, HugeMarker, length - HugeMarkerLength);
			Utf8SearchValues searchValues = CreateSearchValues(HugeMarker);

			// Act
			(long index, int matchIndex) = IndexOfAnyWithFlags(sequence, searchValues, is256Supported: true, is512Supported: true);

			// Assert
			Assert.Equal(length - HugeMarkerLength, index);
			Assert.Equal(0, matchIndex);
		}
#endif
		#endregion

        #region internal static long IndexOfAny(Utf8StringSequence source, in ConcatenateUtf8Strings searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ディスパッチャは source.Length >= 64 または検索値が 16 個を超えるときのみ IndexOfAnyHelper (SIMD) を使い、
        // どちらも下回るときは IndexOfAnyShort (Vector128) を使う。
        // The dispatcher uses IndexOfAnyHelper (SIMD) only when source.Length >= 64 or the search value count is
        // greater than 16, and the IndexOfAnyShort (Vector128) path otherwise.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値が 16 個の場合、64 バイト閾値により SIMD 経路が選ばれ、末尾に置いた
        /// 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value placed at the end of a 64 byte source, together with match
        /// index 15, when the SIMD path is selected because the source length reaches the 64 byte threshold.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLength64And16SearchValues_SixteenthValueAtEnd_ReturnsOffset62AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(15), 62);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値が 17 個の場合、先頭バイトが 8 個ずつの 3 チャンクになり、
        /// 3 チャンク目にある 17 番目の検索値の位置と一致インデックス 16 を返す。<br/>
        /// Returns the offset of the seventeenth search value, together with match index 16, when the set holds 17
        /// values so the start bytes span three chunks of eight.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLength64And17SearchValues_SeventeenthValueAtEnd_ReturnsOffset62AndMatchIndex16()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(17);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(16), 62);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 63 バイト（64 バイト閾値より 1 少ない）で検索値が 16 個の場合、IndexOfAnyShort 経路で
        /// 末尾に置いた 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value at the end of a 63 byte source, together with match index
        /// 15, when the source stays below the 64 byte threshold so the IndexOfAnyShort path is used.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLength63And16SearchValues_SixteenthValueAtEnd_ReturnsOffset61AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(63, SearchValueMarker(15), 61);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(61, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が <see cref="int.MaxValue"/> (2147483647 バイト) で検索値が 9 個の場合、末尾に置いた
        /// 7 番目の検索値の位置と一致インデックス 6 を返す。<br/>
        /// Returns the offset of the seventh search value at the end of an <see cref="int.MaxValue"/> (2147483647)
        /// byte source, together with match index 6.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLengthIsInt32MaxAnd7SearchValues_SeventhValueAtEnd_ReturnsOffsetBeforeEndAndMatchIndex6()
        {
            // Arrange
            const long length = 2147483647L;
            byte[][] values = CreateSearchValueBuffers(9);
            Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, SearchValueMarker(8), length - SearchValueLength);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(length - SearchValueLength, index);
            Assert.Equal(8, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が <see cref="int.MaxValue"/> より 1 バイト多い 2147483648 バイトで検索値が 9 個の場合、
        /// 末尾に置いた 7 番目の検索値の位置と一致インデックス 6 を返す。<br/>
        /// Returns the offset of the seventh search value at the end of a 2147483648 byte source, which is one byte
        /// longer than <see cref="int.MaxValue"/>, together with match index 6.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLengthExceedsInt32MaxAnd7SearchValues_SeventhValueAtEnd_ReturnsOffsetBeforeEndAndMatchIndex6()
        {
            // Arrange
            const long length = 2147483648L;
            byte[][] values = CreateSearchValueBuffers(9);
            Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, SearchValueMarker(8), length - SearchValueLength);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(length - SearchValueLength, index);
            Assert.Equal(8, matchIndex);
        }

        #endregion

        #region internal static long IndexOfAny(Utf8StringSequence source, scoped in Utf8StringMultiSpan searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ディスパッチャは source.Length >= 64 のときのみ IndexOfAnyHelper (SIMD) を使い、下回るときは
        // IndexOfAnyShort (Vector128) を使う。
        // The dispatcher uses IndexOfAnyHelper (SIMD) only when source.Length >= 64 and IndexOfAnyShort otherwise.
        // 検索値を保持する Utf8StringMultiSpan は 16 個までしかスパンを持てないため、検索値の個数は 16 が上限。
        // The Utf8StringMultiSpan container holds at most sixteen spans, so sixteen is the maximum search value count.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値が 16 個の場合、64 バイト閾値により SIMD 経路が選ばれ、末尾に置いた
        /// 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value placed at the end of a 64 byte source, together with match
        /// index 15, when the SIMD path is selected because the source length reaches the 64 byte threshold.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLength64And16SearchValues_SixteenthValueAtEnd_ReturnsOffset62AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(15), 62);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8]),
                new Utf8StringSpan(values[9]),
                new Utf8StringSpan(values[10]),
                new Utf8StringSpan(values[11]),
                new Utf8StringSpan(values[12]),
                new Utf8StringSpan(values[13]),
                new Utf8StringSpan(values[14]),
                new Utf8StringSpan(values[15])
            );

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値がコンテナの上限である 16 個の場合、16 本の先頭バイトすべてが
        /// Vector128 のレーンを埋めた状態で中央に置いた 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value placed in the middle of a 64 byte source, together with
        /// match index 15, with all sixteen Vector128 lanes occupied by a start byte.
        /// </summary>
        /// <remarks>
        /// 「検索値が 17 個」のケースは、<see cref="Utf8StringMultiSpan"/> のコンストラクタが 16 個までのスパンしか
        /// 受け付けないためこのオーバーロードでは構成できない。代わりにコンテナの上限である 16 個で置き換えている。
        /// The "seventeen search values" case cannot be built for this overload because every
        /// <see cref="Utf8StringMultiSpan"/> constructor accepts at most sixteen spans, so the container maximum of
        /// sixteen is used instead.
        /// </remarks>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLength64AndContainerMaximum16SearchValues_SixteenthValueInMiddle_ReturnsOffset40AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(15), 40);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8]),
                new Utf8StringSpan(values[9]),
                new Utf8StringSpan(values[10]),
                new Utf8StringSpan(values[11]),
                new Utf8StringSpan(values[12]),
                new Utf8StringSpan(values[13]),
                new Utf8StringSpan(values[14]),
                new Utf8StringSpan(values[15])
            );

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(40, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 63 バイト（64 バイト閾値より 1 少ない）で検索値が 16 個の場合、IndexOfAnyShort 経路で
        /// 末尾に置いた 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value at the end of a 63 byte source, together with match index
        /// 15, when the source stays below the 64 byte threshold so the IndexOfAnyShort path is used.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLength63And16SearchValues_SixteenthValueAtEnd_ReturnsOffset61AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(63, SearchValueMarker(15), 61);
            Utf8StringSequence sequence = new Utf8StringSequence(source);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8]),
                new Utf8StringSpan(values[9]),
                new Utf8StringSpan(values[10]),
                new Utf8StringSpan(values[11]),
                new Utf8StringSpan(values[12]),
                new Utf8StringSpan(values[13]),
                new Utf8StringSpan(values[14]),
                new Utf8StringSpan(values[15])
            );

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(61, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が <see cref="int.MaxValue"/> (2147483647 バイト) で検索値が 9 個の場合、末尾に置いた
        /// 7 番目の検索値の位置と一致インデックス 6 を返す。<br/>
        /// Returns the offset of the seventh search value at the end of an <see cref="int.MaxValue"/> (2147483647)
        /// byte source, together with match index 6.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLengthIsInt32MaxAnd7SearchValues_SeventhValueAtEnd_ReturnsOffsetBeforeEndAndMatchIndex6()
        {
            // Arrange
            const long length = 2147483647L;
            byte[][] values = CreateSearchValueBuffers(9);
            Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, SearchValueMarker(8), length - SearchValueLength);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8])
            );

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(length - SearchValueLength, index);
            Assert.Equal(8, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が <see cref="int.MaxValue"/> より 1 バイト多い 2147483648 バイトで検索値が 9 個の場合、
        /// 末尾に置いた 7 番目の検索値の位置と一致インデックス 6 を返す。<br/>
        /// Returns the offset of the seventh search value at the end of a 2147483648 byte source, which is one byte
        /// longer than <see cref="int.MaxValue"/>, together with match index 6.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSequenceAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLengthExceedsInt32MaxAnd7SearchValues_SeventhValueAtEnd_ReturnsOffsetBeforeEndAndMatchIndex6()
        {
            // Arrange
            const long length = 2147483648L;
            byte[][] values = CreateSearchValueBuffers(9);
            Utf8StringSequence sequence = CreateHugeSequenceWithMarker(length, SearchValueMarker(8), length - SearchValueLength);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8])
            );

            // Act
            long index = YuuSaku.Text.Utf8String.IndexOfAny(sequence, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(length - SearchValueLength, index);
            Assert.Equal(8, matchIndex);
        }

        #endregion

        #region internal static int IndexOfAny(Utf8StringSpan source, in ConcatenateUtf8Strings searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ディスパッチャは source.Length >= 64 または検索値が 16 個を超えるときのみ IndexOfAnyHelper (SIMD) を使い、
        // どちらも下回るときは IndexOfAnyShort (Vector128) を使う。
        // The dispatcher uses IndexOfAnyHelper (SIMD) only when source.Length >= 64 or when more than 16 search values
        // are supplied, and IndexOfAnyShort (Vector128) while both stay below those thresholds.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値が 16 個の場合、64 バイト閾値により SIMD 経路が選ばれ、末尾に置いた
        /// 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value placed at the end of a 64 byte source, together with match
        /// index 15, when the SIMD path is selected because the source length reaches the 64 byte threshold.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLength64And16SearchValues_SixteenthValueAtEnd_ReturnsOffset62AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(15), 62);
            var span = new Utf8StringSpan(source);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値が 17 個の場合、検索値の個数でも SIMD 経路が選ばれ、末尾に置いた
        /// 17 番目の検索値の位置と一致インデックス 16 を返す。<br/>
        /// Returns the offset of the seventeenth search value placed at the end of a 64 byte source, together with
        /// match index 16, when the search value count alone is also enough to select the SIMD path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLength64And17SearchValues_SeventeenthValueAtEnd_ReturnsOffset62AndMatchIndex16()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(17);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(16), 62);
            var span = new Utf8StringSpan(source);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(16, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 63 バイト（64 バイト閾値より 1 少ない）で検索値が 16 個の場合、IndexOfAnyShort 経路で
        /// 末尾に置いた 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value at the end of a 63 byte source, together with match index
        /// 15, when the source stays below the 64 byte threshold so the IndexOfAnyShort path is used.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLength63And16SearchValues_SixteenthValueAtEnd_ReturnsOffset61AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(63, SearchValueMarker(15), 61);
            var span = new Utf8StringSpan(source);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(values);

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(61, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が <see cref="int.MaxValue"/> (2147483647 バイト) で検索値が 9 個の場合、末尾に置いた
        /// 7 番目の検索値の位置と一致インデックス 6 を返す。<br/>
        /// Returns the offset of the seventh search value at the end of an <see cref="int.MaxValue"/> (2147483647)
        /// byte source, together with match index 6.
        /// </summary>
        /// <remarks>
        /// <see cref="Utf8StringSpan"/> は 1 つの連続した領域しか表せないため、<see cref="Utf8StringSequence"/> のように
        /// 共有バッファで長さを稼げず、ネイティブメモリ上に 2147483647 バイトを確保する。<br/>
        /// A <see cref="Utf8StringSpan"/> describes a single contiguous region only, so the length cannot be built from a
        /// shared filler buffer as a <see cref="Utf8StringSequence"/> does, and the 2147483647 bytes are allocated in
        /// native memory.
        /// </remarks>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndConcatenateUtf8StringsAndOutIntMatchIndex_SourceLengthIsInt32MaxAnd7SearchValues_SeventhValueAtEnd_ReturnsOffsetBeforeEndAndMatchIndex6()
        {
            // Arrange
            const int length = int.MaxValue;
            using HugeUtf8StringSource hugeSource = new(length, SearchValueMarker(8), length - SearchValueLength);
            ConcatenateUtf8Strings searchValues = CreateConcatenatedSearchValues(CreateSearchValueBuffers(9));

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(hugeSource.Span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(length - SearchValueLength, index);
            Assert.Equal(8, matchIndex);
        }

        #endregion

        #region internal static int IndexOfAny(Utf8StringSpan source, scoped in Utf8StringMultiSpan searchValues, out int matchIndex)

        // ------------------------------------------------------------------
        // 正常系 / Normal cases
        // ディスパッチャは source.Length >= 64 のときのみ IndexOfAnyHelper (SIMD) を使い、下回るときは
        // IndexOfAnyShort (Vector128) を使う。
        // The dispatcher uses IndexOfAnyHelper (SIMD) only when source.Length >= 64 and IndexOfAnyShort otherwise.
        // 検索値を保持する Utf8StringMultiSpan は 16 個までしかスパンを持てないため、検索値の個数は 16 が上限。
        // The Utf8StringMultiSpan container holds at most sixteen spans, so sixteen is the maximum search value count.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値が 16 個の場合、64 バイト閾値により SIMD 経路が選ばれ、末尾に置いた
        /// 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value placed at the end of a 64 byte source, together with match
        /// index 15, when the SIMD path is selected because the source length reaches the 64 byte threshold.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLength64And16SearchValues_SixteenthValueAtEnd_ReturnsOffset62AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(15), 62);
            var span = new Utf8StringSpan(source);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8]),
                new Utf8StringSpan(values[9]),
                new Utf8StringSpan(values[10]),
                new Utf8StringSpan(values[11]),
                new Utf8StringSpan(values[12]),
                new Utf8StringSpan(values[13]),
                new Utf8StringSpan(values[14]),
                new Utf8StringSpan(values[15])
            );

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(62, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 64 バイトで検索値がコンテナの上限である 16 個の場合、16 本の先頭バイトすべてが
        /// Vector128 のレーンを埋めた状態で中央に置いた 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value placed in the middle of a 64 byte source, together with
        /// match index 15, with all sixteen Vector128 lanes occupied by a start byte.
        /// </summary>
        /// <remarks>
        /// 「検索値が 17 個」のケースは、<see cref="Utf8StringMultiSpan"/> のコンストラクタが 16 個までのスパンしか
        /// 受け付けないためこのオーバーロードでは構成できない。代わりにコンテナの上限である 16 個で置き換えている。
        /// The "seventeen search values" case cannot be built for this overload because every
        /// <see cref="Utf8StringMultiSpan"/> constructor accepts at most sixteen spans, so the container maximum of
        /// sixteen is used instead.
        /// </remarks>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLength64AndContainerMaximum16SearchValues_SixteenthValueInMiddle_ReturnsOffset40AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(64, SearchValueMarker(15), 40);
            var span = new Utf8StringSpan(source);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8]),
                new Utf8StringSpan(values[9]),
                new Utf8StringSpan(values[10]),
                new Utf8StringSpan(values[11]),
                new Utf8StringSpan(values[12]),
                new Utf8StringSpan(values[13]),
                new Utf8StringSpan(values[14]),
                new Utf8StringSpan(values[15])
            );

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(40, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソースが 63 バイト（64 バイト閾値より 1 少ない）で検索値が 16 個の場合、IndexOfAnyShort 経路で
        /// 末尾に置いた 16 番目の検索値の位置と一致インデックス 15 を返す。<br/>
        /// Returns the offset of the sixteenth search value at the end of a 63 byte source, together with match index
        /// 15, when the source stays below the 64 byte threshold so the IndexOfAnyShort path is used.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLength63And16SearchValues_SixteenthValueAtEnd_ReturnsOffset61AndMatchIndex15()
        {
            // Arrange
            byte[][] values = CreateSearchValueBuffers(16);
            byte[] source = CreateSourceWithMarker(63, SearchValueMarker(15), 61);
            var span = new Utf8StringSpan(source);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8]),
                new Utf8StringSpan(values[9]),
                new Utf8StringSpan(values[10]),
                new Utf8StringSpan(values[11]),
                new Utf8StringSpan(values[12]),
                new Utf8StringSpan(values[13]),
                new Utf8StringSpan(values[14]),
                new Utf8StringSpan(values[15])
            );

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(61, index);
            Assert.Equal(15, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が <see cref="int.MaxValue"/> (2147483647 バイト) で検索値が 9 個の場合、末尾に置いた
        /// 7 番目の検索値の位置と一致インデックス 6 を返す。<br/>
        /// Returns the offset of the seventh search value at the end of an <see cref="int.MaxValue"/> (2147483647)
        /// byte source, together with match index 6.
        /// </summary>
        /// <remarks>
        /// <see cref="Utf8StringSpan"/> は 1 つの連続した領域しか表せないため、<see cref="Utf8StringSequence"/> のように
        /// 共有バッファで長さを稼げず、ネイティブメモリ上に 2147483647 バイトを確保する。<br/>
        /// A <see cref="Utf8StringSpan"/> describes a single contiguous region only, so the length cannot be built from a
        /// shared filler buffer as a <see cref="Utf8StringSequence"/> does, and the 2147483647 bytes are allocated in
        /// native memory.
        /// </remarks>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8StringMultiSpanAndOutIntMatchIndex_SourceLengthIsInt32MaxAnd7SearchValues_SeventhValueAtEnd_ReturnsOffsetBeforeEndAndMatchIndex6()
        {
            // Arrange
            const int length = int.MaxValue;
            using HugeUtf8StringSource hugeSource = new(length, SearchValueMarker(8), length - SearchValueLength);
            byte[][] values = CreateSearchValueBuffers(9);
            Utf8StringMultiSpan searchValues = new Utf8StringMultiSpan(
                new Utf8StringSpan(values[0]),
                new Utf8StringSpan(values[1]),
                new Utf8StringSpan(values[2]),
                new Utf8StringSpan(values[3]),
                new Utf8StringSpan(values[4]),
                new Utf8StringSpan(values[5]),
                new Utf8StringSpan(values[6]),
                new Utf8StringSpan(values[7]),
                new Utf8StringSpan(values[8])
            );

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(hugeSource.Span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(length - SearchValueLength, index);
            Assert.Equal(8, matchIndex);
        }

        #endregion

        #region Helper methods

        /// <summary>The second byte of every generated search value; it never occurs in a source filled with <see cref="FillByte"/>. / 生成する検索値の 2 バイト目。<see cref="FillByte"/> で埋めたソースには現れない。</summary>
        private const byte SearchValueTailByte = (byte)'z';

        /// <summary>The byte length of a single generated search value. / 生成する検索値 1 個のバイト長。</summary>
        private const int SearchValueLength = 2;

        /// <summary>
        /// <see cref="CreateSearchValueBuffers"/> が生成する検索値と同じ文字列を <paramref name="count"/> 個並べて
        /// <see cref="Utf8SearchValues"/> を作成する。<br/>
        /// Builds a <see cref="Utf8SearchValues"/> from the <paramref name="count"/> strings that
        /// <see cref="CreateSearchValueBuffers"/> would produce.
        /// </summary>
        /// <param name="count">The number of search values to create. / 生成する検索値の個数。</param>
        /// <returns>The constructed <see cref="Utf8SearchValues"/>. / 構築された <see cref="Utf8SearchValues"/>。</returns>
        private static Utf8SearchValues CreateGeneratedSearchValues(int count)
        {
            string[] values = new string[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = SearchValueMarker(i);
            }

            return CreateSearchValues(values);
        }

        /// <summary>
        /// 先頭バイトが互いに異なる 2 バイトの検索値を <paramref name="count"/> 個生成する。先頭バイトは 'A' からの
        /// 連番、2 バイト目は <see cref="SearchValueTailByte"/>。<br/>
        /// Creates <paramref name="count"/> two byte search values whose first bytes are consecutive letters starting
        /// from 'A' and whose second byte is <see cref="SearchValueTailByte"/>.
        /// </summary>
        /// <param name="count">The number of search values to create. / 生成する検索値の個数。</param>
        /// <returns>The buffer of each search value. / 各検索値のバッファ。</returns>
        private static byte[][] CreateSearchValueBuffers(int count)
        {
            byte[][] buffers = new byte[count][];
            for (int i = 0; i < count; i++)
            {
                buffers[i] = new[] { (byte)('A' + i), SearchValueTailByte };
            }

            return buffers;
        }

        /// <summary>
        /// <see cref="CreateSearchValueBuffers"/> が生成する <paramref name="valueIndex"/> 番目の検索値と同じ文字列を、
        /// ソースに埋め込むマーカーとして返す。<br/>
        /// Returns the string of the search value at <paramref name="valueIndex"/> so that it can be embedded in a
        /// source as the only value that matches.
        /// </summary>
        /// <param name="valueIndex">The zero based index of the search value. / 検索値の 0 から始まるインデックス。</param>
        /// <returns>The marker matching the search value. / 検索値に対応するマーカー。</returns>
        private static string SearchValueMarker(int valueIndex)
        {
            return new string(new[] { (char)('A' + valueIndex), (char)SearchValueTailByte });
        }

        /// <summary>
        /// 検索値のバッファから、連結済みの検索値を表す <see cref="ConcatenateUtf8Strings"/> を作成する。<br/>
        /// Builds the <see cref="ConcatenateUtf8Strings"/> that holds the search values concatenated into a scratch
        /// buffer.
        /// </summary>
        /// <param name="values">The buffer of each search value. / 各検索値のバッファ。</param>
        /// <returns>The concatenated search values. / 連結済みの検索値。</returns>
        private static ConcatenateUtf8Strings CreateConcatenatedSearchValues(byte[][] values)
        {
            Utf8StringMemory[] memories = new Utf8StringMemory[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                memories[i] = new Utf8StringMemory(values[i]);
            }

            byte[] buffer = new byte[ConcatenateUtf8Strings.GetBufferLength(memories)];
            return ConcatenateUtf8Strings.Create(memories, buffer);
        }


		/// <summary>
		/// ソースのバイト配列を指定したオフセットで分割し、複数のセグメントを持つ <see cref="Utf8StringSequence"/> を作成する。<br/>
		/// Splits the source byte array at the given offsets and creates a multi-segment <see cref="Utf8StringSequence"/>.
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

#if DEBUG
		/// <summary>
		/// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/> と
		/// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/> を一時的に書き換えて
		/// <c>YuuSaku.Text.Utf8String.IndexOfAny(Utf8StringSequence, Utf8SearchValues, out int)</c> を実行し、必ず元の値へ復元する。<br/>
		/// Temporarily overwrites <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/> and
		/// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/>, runs
		/// <c>YuuSaku.Text.Utf8String.IndexOfAny(Utf8StringSequence, Utf8SearchValues, out int)</c>, and always restores
		/// the original values so a specific SIMD scan path is exercised.
		/// </summary>
		/// <param name="source">The UTF-8 data to search. <br/>
		/// 検索対象の UTF-8 データ。</param>
		/// <param name="searchValues">The search values to look for. <br/>
		/// 検索する値の集合。</param>
		/// <param name="is256Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/>. <br/>
		/// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported"/> に設定する値。</param>
		/// <param name="is512Supported">The value to assign to <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/>. <br/>
		/// <see cref="YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported"/> に設定する値。</param>
		/// <returns>The returned offset and matched search value index. <br/>
		/// 返された位置と一致した検索値のインデックス。</returns>
		private static (long Index, int MatchIndex) IndexOfAnyWithFlags(Utf8StringSequence source, Utf8SearchValues searchValues, bool is256Supported, bool is512Supported)
		{
			bool originalIs256Supported = YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported;
			bool originalIs512Supported = YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported;
			try
			{
				YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported = is256Supported;
				YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported = is512Supported;
                long index = YuuSaku.Text.Utf8String.IndexOfAny(source, searchValues, out int matchIndex);
				return (index, matchIndex);
			}
			finally
			{
				YuuSaku.Text.Utf8String.IndexOfAnyHelper.is256Supported = originalIs256Supported;
				YuuSaku.Text.Utf8String.IndexOfAnyHelper.is512Supported = originalIs512Supported;
			}
		}
#endif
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
            Encoding.UTF8.GetBytes(marker).AsSpan().CopyTo(source.AsSpan(markerIndex));
            return source;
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
        /// <see cref="FillByte"/> で埋めた <paramref name="length"/> バイトのソースを <see cref="HugeSegmentLength"/> バイトずつの
        /// セグメントに分割して <see cref="Utf8StringSequence"/> を作る。マーカーを含まないセグメントは 1 つの共有バッファを
        /// 参照するため、<see cref="int.MaxValue"/> を超える長さのソースでも少ないメモリで構築できる。<br/>
        /// Builds a <see cref="Utf8StringSequence"/> of <paramref name="length"/> bytes filled with <see cref="FillByte"/> by
        /// splitting it into <see cref="HugeSegmentLength"/> byte segments. Segments that do not contain the marker reference a
        /// single shared buffer, so even a source longer than <see cref="int.MaxValue"/> can be built with little memory.
        /// </summary>
        /// <param name="length">The source length in bytes. It may exceed <see cref="int.MaxValue"/>. <br/>
        /// ソースのバイト長。<see cref="int.MaxValue"/> を超えてよい。</param>
        /// <param name="marker">The marker to place. <br/>
        /// 配置するマーカー。</param>
        /// <param name="markerIndex">The byte offset to place the whole marker at. The marker must fit into a single segment. <br/>
        /// マーカー全体を配置するバイト位置。マーカーは 1 つのセグメントに収まる必要がある。</param>
        /// <returns>The created sequence. <br/>
        /// 作成されたシーケンス。</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is not positive, <paramref name="markerIndex"/>
        /// is out of the source, or the marker does not fit into a single segment. <br/>
        /// <paramref name="length"/> が正でないか、<paramref name="markerIndex"/> がソース外、またはマーカーが 1 セグメントに収まらない場合。</exception>
        private static Utf8StringSequence CreateHugeSequenceWithMarker(long length, string marker, long markerIndex)
        {
            byte[] markerBytes = Encoding.UTF8.GetBytes(marker);
            if (length <= 0 || markerIndex < 0 || markerIndex + markerBytes.Length > length)
            {
                throw new ArgumentOutOfRangeException(nameof(markerIndex));
            }

            byte[] sharedFiller = new byte[HugeSegmentLength];
            Array.Fill(sharedFiller, FillByte);

            Utf8StringSequenceSegment? first = null;
            Utf8StringSequenceSegment? last = null;
            for (long offset = 0; offset < length;)
            {
                int segmentLength = (int)Math.Min(HugeSegmentLength, length - offset);
                byte[] segmentBuffer = sharedFiller;
                if (markerIndex >= offset && markerIndex + markerBytes.Length <= offset + segmentLength)
                {
                    segmentBuffer = new byte[segmentLength];
                    Array.Fill(segmentBuffer, FillByte);
                    markerBytes.CopyTo(segmentBuffer.AsSpan((int)(markerIndex - offset)));
                }

                Utf8StringMemory memory = new Utf8StringMemory(segmentBuffer, 0, segmentLength);
                if (first is null)
                {
                    first = new Utf8StringSequenceSegment(memory);
                    last = first;
                }
                else
                {
                    Utf8StringSequenceSegment current = last!;
                    last = current.Append(memory);
                }

                offset += segmentLength;
            }

            if (first is null || last is null)
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }

            return new Utf8StringSequence(first, 0, last, last.Memory.Length);
        }

        /// <summary>
        /// <see cref="int.MaxValue"/> バイトのような大きな長さの連続したソースをネイティブメモリ上に確保し、指定位置に
        /// マーカーを配置する。<see cref="Utf8StringSpan"/> は 1 つの連続した領域しか表せないため、
        /// <see cref="CreateHugeSequenceWithMarker"/> のように共有バッファで長さを稼ぐことができない。<br/>
        /// Allocates a large contiguous source, such as <see cref="int.MaxValue"/> bytes, in native memory and places a
        /// marker at the given offset. A <see cref="Utf8StringSpan"/> can describe a single contiguous region only, so,
        /// unlike <see cref="CreateHugeSequenceWithMarker"/>, the length cannot be reached with a shared filler buffer.
        /// </summary>
        /// <remarks>
        /// バッファはゼロ初期化のまま返し、マーカーだけを書き込む。ゼロ バイト (0x00) は
        /// <see cref="CreateSearchValueBuffers"/> が生成する検索値の先頭バイト ('A' 以降) と異なるためどこでも一致しない。
        /// 読み取りでしか触れないページはクリーンなままなので、OS はページアウトせずに物理メモリを回収できる。<br/>
        /// The buffer is returned zero initialized with only the marker written. A zero byte never matches the first
        /// byte ('A' or later) of any value produced by <see cref="CreateSearchValueBuffers"/>. Pages that are only read
        /// stay clean, so the operating system can reclaim them without writing them to the page file.
        /// </remarks>
        private unsafe readonly ref struct HugeUtf8StringSource
        {
            private readonly byte* _pointer;
            private readonly int _length;

            /// <summary>
            /// マーカーを配置した <paramref name="length"/> バイトのソースを確保する。<br/>
            /// Allocates a <paramref name="length"/> byte source with the marker placed inside it.
            /// </summary>
            /// <param name="length">The source length in bytes. / ソースのバイト長。</param>
            /// <param name="marker">The marker to place. / 配置するマーカー。</param>
            /// <param name="markerIndex">The byte offset to place the whole marker at. / マーカー全体を配置するバイト位置。</param>
            /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is not positive or
            /// <paramref name="markerIndex"/> is out of the source. /
            /// <paramref name="length"/> が正でないか、<paramref name="markerIndex"/> がソース外の場合。</exception>
            public HugeUtf8StringSource(int length, string marker, int markerIndex)
            {
                byte[] markerBytes = Encoding.UTF8.GetBytes(marker);
                if (length <= 0 || markerIndex < 0 || markerIndex + markerBytes.Length > length)
                {
                    throw new ArgumentOutOfRangeException(nameof(markerIndex));
                }

                byte* buffer = (byte*)NativeMemory.AllocZeroed(1, (nuint)length);
                markerBytes.AsSpan().CopyTo(new Span<byte>(buffer + markerIndex, markerBytes.Length));
                _pointer = buffer;
                _length = length;
            }

            /// <summary>確保したソースを表すスパン。 / The span that describes the allocated source.</summary>
            public Utf8StringSpan Span => new Utf8StringSpan(_pointer, _length);

            /// <summary>確保したネイティブメモリを解放する。 / Frees the allocated native memory.</summary>
            public void Dispose()
            {
                NativeMemory.Free(_pointer);
            }
        }

        #endregion
    }

    /// <summary>
    /// A collection that disables parallelization so that the DEBUG only static SIMD capability flags mutated by
    /// <see cref="Utf8StringIndexOfAnyTests"/> are never observed by a test running on another thread.<br/>
    /// <see cref="Utf8StringIndexOfAnyTests"/> が変更する DEBUG 限定の静的な SIMD サポートフラグを、
    /// 別スレッドで実行されるテストが観測しないよう、並列実行を無効化したコレクション。
    /// </summary>
    [CollectionDefinition(Name, DisableParallelization = true)]
    public class Utf8StringIndexOfAnyTestsCollection
    {
        /// <summary>The collection name. / コレクション名。</summary>
        public const string Name = nameof(Utf8StringIndexOfAnyTests);
    }
}
