// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using YuuSaku.Text;

namespace Utf8String.Benchmarks;

/// <summary>
/// <see cref="Utf8StringSequenceExpansions"/> measured against the <see cref="string"/> baselines.
/// </summary>
/// <remarks>
/// <see cref="Utf8StringSequence"/> wraps a <c>ReadOnlySequence&lt;byte&gt;</c>, so the payload may be
/// split over several segments. <c>Length</c> and the character searches return <see cref="long"/>.
/// A <c>Ratio</c> below <c>1.00</c> means the expansion is faster than <see cref="string"/>.
/// </remarks>
[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[HideColumns("Error", "StdDev", "Median", "Min", "Max", "Skewness", "Kurtosis", "Gen0", "Gen1", "Gen2", "Rank", "RC", "IterationCount", "LaunchCount", "RunStrategy", "UnrollFactor", "WarmupCount")]
public class SequenceVsStringBenchmarks : Utf8VsStringBenchmarkBase
{
    #region Search

    /// <summary><c>Utf8StringSequence.IndexOf(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfChar)]
    public long IndexOfChar_Utf8() => Utf8Sequence.IndexOf(CharSeparator);

    /// <summary><c>Utf8StringSequence.LastIndexOf(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfChar)]
    public long LastIndexOfChar_Utf8() => Utf8Sequence.LastIndexOf(CharSeparator);

    /// <summary><c>Utf8StringSequence.IndexOfAny(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfAnyChar)]
    public long IndexOfAnyChar_Utf8() => Utf8Sequence.IndexOfAny(AnyOf);

    /// <summary><c>Utf8StringSequence.LastIndexOfAny(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfAnyChar)]
    public long LastIndexOfAnyChar_Utf8() => Utf8Sequence.LastIndexOfAny(AnyOf);

    /// <summary><c>Utf8StringSequence.IndexOf(Utf8StringMemory, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringOrdinal)]
    public int IndexOfStringOrdinal_Utf8() => Utf8Sequence.IndexOf(NeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSequence.IndexOf(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringCI)]
    public int IndexOfStringCI_Utf8() => Utf8Sequence.IndexOf(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSequence.LastIndexOf(Utf8StringMemory, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfStringOrdinal)]
    public int LastIndexOfStringOrdinal_Utf8() => Utf8Sequence.LastIndexOf(NeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSequence.LastIndexOf(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfStringCI)]
    public int LastIndexOfStringCI_Utf8() => Utf8Sequence.LastIndexOf(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSequence.IndexOf(Utf8StringMemory, Ordinal)</c> on a value that is absent.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringMiss)]
    public int IndexOfStringMiss_Utf8() => Utf8Sequence.IndexOf(RareNeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSequence.IndexOf(char)</c> on a character that is absent.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfRareChar)]
    public long IndexOfRareChar_Utf8() => Utf8Sequence.IndexOf(RareChar);

    /// <summary><c>Utf8StringSequence.Contains(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsChar)]
    public bool ContainsChar_Utf8() => Utf8Sequence.Contains(CharSeparator);

    /// <summary><c>Utf8StringSequence.Contains(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsStringOrdinal)]
    public bool ContainsStringOrdinal_Utf8() => Utf8Sequence.Contains(NeedleMemory);

    /// <summary><c>Utf8StringSequence.Contains(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsStringCI)]
    public bool ContainsStringCI_Utf8() => Utf8Sequence.Contains(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    #endregion

    #region Affix

    /// <summary><c>Utf8StringSequence.StartsWith(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithOrdinal)]
    public bool StartsWithOrdinal_Utf8() => Utf8Sequence.StartsWith(PrefixMemory);

    /// <summary><c>Utf8StringSequence.EndsWith(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithOrdinal)]
    public bool EndsWithOrdinal_Utf8() => Utf8Sequence.EndsWith(SuffixMemory);

    /// <summary><c>Utf8StringSequence.StartsWith(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithCI)]
    public bool StartsWithCI_Utf8() => Utf8Sequence.StartsWith(PrefixMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSequence.EndsWith(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithCI)]
    public bool EndsWithCI_Utf8() => Utf8Sequence.EndsWith(SuffixMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSequence.StartsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAny)]
    public bool StartsWithAny_Utf8() => Utf8Sequence.StartsWithAny(PrefixValues);

    /// <summary><c>Utf8StringSequence.EndsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithAny)]
    public bool EndsWithAny_Utf8() => Utf8Sequence.EndsWithAny(SuffixValues);

    /// <summary><c>Utf8StringSequence.StartsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAnyIndex)]
    public int StartsWithAnyIndex_Utf8() => Utf8Sequence.StartsWithAnyIndex(PrefixValues, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSequence.EndsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithAnyIndex)]
    public int EndsWithAnyIndex_Utf8() => Utf8Sequence.EndsWithAnyIndex(SuffixValues, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSequence.StartsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAnyIndexCI)]
    public int StartsWithAnyIndexCI_Utf8() => Utf8Sequence.StartsWithAnyIndex(PrefixValues, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSequence.TrimPrefix(Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimPrefix)]
    public long TrimPrefix_Utf8() => Utf8Sequence.TrimPrefix(PrefixSpan).Length;

    /// <summary><c>Utf8StringSequence.TrimSuffix(Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimSuffix)]
    public long TrimSuffix_Utf8() => Utf8Sequence.TrimSuffix(SuffixSpan).Length;

    #endregion

    #region Trim

    /// <summary><c>Utf8StringSequence.Trim()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.Trim)]
    public long Trim_Utf8() => Utf8Sequence.Trim().Length;

    /// <summary><c>Utf8StringSequence.TrimStart()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimStart)]
    public long TrimStart_Utf8() => Utf8Sequence.TrimStart().Length;

    /// <summary><c>Utf8StringSequence.TrimEnd()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimEnd)]
    public long TrimEnd_Utf8() => Utf8Sequence.TrimEnd().Length;

    /// <summary><c>Utf8StringSequence.Trim(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimChars)]
    public long TrimChars_Utf8() => Utf8Sequence.Trim(TrimChars).Length;

    /// <summary><c>Utf8StringSequence.Trim(Utf8SearchValues)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimSearchValues)]
    public long TrimSearchValues_Utf8() => Utf8Sequence.Trim(TrimUtf8Values).Length;

    #endregion

    #region Transform

    /// <summary><c>Utf8StringSequence.AsciiToUpper()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.AsciiToUpper)]
    public long AsciiToUpper_Utf8() => Utf8Sequence.AsciiToUpper().Length;

    /// <summary><c>Utf8StringSequence.AsciiToLower()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.AsciiToLower)]
    public long AsciiToLower_Utf8() => Utf8Sequence.AsciiToLower().Length;

    /// <summary><c>Utf8StringSequence.Replace(Utf8StringSpan, Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.Replace)]
    public long Replace_Utf8() => Utf8Sequence.Replace(OldSpan, NewSpan).Length;

    /// <summary><c>Utf8StringSequence.PadLeft(int)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.PadLeft)]
    public long PadLeft_Utf8() => Utf8Sequence.PadLeft(PadWidthUtf8).Length;

    /// <summary><c>Utf8StringSequence.PadRight(int)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.PadRight)]
    public long PadRight_Utf8() => Utf8Sequence.PadRight(PadWidthUtf8).Length;

    #endregion

    #region Split

    /// <summary><c>Utf8StringSequence.Split(char)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitChar)]
    public long SplitChar_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Sequence.Split(CharSeparator))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringSequence.Split(Utf8StringMemory)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitString)]
    public long SplitString_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Sequence.Split(StringSeparatorMemory))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringSequence.SplitAny(ReadOnlyMemory&lt;byte&gt;)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitAny)]
    public long SplitAny_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Sequence.SplitAny(AnyOfBytes))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringSequence.SplitAny(Utf8SearchValues)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitAnySearchValues)]
    public long SplitAnySearchValues_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Sequence.SplitAny(AnyUtf8Values))
        {
            total += entry.Length;
        }

        return total;
    }

    #endregion

    #region NullCheck

    /// <summary><c>Utf8StringSequence.IsNullOrEmpty()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IsNullOrEmpty)]
    public bool IsNullOrEmpty_Utf8() => Utf8Sequence.IsNullOrEmpty();

    /// <summary><c>Utf8StringSequence.IsNullOrWhiteSpace()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IsNullOrWhiteSpace)]
    public bool IsNullOrWhiteSpace_Utf8() => Utf8Sequence.IsNullOrWhiteSpace();

    #endregion
}
