// Copyright (c) 2026 Qwen (AI)

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;

namespace Utf8String.Tests
{
    using YuuSaku.Text;

    /// <summary>
    /// Utf8String.StartsWithAny の各オーバーロードが XML ドキュメントどおりに動作するかを
    /// 素朴な参照実装と突き合わせて検証する。
    /// </summary>
    public class Utf8StringStartsWithAnyTests
    {
        private static readonly string[] Alphabet = ["", "a", "ab", "abc", "abcd", "abcde", "b", "bc", "bcd", "z", "aa", "aaa", "abz", "ba"];

        /// <summary>
        /// 最長一致（同長なら最小インデックス）、不一致は (-1, -1)。
        /// 空の検索値は <see cref="string.StartsWith(string)"/> と同じく常に一致するとみなすため、
        /// 長さ 0 の一致として扱う。より長い一致がひとつもないときに限り採用され、空の検索値が複数ある場合は
        /// 最も小さいインデックスが使われる。
        /// </summary>
        private static (int Index, int Length) Expected(ReadOnlySpan<byte> source, IReadOnlyList<byte[]> values)
        {
            int bestIndex = -1;
            int bestLength = -1;

            for (int i = 0; i < values.Count; i++)
            {
                var value = values[i];
                if (value.Length <= source.Length && source.Slice(0, value.Length).SequenceEqual(value) && value.Length > bestLength)
                {
                    bestLength = value.Length;
                    bestIndex = i;
                }
            }

            return (bestIndex, bestLength);
        }

        private static Utf8StringMemory[] ToMemories(IReadOnlyList<byte[]> values)
        {
            var result = new Utf8StringMemory[values.Count];
            for (int i = 0; i < values.Count; i++)
            {
                result[i] = new Utf8StringMemory(values[i]);
            }

            return result;
        }

        private static Utf8StringSequence ToSequence(byte[] source, bool split)
        {
            if (!split || source.Length < 2)
            {
                return new Utf8StringSequence(source);
            }

            var cut = source.Length / 2;
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(source.AsMemory(0, cut)));
            var last = first.Append(new Utf8StringMemory(source.AsMemory(cut, source.Length - cut)));
            return new Utf8StringSequence(first, 0, last, last.Memory.Length);
        }

