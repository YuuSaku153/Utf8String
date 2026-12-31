// Copyright (c) 2026 Copilot (AI)
// SPDX-License-Identifier: MIT

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using Xunit;

namespace Utf8String.Tests
{
    using YuuSaku.Text;

    /// <summary>
    /// <c>Utf8String.EndsWithAny</c> の各 internal オーバーロードが XML ドキュメントどおりに動作するかを
    /// 素朴な参照実装と突き合わせて検証する。
    /// </summary>
    public class Utf8StringEndsWithAnyTests
    {
        private static readonly string[] Alphabet = ["", "a", "ab", "abc", "abcd", "abcde", "b", "bc", "bcd", "c", "cd", "d", "z", "aa", "cde", "de", "e"];

        /// <summary>
        /// 最長一致（同長なら最小インデックス）、不一致は (-1, -1)。
        /// 空の検索値は <see cref="string.EndsWith(string)"/> と同じく常に一致するとみなすため、
        /// 長さ 0 の一致として扱う。
        /// </summary>
        private static (int Index, int Length) Expected(ReadOnlySpan<byte> source, IReadOnlyList<byte[]> values)
        {
            int bestIndex = -1;
            int bestLength = -1;

            for (int i = 0; i < values.Count; i++)
            {
                var value = values[i];
                if (value.Length <= source.Length
                    && source.Slice(source.Length - value.Length, value.Length).SequenceEqual(value)
                    && value.Length > bestLength)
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
            return Utf8String.EndsWithAny(source, in concatenated, out matchLength);
        }

        private static int SequenceConcatenated(in Utf8StringSequence source, Utf8StringMemory[] values, out int matchLength)
        {
            ReadOnlySpan<Utf8StringMemory> searchValues = values;
            using var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in searchValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenated = ConcatenateUtf8Strings.Create(in searchValues, allocator.Span);
            return Utf8String.EndsWithAny(in source, in concatenated, out matchLength);
        }

        /// <summary>
        /// 空でない検索値を 1〜4 個まで <see cref="Utf8StringMultiSpan"/> に詰めて、そのオーバーロードを参照実装と比較する。
        /// 該当しない場合は何もしない（空の検索値や 5 個以上はコンストラクタの arity の外）。
        /// </summary>
        private static void CheckMultiSpan(List<string> failures, string name, byte[] source, IReadOnlyList<byte[]> values)
        {
            if (values.Count == 0 || values.Count > 4 || values.Any(v => v.Length == 0))
            {
                return;
            }

            var span = new Utf8StringSpan(source);
            var single = ToSequence(source, false);
            var span0 = new Utf8StringSpan(values[0]);

            if (values.Count == 1)
            {
                var multiSpan = new Utf8StringMultiSpan(in span0);

                Check(failures, name, "Span<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(span, in multiSpan, out int length0), length0);
                Check(failures, name, "Sequence<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(in single, in multiSpan, out int length1), length1);

                return;
            }

            var span1 = new Utf8StringSpan(values[1]);

            if (values.Count == 2)
            {
                var multiSpan = new Utf8StringMultiSpan(in span0, in span1);

                Check(failures, name, "Span<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(span, in multiSpan, out int length0), length0);
                Check(failures, name, "Sequence<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(in single, in multiSpan, out int length1), length1);

                return;
            }

            var span2 = new Utf8StringSpan(values[2]);

            if (values.Count == 3)
            {
                var multiSpan = new Utf8StringMultiSpan(in span0, in span1, in span2);

                Check(failures, name, "Span<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(span, in multiSpan, out int length0), length0);
                Check(failures, name, "Sequence<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(in single, in multiSpan, out int length1), length1);

                return;
            }

            var span3 = new Utf8StringSpan(values[3]);
            var multiSpan4 = new Utf8StringMultiSpan(in span0, in span1, in span2, in span3);

            Check(failures, name, "Span<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(span, in multiSpan4, out int length2), length2);
            Check(failures, name, "Sequence<Utf8StringMultiSpan>", source, values, Utf8String.EndsWithAny(in single, in multiSpan4, out int length3), length3);
        }

        /// <summary>
        /// 最長一致を返すすべてのオーバーロードを参照実装と比較する。
        /// <see cref="Utf8SearchValues"/> と <see cref="Utf8StringMultiSpan"/> は空の検索値を例外で拒否するため、
        /// 空の検索値を含む場合はその経路を省略する。
        /// </summary>
        private static void CheckAll(List<string> failures, string name, byte[] source, IReadOnlyList<byte[]> values)
        {
            var memories = ToMemories(values);
            ReadOnlySpan<Utf8StringMemory> searchValues = memories;
            var span = new Utf8StringSpan(source);
            var single = ToSequence(source, false);
            var multi = ToSequence(source, true);

            Check(failures, name, "Span<Utf8StringMemory>", source, values, Utf8String.EndsWithAny(span, in searchValues, out int length1), length1);
            Check(failures, name, "Span<ConcatenateUtf8Strings>", source, values, SpanConcatenated(span, memories, out int length2), length2);
            Check(failures, name, "Sequence<Utf8StringMemory>", source, values, Utf8String.EndsWithAny(in single, in searchValues, out int length4), length4);
            Check(failures, name, "Sequence<ConcatenateUtf8Strings>", source, values, SequenceConcatenated(single, memories, out int length5), length5);

            if (source.Length >= 2)
            {
                Check(failures, name, "MultiSegment<Utf8StringMemory>", source, values, Utf8String.EndsWithAny(in multi, in searchValues, out int length7), length7);
                Check(failures, name, "MultiSegment<ConcatenateUtf8Strings>", source, values, SequenceConcatenated(multi, memories, out int length8), length8);
            }

            if (values.All(v => v.Length != 0))
            {
                var prepared = new Utf8SearchValues(memories);

                Check(failures, name, "Span<Utf8SearchValues>", source, values, Utf8String.EndsWithAny(span, prepared, out int length3), length3);
                Check(failures, name, "Sequence<Utf8SearchValues>", source, values, Utf8String.EndsWithAny(in single, prepared, out int length6), length6);

                if (source.Length >= 2)
                {
                    Check(failures, name, "MultiSegment<Utf8SearchValues>", source, values, Utf8String.EndsWithAny(in multi, prepared, out int length9), length9);
                }

                CheckMultiSpan(failures, name, source, values);
            }
        }

        /// <summary>
        /// <see cref="char"/> オーバーロード（1 文字が 1 つの検索値）を参照実装と比較する。
        /// </summary>
        private static void CheckChars(List<string> failures, string name, byte[] source, string searchChars)
        {
            var byteValues = searchChars.Select(c => Encoding.UTF8.GetBytes(c.ToString())).ToList();
            ReadOnlySpan<char> searchValues = searchChars.ToCharArray();
            var span = new Utf8StringSpan(source);
            var single = ToSequence(source, false);
            var multi = ToSequence(source, true);

            Check(failures, name, "Span<char>", source, byteValues, Utf8String.EndsWithAny(span, in searchValues, out int length1), length1);
            Check(failures, name, "Sequence<char>", source, byteValues, Utf8String.EndsWithAny(in single, in searchValues, out int length2), length2);

            if (source.Length >= 2)
            {
                Check(failures, name, "MultiSegment<char>", source, byteValues, Utf8String.EndsWithAny(in multi, in searchValues, out int length3), length3);
            }
        }

        /// <summary>
        /// <see cref="Rune"/> オーバーロード（1 ルーンが 1 つの検索値）を参照実装と比較する。
        /// </summary>
        private static void CheckRunes(List<string> failures, string name, byte[] source, IReadOnlyList<Rune> runes)
        {
            var byteValues = runes.Select(r => Encoding.UTF8.GetBytes(r.ToString())).ToList();
            ReadOnlySpan<Rune> searchValues = runes.ToArray();
            var span = new Utf8StringSpan(source);
            var single = ToSequence(source, false);
            var multi = ToSequence(source, true);

            Check(failures, name, "Span<Rune>", source, byteValues, Utf8String.EndsWithAny(span, in searchValues, out int length1), length1);
            Check(failures, name, "Sequence<Rune>", source, byteValues, Utf8String.EndsWithAny(in single, in searchValues, out int length2), length2);

            if (source.Length >= 2)
            {
                Check(failures, name, "MultiSegment<Rune>", source, byteValues, Utf8String.EndsWithAny(in multi, in searchValues, out int length3), length3);
            }
        }

        private static byte[][] B(params string[] values) => [.. values.Select(Encoding.UTF8.GetBytes)];

        private static byte InvokeGetSequenceLastValue(Utf8StringSequence source)
        {
            var method = typeof(Utf8String).GetMethod("GetSequenceLastValue", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(method);

            try
            {
                return (byte)method!.Invoke(null, [source])!;
            }
            catch (TargetInvocationException ex) when (ex.InnerException is not null)
            {
                ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
                throw;
            }
        }

        [Fact]
        public void Fuzz_AllOverloads_MatchReferenceImplementation()
        {
            var failures = new List<string>();

            for (int seed = 1; seed <= 6 && failures.Count == 0; seed++)
            {
                var rng = new Random(seed);

                for (int iter = 0; iter < 300 && failures.Count == 0; iter++)
                {
                    int count = rng.Next(1, 7);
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

        /// <summary>
        /// <c>char</c> / <c>Rune</c> オーバーロードを参照実装と比較する。
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Char}, Span{byte})"/> と
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> が
        /// <see cref="ConcatenateUtf8Strings.EndBytes"/> に各検索値の最終バイトを設定することは
        /// <see cref="ConcatenateUtf8Strings_CharAndRune_EndBytesAndMaxLengthDescribeTheEncodedValues"/> で個別に検証する。
        /// </summary>
        [Fact]
        public void Fuzz_CharAndRuneOverloads_MatchReferenceImplementation()
        {
            var failures = new List<string>();
            const string CharPool = "abcdeあいうxz";
            Rune[] runePool = [.. "abcdeあいう😀xz".EnumerateRunes()];

            for (int seed = 1; seed <= 4 && failures.Count == 0; seed++)
            {
                var rng = new Random(seed);

                for (int iter = 0; iter < 200 && failures.Count == 0; iter++)
                {
                    var source = Encoding.UTF8.GetBytes(
                        Alphabet[rng.Next(Alphabet.Length)] + CharPool[rng.Next(CharPool.Length)] + Alphabet[rng.Next(Alphabet.Length)]);

                    var charValues = new string([.. CharPool.Take(rng.Next(1, CharPool.Length))]);
                    CheckChars(failures, $"fuzz chars seed={seed} iter={iter}", source, charValues);

                    CheckRunes(failures, $"fuzz runes seed={seed} iter={iter}", source, runePool[0..rng.Next(1, runePool.Length)]);
                }
            }

            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void LongestValue_Wins()
        {
            var failures = new List<string>();
            CheckAll(failures, "longest", Encoding.UTF8.GetBytes("abcd"), B("d", "cd", "bcd", "abcd"));
            CheckAll(failures, "longest-shuffled", Encoding.UTF8.GetBytes("abcd"), B("cd", "abcd", "d", "bcd"));
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void EqualLengthMatch_ReturnsLowestIndex()
        {
            var failures = new List<string>();
            CheckAll(failures, "tie", Encoding.UTF8.GetBytes("abc"), B("bc", "zc", "abc", "abc"));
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
            CheckAll(failures, "40-values", Encoding.UTF8.GetBytes("zabc"), values);
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void MatchSpanningSegmentBoundary_Works()
        {
            var failures = new List<string>();
            CheckAll(failures, "boundary", Encoding.UTF8.GetBytes("abcdefgh"), B("abcdefgh", "defgh", "gh"));
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void ThreeSegmentSequence_MatchesReference()
        {
            var failures = new List<string>();
            var values = B("abcdefgh", "fgh", "h");
            var memories = ToMemories(values);
            ReadOnlySpan<Utf8StringMemory> searchValues = memories;
            var prepared = new Utf8SearchValues(memories);
            var source = Encoding.UTF8.GetBytes("abcdefgh");
            var first = new Utf8StringSequenceSegment(new Utf8StringMemory(source.AsMemory(0, 2)));
            var middle = first.Append(new Utf8StringMemory(source.AsMemory(2, 3)));
            var last = middle.Append(new Utf8StringMemory(source.AsMemory(5, 3)));
            var sequence = new Utf8StringSequence(first, 0, last, last.Memory.Length);

            Check(failures, "3seg", "Sequence<Utf8StringMemory>", source, values, Utf8String.EndsWithAny(in sequence, in searchValues, out int length1), length1);
            Check(failures, "3seg", "Sequence<Utf8SearchValues>", source, values, Utf8String.EndsWithAny(in sequence, prepared, out int length2), length2);

            using var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in searchValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenated = ConcatenateUtf8Strings.Create(in searchValues, allocator.Span);
            Check(failures, "3seg", "Sequence<ConcatenateUtf8Strings>", source, values, Utf8String.EndsWithAny(in sequence, in concatenated, out int length3), length3);

            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void SourceLongerThanMaxLength_StillMatches()
        {
            var failures = new List<string>();
            var source = Encoding.UTF8.GetBytes(new string('x', 200) + "tail");
            CheckAll(failures, "long-source", source, B("tail", "ail", "l", "nope"));
            CheckAll(failures, "long-source-xtail", source, B("tail", "xtail", "nope"));
            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        [Fact]
        public void ByteOverload_ReturnsFirstEntryWithSameLastByte()
        {
            var source = Encoding.UTF8.GetBytes("abc");
            ReadOnlySpan<byte> endBytes = "za"u8.ToArray();
            var sequence = ToSequence(source, false);
            ReadOnlySpan<byte> emptyBytes = default;
            var emptySource = new Utf8StringSpan(emptyBytes);

            // 'c' はどの要素にもない -> -1
            Assert.Equal(-1, Utf8String.EndsWithAny(in sequence, in endBytes));
            Assert.Equal(-1, Utf8String.EndsWithAny(new Utf8StringSpan(source), in endBytes));

            ReadOnlySpan<byte> match = "zc"u8.ToArray();
            Assert.Equal(1, Utf8String.EndsWithAny(in sequence, in match));
            Assert.Equal(1, Utf8String.EndsWithAny(new Utf8StringSpan(source), in match));

            // 空の source は -1
            Assert.Equal(-1, Utf8String.EndsWithAny(emptySource, in match));
            Assert.Equal(-1, Utf8String.EndsWithAny(new Utf8StringSequence([]), in match));
        }

        /// <summary>
        /// <c>char</c> オーバーロードが UTF-8 にエンコードして一致判定することを検証する。
        /// </summary>
        [Fact]
        public void CharOverload_EncodesAsUtf8()
        {
            var ascii = Encoding.UTF8.GetBytes("abc");
            ReadOnlySpan<char> values = "zab".ToCharArray();
            Assert.Equal(-1, Utf8String.EndsWithAny(new Utf8StringSpan(ascii), in values, out int length));

            // 各 char が個別の検索値なので、末尾の 'c' は index 2 で一致する。
            ReadOnlySpan<char> matchValues = "zbc".ToCharArray();
            Assert.Equal(2, Utf8String.EndsWithAny(new Utf8StringSpan(ascii), in matchValues, out length));
            Assert.Equal(1, length);

            var unicode = Encoding.UTF8.GetBytes("あいう");
            ReadOnlySpan<char> wide = "うx".ToCharArray();
            Assert.Equal(0, Utf8String.EndsWithAny(new Utf8StringSpan(unicode), in wide, out length));
            Assert.Equal(3, length);

            var wideSequence = ToSequence(unicode, false);
            Assert.Equal(0, Utf8String.EndsWithAny(in wideSequence, in wide, out length));
            Assert.Equal(3, length);
        }

        [Fact]
        public void CharOverload_LoneSurrogate_ThrowsEncoderFallbackException()
        {
            var source = Encoding.UTF8.GetBytes("abc");
            ReadOnlySpan<char> values = "\uD800x".ToCharArray();
            var threw = false;

            try
            {
                Utf8String.EndsWithAny(new Utf8StringSpan(source), in values, out _);
            }
            catch (EncoderFallbackException)
            {
                threw = true;
            }

            Assert.True(threw);
        }

        /// <summary>
        /// <c>Rune</c> オーバーロードが UTF-8 にエンコードして一致判定することを検証する。
        /// </summary>
        [Fact]
        public void RuneOverload_EncodesAsUtf8()
        {
            var unicode = Encoding.UTF8.GetBytes("あいう😀");
            Rune[] values = [new Rune('あ'), new Rune('x'), new Rune(0x1F600)];
            ReadOnlySpan<Rune> searchValues = values;

            Assert.Equal(2, Utf8String.EndsWithAny(new Utf8StringSpan(unicode), in searchValues, out int length));
            Assert.Equal(4, length);

            var wideMulti = ToSequence(unicode, true);
            Assert.Equal(2, Utf8String.EndsWithAny(in wideMulti, in searchValues, out length));
            Assert.Equal(4, length);

            // 4 バイトの検索値がセグメント境界をまたぐケース
            var emoji = Encoding.UTF8.GetBytes("abc😀");
            Rune[] emojiValues = [new Rune('x'), new Rune(0x1F600)];
            ReadOnlySpan<Rune> emojiSearchValues = emojiValues;

            Assert.Equal(1, Utf8String.EndsWithAny(new Utf8StringSpan(emoji), in emojiSearchValues, out length));
            Assert.Equal(4, length);

            var emojiSequence = ToSequence(emoji, true);
            Assert.Equal(1, Utf8String.EndsWithAny(in emojiSequence, in emojiSearchValues, out length));
            Assert.Equal(4, length);
        }

        /// <summary>
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Char}, Span{byte})"/> と
        /// <see cref="ConcatenateUtf8Strings.Create(in System.ReadOnlySpan{System.Text.Rune}, Span{byte})"/> の
        /// <see cref="ConcatenateUtf8Strings.EndBytes"/> が各検索値の最終バイトになり、
        /// <see cref="ConcatenateUtf8Strings.MaxLength"/> が最長の検索値のバイト数になることを検証する。
        /// </summary>
        /// <remarks>
        /// <c>char</c> / <c>Rune</c> 経路のバッファは 1 文字あたり最大長（3 / 4 バイト）で見積もられるため、
        /// バッファ全体をダミーバイトで埋めておくと、エンコード結果ではなく未使用領域を指している場合に気付ける。
        /// </remarks>
        [Fact]
        public void ConcatenateUtf8Strings_CharAndRune_EndBytesAndMaxLengthDescribeTheEncodedValues()
        {
            const byte Sentinel = 0xEE;

            // "x" -> 0x78, "c" -> 0x63
            char[] chars = ['x', 'c'];
            ReadOnlySpan<char> charValues = chars;
            using (var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in charValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]))
            {
                allocator.Span.Fill(Sentinel);
                var concatenated = ConcatenateUtf8Strings.Create(in charValues, allocator.Span);

                Assert.Equal(new byte[] { 0x78, 0x63 }, concatenated.Concatenated.ToArray());
                Assert.Equal(new byte[] { 0x78, 0x63 }, concatenated.StartBytes.ToArray());
                Assert.Equal(new byte[] { 0x78, 0x63 }, concatenated.EndBytes.ToArray());
                Assert.Equal(1, concatenated.MaxLength);
            }

            // "あ" -> E3 81 82, "x" -> 0x78
            Rune[] runes = [new Rune('あ'), new Rune('x')];
            ReadOnlySpan<Rune> runeValues = runes;
            using (var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in runeValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]))
            {
                allocator.Span.Fill(Sentinel);
                var concatenated = ConcatenateUtf8Strings.Create(in runeValues, allocator.Span);

                Assert.Equal(new byte[] { 0xE3, 0x81, 0x82, 0x78 }, concatenated.Concatenated.ToArray());
                Assert.Equal(new byte[] { 0xE3, 0x78 }, concatenated.StartBytes.ToArray());
                Assert.Equal(new byte[] { 0x82, 0x78 }, concatenated.EndBytes.ToArray());
                Assert.Equal(3, concatenated.MaxLength);
            }

            // 比較対象: Utf8StringMemory 経路はスライス長が正確なので EndBytes / MaxLength も正しい
            Utf8StringMemory[] memories = [new Utf8StringMemory("xx"u8.ToArray()), new Utf8StringMemory("y"u8.ToArray())];
            ReadOnlySpan<Utf8StringMemory> memoryValues = memories;
            using (var allocator = new BytesAllocator(ConcatenateUtf8Strings.GetBufferLength(in memoryValues), stackalloc byte[BytesAllocator.BytesStackAllocLength]))
            {
                allocator.Span.Fill(Sentinel);
                var concatenated = ConcatenateUtf8Strings.Create(in memoryValues, allocator.Span);

                Assert.Equal(new byte[] { 0x78, 0x78, 0x79 }, concatenated.Concatenated.ToArray());
                Assert.Equal(new byte[] { 0x78, 0x79 }, concatenated.EndBytes.ToArray());
                Assert.Equal(2, concatenated.MaxLength);
            }
        }

        /// <summary>
        /// すべての <see cref="Utf8SearchValues"/> コンストラクタが <see cref="Utf8SearchValues.MaxLength"/> を
        /// 最長の検索値のバイト数として設定することを検証する。
        /// </summary>
        /// <remarks>
        /// <c>EndsWithAny(in Utf8StringSequence, Utf8SearchValues, out int)</c> は
        /// <c>source.Slice(source.Length - Math.Min(source.Length, searchValues.MaxLength))</c> で
        /// source を末尾 <c>MaxLength</c> バイトに切り詰めるため、<c>MaxLength</c> が 0 だと
        /// 常に空の source になり一致を返せない。
        /// </remarks>
        [Fact]
        public void Utf8SearchValues_AllConstructors_SetMaxLength()
        {
            Utf8StringMemory[] memories = [new Utf8StringMemory("bc"u8.ToArray()), new Utf8StringMemory("c"u8.ToArray())];
            ReadOnlySpan<Utf8StringMemory> memoryValues = memories;
            var fromMemory = new Utf8SearchValues(memoryValues);

            var value0 = new Utf8StringSpan("bc"u8.ToArray());
            var value1 = new Utf8StringSpan("c"u8.ToArray());
            var multiSpan = new Utf8StringMultiSpan(in value0, in value1);
            var fromMultiSpan = new Utf8SearchValues(in multiSpan);

            char[] chars = ['b', 'c'];
            ReadOnlySpan<char> charValues = chars;
            var fromChars = new Utf8SearchValues(charValues);

            Rune[] runes = [new Rune('b'), new Rune('c')];
            ReadOnlySpan<Rune> runeValues = runes;
            var fromRunes = new Utf8SearchValues(runeValues);

            Assert.Equal(2, fromMemory.MaxLength);
            Assert.Equal(2, fromMultiSpan.MaxLength);
            Assert.Equal(1, fromChars.MaxLength);
            Assert.Equal(1, fromRunes.MaxLength);

            var bytes = Encoding.UTF8.GetBytes("abc");
            var sequence = ToSequence(bytes, false);
            var multiSegment = ToSequence(bytes, true);

            Assert.Equal(0, Utf8String.EndsWithAny(in sequence, fromMemory, out int length));
            Assert.Equal(2, length);

            Assert.Equal(0, Utf8String.EndsWithAny(in sequence, fromMultiSpan, out length));
            Assert.Equal(2, length);

            Assert.Equal(1, Utf8String.EndsWithAny(in sequence, fromChars, out length));
            Assert.Equal(1, length);

            Assert.Equal(1, Utf8String.EndsWithAny(in sequence, fromRunes, out length));
            Assert.Equal(1, length);

            // MaxLength による切り詰めがセグメント境界をまたいでも一致する
            Assert.Equal(0, Utf8String.EndsWithAny(in multiSegment, fromMemory, out length));
            Assert.Equal(2, length);

            Assert.Equal(0, Utf8String.EndsWithAny(in multiSegment, fromMultiSpan, out length));
            Assert.Equal(2, length);
        }

        [Fact]
        public void MultiSpanOverload_ReturnsLongestMatch()
        {
            var source = Encoding.UTF8.GetBytes("abc");
            var value0 = new Utf8StringSpan(Encoding.UTF8.GetBytes("zz"));
            var value1 = new Utf8StringSpan(Encoding.UTF8.GetBytes("bc"));
            var value2 = new Utf8StringSpan(Encoding.UTF8.GetBytes("c"));
            var multiSpan = new Utf8StringMultiSpan(in value0, in value1, in value2);
            var multiSequence = ToSequence(source, true);

            Assert.Equal(1, Utf8String.EndsWithAny(new Utf8StringSpan(source), in multiSpan, out int length));
            Assert.Equal(2, length);

            Assert.Equal(1, Utf8String.EndsWithAny(in multiSequence, in multiSpan, out length));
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
        /// 空の検索値は <see cref="string.EndsWith(string)"/> と同じく常に一致する。
        /// より長い検索値が一致しないときに限り、長さ 0 でそのインデックスを返し、空の検索値が複数ある場合は
        /// 最も小さいインデックスを返す。
        /// </summary>
        [Fact]
        public void EmptySearchValue_AlwaysMatches()
        {
            var failures = new List<string>();

            CheckAll(failures, "only-empty", Encoding.UTF8.GetBytes("abc"), B(""));
            CheckAll(failures, "empty-and-longer", Encoding.UTF8.GetBytes("abc"), B("", "bc"));
            CheckAll(failures, "longer-and-empty", Encoding.UTF8.GetBytes("abc"), B("bc", ""));
            CheckAll(failures, "no-match-but-empty", Encoding.UTF8.GetBytes("zzz"), B("ab", ""));
            CheckAll(failures, "two-empties", Encoding.UTF8.GetBytes("abc"), B("", ""));
            CheckAll(failures, "empty-in-middle", Encoding.UTF8.GetBytes("zzz"), B("ab", "", "b"));
            CheckAll(failures, "longer-too-short", Encoding.UTF8.GetBytes("ab"), B("abcd", "", "abc"));
            CheckAll(failures, "empty-source-only-empty", [], B(""));
            CheckAll(failures, "empty-source-nonempty", [], B("a", "ab"));

            Assert.True(failures.Count == 0, string.Join(Environment.NewLine + Environment.NewLine, failures));
        }

        /// <summary>
        /// 検索値をひとつだけ渡したときの結果が <see cref="string.EndsWith(string)"/> と一致することを
        /// Span・単一セグメント・マルチセグメントの各経路で確認する。
        /// </summary>
        [Fact]
        public void SingleValue_MatchesStringEndsWith()
        {
            string[] sources = ["", "a", "abc", "あいう", "abcあ"];
            string[] values = ["", "a", "c", "bc", "abc", "z", "う", "いう", "あいう"];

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
                    int expected = source.EndsWith(value, StringComparison.Ordinal) ? 0 : -1;
                    int expectedLength = expected >= 0 ? Encoding.UTF8.GetByteCount(value) : -1;

                    Assert.Equal(expected, Utf8String.EndsWithAny(span, in searchValues, out int spanLength));
                    Assert.Equal(expectedLength, spanLength);

                    Assert.Equal(expected, Utf8String.EndsWithAny(in sequence, in searchValues, out int sequenceLength));
                    Assert.Equal(expectedLength, sequenceLength);

                    if (sourceBytes.Length >= 2)
                    {
                        Assert.Equal(expected, Utf8String.EndsWithAny(in multiSource, in searchValues, out int multiLength));
                        Assert.Equal(expectedLength, multiLength);
                    }
                }
            }
        }

        [Fact]
        public void GetSequenceLastValue_ReturnsLastByte()
        {
            var source = Encoding.UTF8.GetBytes("abcd");
            Assert.Equal((byte)'d', InvokeGetSequenceLastValue(new Utf8StringSequence(source)));
            Assert.Equal((byte)'d', InvokeGetSequenceLastValue(ToSequence(source, true)));
        }

        [Fact]
        public void GetSequenceLastValue_EmptySource_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => InvokeGetSequenceLastValue(new Utf8StringSequence([])));
        }
    }
}
