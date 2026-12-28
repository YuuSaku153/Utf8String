// Copyright (c) 2026 Qwen (AI)

using System;
using System.Text;
using Xunit;
using YuuSaku.Text;

namespace Utf8String.Tests
{
    /// <summary>
    /// Unit tests for <c>YuuSaku.Text.Utf8String.IndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c>.
    /// The method returns the byte offset of the first complete match of any search value inside the source,
    /// together with the index of the matched search value inside the <see cref="Utf8SearchValues"/> set.<br/>
    /// <c>YuuSaku.Text.Utf8String.IndexOfAny(Utf8StringSpan, Utf8SearchValues, out int)</c> の単体テスト。
    /// このメソッドは <see cref="Utf8SearchValues"/> のいずれかの検索値がソース内で完全に一致した最初のバイト位置と、
    /// 集合内の一致した検索値のインデックスを返す。
    /// </summary>
    /// <remarks>
    /// The internal dispatcher selects one of four scan paths: the SWAR based <c>IndexOfAnyScalar</c> path when
    /// <c>source.Length &lt; 24</c> and the search value count is at most 5, otherwise the 64 byte
    /// <c>IndexOfAnyVector512</c> path, the 32 byte <c>IndexOfAnyVector256</c> path or the 16 byte
    /// <c>IndexOfAnyVector128</c> path.<br/>
    /// 内部のディスパッチャは 4 通りの走査経路を選ぶ。<c>source.Length &lt; 24</c> かつ検索値が 5 個以下のときは
    /// SWAR による <c>IndexOfAnyScalar</c> 経路、それ以外は 64 バイト単位の <c>IndexOfAnyVector512</c> 経路、
    /// 32 バイト単位の <c>IndexOfAnyVector256</c> 経路、16 バイト単位の <c>IndexOfAnyVector128</c> 経路のいずれか。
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
            Assert.Throws<NullReferenceException>(() => YuuSaku.Text.Utf8String.IndexOfAny(new Utf8StringSpan(CreateSourceWithoutMarker(32)), null!, out _));
        }

        #if DEBUG
        // ------------------------------------------------------------------
        // 境界値: is512Supported = true -> IndexOfAnyVector512 (64 バイト境界)
        // Boundary: is512Supported = true -> IndexOfAnyVector512 (64 byte boundaries)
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
        /// IndexOfAny - 2 番目の 64 バイトチャンクの末尾で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the end of the second 64 byte chunk of the Vector512 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector512MatchAtEndOfSecondChunk_ReturnsOffset126()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(128, "Qz", 126);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: true);

            // Assert
            Assert.Equal(126, index);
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
        // 境界値: is512Supported = false, is256Supported = true -> IndexOfAnyVector256 (32 バイト境界)
        // Boundary: is512Supported = false, is256Supported = true -> IndexOfAnyVector256 (32 byte boundaries)
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - Vector256 経路で 32 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 32 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchEndsAtByte32Boundary_ReturnsOffset30()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 30);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(30, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 32 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 32 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStartsAfterByte32Boundary_ReturnsOffset32()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 32);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(32, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で検索値が 32 バイト目境界をまたぐ場合、その位置を返す。<br/>
        /// Returns the offset when the search value straddles the 32 byte boundary of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchStraddlesByte32Boundary_ReturnsOffset31()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 31);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(31, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector256 経路で 2 番目の 32 バイトチャンクの末尾で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the end of the second 32 byte chunk of the Vector256 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector256MatchAtEndOfSecondChunk_ReturnsOffset62()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(64, "Qz", 62);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: true, is512Supported: false);

            // Assert
            Assert.Equal(62, index);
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
        // 境界値: is512Supported = false, is256Supported = false -> IndexOfAnyVector128 (16 / 48 バイト境界)
        // Boundary: both flags false -> IndexOfAnyVector128 (16 and 48 byte boundaries)
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - Vector128 経路で 16 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 16 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchEndsAtByte16Boundary_ReturnsOffset14()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 14);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(14, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 16 バイト目境界の直後から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly after the 16 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStartsAfterByte16Boundary_ReturnsOffset16()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 16);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(16, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で検索値が 16 バイト目境界をまたぐ場合、その位置を返す。<br/>
        /// Returns the offset when the search value straddles the 16 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchStraddlesByte16Boundary_ReturnsOffset15()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(32, "Qz", 15);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(15, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - Vector128 経路で 48 バイト目境界の直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that ends exactly at the 48 byte boundary of the Vector128 path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128MatchEndsAtByte48Boundary_ReturnsOffset46()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(48, "Qz", 46);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz");

            // Act
            (int index, int matchIndex) = IndexOfAnyWithFlags(span, searchValues, is256Supported: false, is512Supported: false);

            // Assert
            Assert.Equal(46, index);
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
        /// IndexOfAny - Vector128 経路で検索値が 48 バイト目境界をまたぐ場合、その位置を返す。<br/>
        /// Returns the offset when the search value straddles the 48 byte boundary of the Vector128 path.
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
        /// IndexOfAny - Vector128 経路で 48 バイト中に検索値が存在しない場合、-1 を返す。<br/>
        /// Returns -1 when the Vector128 path scans 48 bytes without finding any search value.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_Vector128NoMatchIn48Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(48);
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
        // 境界値: source.Length < 24 かつ検索値 5 個以下 -> IndexOfAnyScalar (SWAR、SIMD 不使用)
        // Boundary: source.Length < 24 with at most 5 search values -> IndexOfAnyScalar (SWAR, no SIMD at all)
        // 注: SWAR 経路は長さ 24 未満でしか選択されないため、48 バイト目の境界は SIMD 経路で検証する。
        // Note: the SWAR path is only selected below 24 bytes, so the 48 byte boundary is verified on the SIMD paths.
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - 23 バイトのソースと 5 個の検索値で 8 バイトステップの直前で一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match just before the 8 byte SWAR step of the scalar path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ScalarMatchBeforeByte8Boundary_ReturnsOffset7()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(23, "Qz", 7);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq", "Qy", "Yq", "Zy");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(7, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 23 バイトのソースと 5 個の検索値で 8 バイト目境界から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly at the 8 byte boundary of the scalar path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ScalarMatchAtByte8Boundary_ReturnsOffset8()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(23, "Qz", 8);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq", "Qy", "Yq", "Zy");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(8, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 23 バイトのソースと 5 個の検索値で 16 バイト目境界から一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match that starts exactly at the 16 byte boundary of the scalar path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ScalarMatchAtByte16Boundary_ReturnsOffset16()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(23, "Qz", 16);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq", "Qy", "Yq", "Zy");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(16, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 23 バイトのソースと 5 個の検索値で末尾から 2 バイト目に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the last possible position of a 23 byte source on the scalar path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ScalarMatchAtEndOf23ByteSource_ReturnsOffset21()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(23, "Qz", 21);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq", "Qy", "Yq", "Zy");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(21, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - 4 バイトのソースと 5 個以下の検索値で末尾に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match at the end of a 4 byte source handled by the buffered step of the scalar path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ScalarFourByteSourceMatchesAtEnd_ReturnsOffset2()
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
        /// IndexOfAny - 3 バイトのソースと 5 個以下の検索値で中央に一致する場合、その位置を返す。<br/>
        /// Returns the offset of a match in the middle of a 3 byte source handled by the buffered step of the scalar path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ScalarThreeByteSourceMatchesInMiddle_ReturnsOffset1()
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
        /// IndexOfAny - 23 バイトのソースと 5 個の検索値で一致が一切ない場合、-1 を返す。<br/>
        /// Returns -1 when the 23 byte source yields no match for any of the five search values on the scalar path.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_ScalarNoMatchIn23Bytes_ReturnsMinusOne()
        {
            // Arrange
            byte[] source = CreateSourceWithoutMarker(23);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq", "Qy", "Yq", "Zy");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(-1, index);
            Assert.Equal(-1, matchIndex);
        }

        // ------------------------------------------------------------------
        // 境界値: ディスパッチ条件 / Boundary: dispatcher conditions
        // ------------------------------------------------------------------

        /// <summary>
        /// IndexOfAny - ソース長がちょうど 24 バイトで検索値が 5 個の場合、SWAR ではなく SIMD 経路が選ばれて一致する。<br/>
        /// The SIMD path (not SWAR) is selected when the source is exactly 24 bytes with five search values, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLengthExactly24WithFiveSearchValues_UsesSimdPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(24, "Qz", 22);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq", "Qy", "Yq", "Zy");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(22, index);
            Assert.Equal(0, matchIndex);
        }

        /// <summary>
        /// IndexOfAny - ソース長が 23 バイトでも検索値が 6 個の場合、SWAR ではなく SIMD 経路が選ばれて一致する。<br/>
        /// The SIMD path (not SWAR) is selected when the source is 23 bytes but six search values are supplied, and the match is found.
        /// </summary>
        [Fact]
        public void IndexOfAny_Utf8StringSpanAndUtf8SearchValuesAndOutIntMatchIndex_SourceLength23WithSixSearchValues_UsesSimdPathAndMatches()
        {
            // Arrange
            byte[] source = CreateSourceWithMarker(23, "Qz", 21);
            var span = new Utf8StringSpan(source);
            Utf8SearchValues searchValues = CreateSearchValues("Qz", "Zq", "Qy", "Yq", "Zy", "Yz");

            // Act
            int index = YuuSaku.Text.Utf8String.IndexOfAny(span, searchValues, out int matchIndex);

            // Assert
            Assert.Equal(21, index);
            Assert.Equal(0, matchIndex);
        }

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