        private static string Message(string name, string overload, byte[] source, IReadOnlyList<byte[]> values, string actual, string expected)
        {
            return $"{name} / {overload}{Environment.NewLine}  source   = \"{Encoding.UTF8.GetString(source)}\"{Environment.NewLine}  values   = [{string.Join(", ", values.Select(v => "\"" + Encoding.UTF8.GetString(v) + "\""))}]{Environment.NewLine}  actual   = {actual}{Environment.NewLine}  expected = {expected}";
        }

        private static void Check(List<string> failures, string name, string overload, byte[] source, IReadOnlyList<byte[]> values, int index, int length)
        {
            var expected = Expected(source, values);
            if (index != expected.Index || length != expected.Length)
            {
                failures.Add(Message(name, overload, source, values, $"({index}, {length})", $"({expected.Index}, {expected.Length})"));
            }
        }

        private static int SpanConcatenated(Utf8StringSpan source, Utf8StringMemory[] values, out int matchLength)
        {
            ReadOnlySpan<Utf8StringMemory> searchValues = values;
            using var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in searchValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenated = ConcatenateUtf8Strings.Create(in searchValues, allocator.Span);
            return Utf8String.StartsWithAny(source, in concatenated, out matchLength);
        }

        private static int SequenceConcatenated(in Utf8StringSequence source, Utf8StringMemory[] values, out int matchLength)
        {
            ReadOnlySpan<Utf8StringMemory> searchValues = values;
            using var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in searchValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenated = ConcatenateUtf8Strings.Create(in searchValues, allocator.Span);
            return Utf8String.StartsWithAny(in source, in concatenated, out matchLength);
        }

        /// <summary>
        /// 最長一致を返すすべてのオーバーロードを参照実装と比較する。
        /// <see cref="Utf8SearchValues"/> は空の検索値を例外で拒否するため、空の検索値を含む場合はその経路を省略する。
        /// </summary>
        private static void CheckAll(List<string> failures, string name, byte[] source, IReadOnlyList<byte[]> values)
        {
            var memories = ToMemories(values);
            ReadOnlySpan<Utf8StringMemory> searchValues = memories;
            var span = new Utf8StringSpan(source);
            var single = ToSequence(source, false);
            var multi = ToSequence(source, true);

            Check(failures, name, "Span<Utf8StringMemory>", source, values, Utf8String.StartsWithAny(span, in searchValues, out int length1), length1);
            Check(failures, name, "Span<ConcatenateUtf8Strings>", source, values, SpanConcatenated(span, memories, out int length2), length2);
            Check(failures, name, "Sequence<Utf8StringMemory>", source, values, Utf8String.StartsWithAny(in single, in searchValues, out int length4), length4);
            Check(failures, name, "Sequence<ConcatenateUtf8Strings>", source, values, SequenceConcatenated(single, memories, out int length5), length5);

            if (source.Length >= 2)
            {
                Check(failures, name, "MultiSegment<Utf8StringMemory>", source, values, Utf8String.StartsWithAny(in multi, in searchValues, out int length7), length7);
                Check(failures, name, "MultiSegment<ConcatenateUtf8Strings>", source, values, SequenceConcatenated(multi, memories, out int length8), length8);
            }

            if (values.All(v => v.Length != 0))
            {
                var prepared = new Utf8SearchValues(memories);

                Check(failures, name, "Span<Utf8SearchValues>", source, values, Utf8String.StartsWithAny(span, prepared, out int length3), length3);
                Check(failures, name, "Sequence<Utf8SearchValues>", source, values, Utf8String.StartsWithAny(in single, prepared, out int length6), length6);

                if (source.Length >= 2)
                {
                    Check(failures, name, "MultiSegment<Utf8SearchValues>", source, values, Utf8String.StartsWithAny(in multi, prepared, out int length9), length9);
                }
            }
        }

        private static byte[][] B(params string[] values) => [.. values.Select(Encoding.UTF8.GetBytes)];

        [Fact]
        public void Fuzz_AllOverloads_MatchReferenceImplementation()
        {
            var failures = new List<string>();

            for (int seed = 1; seed <= 6 && failures.Count == 0; seed++)
            {
                var rng = new Random(seed);

                for (int iter = 0; iter < 300 && failures.Count == 0; iter++)
                {
                    int count = rng.Next(1, 40);
                    var values = new byte[count][];

                    for (int i = 0; i < count; i++)
                    {
                        values[i] = Encoding.UTF8.GetBytes(Alphabet[rng.Next(Alphabet.Length)]);
                    }

                    var source = Encoding.UTF8.GetBytes(Alphabet[rng.Next(Alphabet.Length)] + Alphabet[rng.Next(Alphabet.Length)]);
                    CheckAll(failures, $"fuzz seed={seed} iter={iter}", source, values);
                }
            }

            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void LongestValue_Wins()
        {
            var failures = new List<string>();
            CheckAll(failures, "longest", Encoding.UTF8.GetBytes("abcd"), B("a", "ab", "abc", "abcd"));
            CheckAll(failures, "longest-shuffled", Encoding.UTF8.GetBytes("abcd"), B("ab", "abcd", "a", "abc"));
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void EqualLengthMatch_ReturnsLowestIndex()
        {
            var failures = new List<string>();
            CheckAll(failures, "tie", Encoding.UTF8.GetBytes("abc"), B("ab", "abc", "abz", "abc"));
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void NoMatch_ReturnsMinusOne()
        {
            var failures = new List<string>();
            CheckAll(failures, "no-match", Encoding.UTF8.GetBytes("zzz"), B("a", "ab", "b"));
            CheckAll(failures, "empty-source", [], B("a", "ab"));
            CheckAll(failures, "source-shorter", Encoding.UTF8.GetBytes("ab"), B("abcd", "abc"));
            CheckAll(failures, "single-byte", Encoding.UTF8.GetBytes("abc"), B("b", "a", "c"));
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void MoreThanSixteenValues_Work()
        {
            var failures = new List<string>();
            var values = new byte[40][];

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = Encoding.UTF8.GetBytes(((char)('A' + i)).ToString());
            }

            values[37] = Encoding.UTF8.GetBytes("abc");
            CheckAll(failures, "40-values", Encoding.UTF8.GetBytes("abcd"), values);
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void MatchSpanningSegmentBoundary_Works()
        {
            var failures = new List<string>();
            CheckAll(failures, "boundary", Encoding.UTF8.GetBytes("abcdefgh"), B("abcdefgh", "abcd"));
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void ThreeSegmentSequence_MatchesReference()
        {
            var failures = new List<string>();
            var values = B("abcdefgh", "abc", "a");
            var memories = ToMemories(values);
            ReadOnlySpan<Utf8StringMemory> searchValues = memories;
            var prepared = new Utf8SearchValues(memories);
            var source = Encoding.UTF8.GetBytes("abcdefgh");
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(source.AsMemory(0, 2)));
            var middle = first.Append(new Utf8StringMemory(source.AsMemory(2, 3)));
            var last = middle.Append(new Utf8StringMemory(source.AsMemory(5, 3)));
            var sequence = new Utf8StringSequence(first, 0, last, last.Memory.Length);

            Check(failures, "3seg", "Sequence<Utf8StringMemory>", source, values, Utf8String.StartsWithAny(in sequence, in searchValues, out int length1), length1);
            Check(failures, "3seg", "Sequence<Utf8SearchValues>", source, values, Utf8String.StartsWithAny(in sequence, prepared, out int length2), length2);

            using var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in searchValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenated = ConcatenateUtf8Strings.Create(in searchValues, allocator.Span);
            Check(failures, "3seg", "Sequence<ConcatenateUtf8Strings>", source, values, Utf8String.StartsWithAny(in sequence, in concatenated, out int length3), length3);

            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void ByteOverload_ReturnsFirstEntryWithSameFirstByte()
        {
            var source = Encoding.UTF8.GetBytes("abc");
            ReadOnlySpan<byte> startBytes = "za"u8.ToArray();
            var sequence = ToSequence(source, false);
            ReadOnlySpan<byte> emptyBytes = default;
            var emptySource = new Utf8StringSpan(emptyBytes);

            Assert.Equal(1, Utf8String.StartsWithAny(in sequence, in startBytes));
            Assert.Equal(1, Utf8String.StartsWithAny(new Utf8StringSpan(source), in startBytes));

            ReadOnlySpan<byte> noMatch = "xyz"u8.ToArray();
            Assert.Equal(-1, Utf8String.StartsWithAny(new Utf8StringSpan(source), in noMatch));
            Assert.Equal(-1, Utf8String.StartsWithAny(emptySource, in startBytes));
        }

        [Fact]
        public void CharOverload_EncodesAsUtf8()
        {
            var ascii = Encoding.UTF8.GetBytes("abc");
            ReadOnlySpan<char> values = "zab".ToCharArray();
            Assert.Equal(1, Utf8String.StartsWithAny(new Utf8StringSpan(ascii), in values, out int length));
            Assert.Equal(1, length);

            var unicode = Encoding.UTF8.GetBytes("あいう");
            ReadOnlySpan<char> wide = "あx".ToCharArray();
            Assert.Equal(0, Utf8String.StartsWithAny(new Utf8StringSpan(unicode), in wide, out length));
            Assert.Equal(3, length);

            var wideSequence = ToSequence(unicode, false);
            Assert.Equal(0, Utf8String.StartsWithAny(in wideSequence, in wide, out length));
            Assert.Equal(3, length);
        }

        [Fact]
        public void CharOverload_LoneSurrogate_ThrowsEncoderFallbackException()
        {
            var source = Encoding.UTF8.GetBytes("abc");
            ReadOnlySpan<char> values = "😀x".ToCharArray();
            var threw = false;

            try
            {
                Utf8String.StartsWithAny(new Utf8StringSpan(source), in values, out _);
            }
            catch (EncoderFallbackException)
            {
                threw = true;
            }

            Assert.True(threw);
        }

        /// <summary>
        /// 空の検索値を渡すと StartBytes の対応する要素が初期化されない（バッファの残骸がそのまま残る）ことを示す。
        /// </summary>
        [Fact]
        public void ConcatenateUtf8Strings_DoesNotInitializeStartByteForEmptyValue()
        {
            var values = ToMemories(B(""));
            ReadOnlySpan<Utf8StringMemory> searchValues = values;
            var buffer = new byte[ConcatenateUtf8Strings.GetBufferLength(in searchValues)];
            buffer.AsSpan().Fill(0x61);

            var concatenated = ConcatenateUtf8Strings.Create(in searchValues, buffer);

            Assert.Equal(0, concatenated.Ranges[0].End.Value - concatenated.Ranges[0].Start.Value);
            Assert.Equal((byte)'a', concatenated.StartBytes[0]);
        }

        [Fact]
        public void RuneOverload_EncodesAsUtf8()
        {
            var unicode = Encoding.UTF8.GetBytes("あ😀u");
            Rune[] values = [new Rune('あ'), new Rune('x'), new Rune(0x1F600)];
            ReadOnlySpan<Rune> searchValues = values;

            Assert.Equal(0, Utf8String.StartsWithAny(new Utf8StringSpan(unicode), in searchValues, out int length));
            Assert.Equal(3, length);

            var wideMulti = ToSequence(unicode, true);
            Assert.Equal(0, Utf8String.StartsWithAny(in wideMulti, in searchValues, out length));
            Assert.Equal(3, length);

            // 4 バイトの検索値がセグメント境界をまたぐケース
            var emoji = Encoding.UTF8.GetBytes("😀u");
            Rune[] emojiValues = [new Rune('x'), new Rune(0x1F600)];
            ReadOnlySpan<Rune> emojiSearchValues = emojiValues;

            Assert.Equal(1, Utf8String.StartsWithAny(new Utf8StringSpan(emoji), in emojiSearchValues, out length));
            Assert.Equal(4, length);

            var emojiSequence = ToSequence(emoji, true);
            Assert.Equal(1, Utf8String.StartsWithAny(in emojiSequence, in emojiSearchValues, out length));
            Assert.Equal(4, length);
        }

        [Fact]
        public void MultiSpanOverload_ReturnsLongestMatch()
        {
            var source = Encoding.UTF8.GetBytes("abc");
            var value0 = new Utf8StringSpan(Encoding.UTF8.GetBytes("zz"));
            var value1 = new Utf8StringSpan(Encoding.UTF8.GetBytes("ab"));
            var value2 = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            var multiSpan = new Utf8StringMultiSpan(in value0, in value1, in value2);
            var multiSequence = ToSequence(source, true);

            Assert.Equal(1, Utf8String.StartsWithAny(new Utf8StringSpan(source), in multiSpan, out int length));
            Assert.Equal(2, length);

            Assert.Equal(1, Utf8String.StartsWithAny(in multiSequence, in multiSpan, out length));
            Assert.Equal(2, length);
        }

        [Fact]
        public void Utf8SearchValues_RejectsEmptySearchValue()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Utf8SearchValues(ToMemories(B("a", ""))));
        }

        [Fact]
        public void Utf8StringMultiSpan_RejectsEmptySearchValue()
        {
            var value0 = new Utf8StringSpan(Encoding.UTF8.GetBytes("a"));
            ReadOnlySpan<byte> emptyBytes = default;
            var value1 = new Utf8StringSpan(emptyBytes);
            var threw = false;

            try
            {
                _ = new Utf8StringMultiSpan(in value0, in value1);
            }
            catch (ArgumentOutOfRangeException)
            {
                threw = true;
            }

            Assert.True(threw);
        }

        /// <summary>
        /// 空の検索値は <see cref="string.StartsWith(string)"/> と同じく常に一致する。
        /// より長い検索値が一致しないときに限り、長さ 0 でそのインデックスを返し、空の検索値が複数ある場合は
        /// 最も小さいインデックスを返す。
        /// </summary>
        [Fact]
        public void EmptySearchValue_AlwaysMatches()
        {
            var failures = new List<string>();

            CheckAll(failures, "only-empty", Encoding.UTF8.GetBytes("abc"), B(""));
            CheckAll(failures, "empty-and-longer", Encoding.UTF8.GetBytes("abc"), B("", "ab"));
            CheckAll(failures, "longer-and-empty", Encoding.UTF8.GetBytes("abc"), B("ab", ""));
            CheckAll(failures, "no-match-but-empty", Encoding.UTF8.GetBytes("zzz"), B("ab", ""));
            CheckAll(failures, "two-empties", Encoding.UTF8.GetBytes("abc"), B("", ""));
            CheckAll(failures, "empty-in-middle", Encoding.UTF8.GetBytes("zzz"), B("ab", "", "b"));
            CheckAll(failures, "longer-too-short", Encoding.UTF8.GetBytes("ab"), B("abcd", "", "abc"));
            CheckAll(failures, "empty-source-only-empty", [], B(""));
            CheckAll(failures, "empty-source-nonempty", [], B("a", "ab"));

            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        /// <summary>
        /// 検索値をひとつだけ渡したときの結果が <see cref="string.StartsWith(string)"/> と一致することを
        /// Span・単一セグメント・マルチセグメントの各経路で確認する。
        /// </summary>
        [Fact]
        public void EmptySearchValue_MatchesStringStartsWith()
        {
            string[] sources = ["", "a", "abc"];
            string[] values = ["", "a", "ab", "abc", "z"];

            foreach (var source in sources)
            {
                var sourceBytes = Encoding.UTF8.GetBytes(source);
                var multiSource = ToSequence(sourceBytes, true);

                foreach (var value in values)
                {
                    var memories = ToMemories([Encoding.UTF8.GetBytes(value)]);
                    ReadOnlySpan<Utf8StringMemory> searchValues = memories;
                    var span = new Utf8StringSpan(sourceBytes);
                    var sequence = ToSequence(sourceBytes, false);
                    int expected = source.StartsWith(value, StringComparison.Ordinal) ? 0 : -1;
                    int expectedLength = expected >= 0 ? value.Length : -1;

                    Assert.Equal(expected, Utf8String.StartsWithAny(span, in searchValues, out int spanLength));
                    Assert.Equal(expectedLength, spanLength);

                    Assert.Equal(expected, Utf8String.StartsWithAny(in sequence, in searchValues, out int sequenceLength));
                    Assert.Equal(expectedLength, sequenceLength);

                    if (source.Length >= 2)
                    {
                        Assert.Equal(expected, Utf8String.StartsWithAny(in multiSource, in searchValues, out int multiLength));
                        Assert.Equal(expectedLength, multiLength);
                    }
                }
            }
        }
    }
}
