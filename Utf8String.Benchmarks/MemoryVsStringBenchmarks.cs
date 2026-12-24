// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using YuuSaku.Text;

namespace Utf8String.Benchmarks;

/// <summary>
/// <see cref="Utf8StringMemoryExpansions"/> measured against the <see cref="string"/> baselines.
/// </summary>
/// <remarks>
/// <see cref="Utf8StringMemory"/> is the heap-friendly shape: it can be stored, captured and awaited.
/// A <c>Ratio</c> below <c>1.00</c> means the expansion is faster than <see cref="string"/>.
/// </remarks>
[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[HideColumns("Error", "StdDev", "Median", "Min", "Max", "Skewness", "Kurtosis", "Gen0", "Gen1", "Gen2", "Rank", "RC", "IterationCount", "LaunchCount", "RunStrategy", "UnrollFactor", "WarmupCount")]
public class MemoryVsStringBenchmarks : Utf8VsStringBenchmarkBase
{
    #region Search

    /// <summary><c>Utf8StringMemory.IndexOf(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfChar)]
    public int IndexOfChar_Utf8() => Utf8Memory.IndexOf(CharSeparator);

    /// <summary><c>Utf8StringMemory.LastIndexOf(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfChar)]
    public int LastIndexOfChar_Utf8() => Utf8Memory.LastIndexOf(CharSeparator);

    /// <summary><c>Utf8StringMemory.IndexOfAny(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfAnyChar)]
    public int IndexOfAnyChar_Utf8() => Utf8Memory.IndexOfAny(AnyOf);

    /// <summary><c>Utf8StringMemory.LastIndexOfAny(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfAnyChar)]
    public int LastIndexOfAnyChar_Utf8() => Utf8Memory.LastIndexOfAny(AnyOf);

    /// <summary><c>Utf8StringMemory.IndexOf(Utf8StringMemory, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringOrdinal)]
    public int IndexOfStringOrdinal_Utf8() => Utf8Memory.IndexOf(NeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringMemory.IndexOf(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringCI)]
    public int IndexOfStringCI_Utf8() => Utf8Memory.IndexOf(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringMemory.LastIndexOf(Utf8StringMemory, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfStringOrdinal)]
    public int LastIndexOfStringOrdinal_Utf8() => Utf8Memory.LastIndexOf(NeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringMemory.LastIndexOf(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfStringCI)]
    public int LastIndexOfStringCI_Utf8() => Utf8Memory.LastIndexOf(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringMemory.IndexOf(Utf8StringMemory, Ordinal)</c> on a value that is absent.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringMiss)]
    public int IndexOfStringMiss_Utf8() => Utf8Memory.IndexOf(RareNeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringMemory.IndexOf(char)</c> on a character that is absent.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfRareChar)]
    public int IndexOfRareChar_Utf8() => Utf8Memory.IndexOf(RareChar);

    /// <summary><c>Utf8StringMemory.Contains(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsChar)]
    public bool ContainsChar_Utf8() => Utf8Memory.Contains(CharSeparator);

    /// <summary><c>Utf8StringMemory.Contains(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsStringOrdinal)]
    public bool ContainsStringOrdinal_Utf8() => Utf8Memory.Contains(NeedleMemory);

    /// <summary><c>Utf8StringMemory.Contains(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsStringCI)]
    public bool ContainsStringCI_Utf8() => Utf8Memory.Contains(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    #endregion

    #region Affix

    /// <summary><c>Utf8StringMemory.StartsWith(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithOrdinal)]
    public bool StartsWithOrdinal_Utf8() => Utf8Memory.StartsWith(PrefixMemory);

    /// <summary><c>Utf8StringMemory.EndsWith(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithOrdinal)]
    public bool EndsWithOrdinal_Utf8() => Utf8Memory.EndsWith(SuffixMemory);

    /// <summary><c>Utf8StringMemory.StartsWith(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithCI)]
    public bool StartsWithCI_Utf8() => Utf8Memory.StartsWith(PrefixMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringMemory.EndsWith(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithCI)]
    public bool EndsWithCI_Utf8() => Utf8Memory.EndsWith(SuffixMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringMemory.StartsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAny)]
    public bool StartsWithAny_Utf8() => Utf8Memory.StartsWithAny(PrefixValues);

    /// <summary><c>Utf8StringMemory.EndsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithAny)]
    public bool EndsWithAny_Utf8() => Utf8Memory.EndsWithAny(SuffixValues);

    /// <summary><c>Utf8StringMemory.StartsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAnyIndex)]
    public int StartsWithAnyIndex_Utf8() => Utf8Memory.StartsWithAnyIndex(PrefixValues, StringComparison.Ordinal);

    /// <summary><c>Utf8StringMemory.EndsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithAnyIndex)]
    public int EndsWithAnyIndex_Utf8() => Utf8Memory.EndsWithAnyIndex(SuffixValues, StringComparison.Ordinal);

    /// <summary><c>Utf8StringMemory.StartsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAnyIndexCI)]
    public int StartsWithAnyIndexCI_Utf8() => Utf8Memory.StartsWithAnyIndex(PrefixValues, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringMemory.TrimPrefix(Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimPrefix)]
    public int TrimPrefix_Utf8() => Utf8Memory.TrimPrefix(PrefixSpan).Length;

    /// <summary><c>Utf8StringMemory.TrimSuffix(Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimSuffix)]
    public int TrimSuffix_Utf8() => Utf8Memory.TrimSuffix(SuffixSpan).Length;

    #endregion

    #region Trim

    /// <summary><c>Utf8StringMemory.Trim()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.Trim)]
    public int Trim_Utf8() => Utf8Memory.Trim().Length;

    /// <summary><c>Utf8StringMemory.TrimStart()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimStart)]
    public int TrimStart_Utf8() => Utf8Memory.TrimStart().Length;

    /// <summary><c>Utf8StringMemory.TrimEnd()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimEnd)]
    public int TrimEnd_Utf8() => Utf8Memory.TrimEnd().Length;

    /// <summary><c>Utf8StringMemory.Trim(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimChars)]
    public int TrimChars_Utf8() => Utf8Memory.Trim(TrimChars).Length;

    /// <summary><c>Utf8StringMemory.Trim(Utf8SearchValues)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimSearchValues)]
    public int TrimSearchValues_Utf8() => Utf8Memory.Trim(TrimUtf8Values).Length;

    #endregion

    #region Transform

    /// <summary><c>Utf8StringMemory.AsciiToUpper()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.AsciiToUpper)]
    public int AsciiToUpper_Utf8() => Utf8Memory.AsciiToUpper().Length;

    /// <summary><c>Utf8StringMemory.AsciiToLower()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.AsciiToLower)]
    public int AsciiToLower_Utf8() => Utf8Memory.AsciiToLower().Length;

    /// <summary><c>Utf8StringMemory.Replace(Utf8StringSpan, Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.Replace)]
    public long Replace_Utf8() => Utf8Memory.Replace(OldSpan, NewSpan).Length;

    /// <summary><c>Utf8StringMemory.PadLeft(int)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.PadLeft)]
    public int PadLeft_Utf8() => Utf8Memory.PadLeft(PadWidthUtf8).Length;

    /// <summary><c>Utf8StringMemory.PadRight(int)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.PadRight)]
    public int PadRight_Utf8() => Utf8Memory.PadRight(PadWidthUtf8).Length;

    #endregion

    #region Split

    /// <summary><c>Utf8StringMemory.Split(char)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitChar)]
    public long SplitChar_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Memory.Split(CharSeparator))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringMemory.Split(Utf8StringMemory)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitString)]
    public long SplitString_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Memory.Split(StringSeparatorMemory))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringMemory.SplitAny(ReadOnlyMemory&lt;byte&gt;)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitAny)]
    public long SplitAny_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Memory.SplitAny(AnyOfBytes))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringMemory.SplitAny(Utf8SearchValues)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitAnySearchValues)]
    public long SplitAnySearchValues_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSequence entry in Utf8Memory.SplitAny(AnyUtf8Values))
        {
            total += entry.Length;
        }

        return total;
    }

    #endregion

    #region NullCheck

    /// <summary><c>Utf8StringMemory.IsNullOrEmpty()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IsNullOrEmpty)]
    public bool IsNullOrEmpty_Utf8() => Utf8Memory.IsNullOrEmpty();

    /// <summary><c>Utf8StringMemory.IsNullOrWhiteSpace()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IsNullOrWhiteSpace)]
    public bool IsNullOrWhiteSpace_Utf8() => Utf8Memory.IsNullOrWhiteSpace();

    #endregion
}
