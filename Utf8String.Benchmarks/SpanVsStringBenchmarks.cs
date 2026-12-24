// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using YuuSaku.Text;

namespace Utf8String.Benchmarks;

/// <summary>
/// <see cref="Utf8StringSpanExpansions"/> measured against the <see cref="string"/> baselines.
/// </summary>
/// <remarks>
/// <see cref="Utf8StringSpan"/> is a <c>readonly ref struct</c> over borrowed bytes, so this is the
/// zero-allocation shape. A <c>Ratio</c> below <c>1.00</c> means the expansion is faster than <see cref="string"/>.
/// </remarks>
[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[HideColumns("Error", "StdDev", "Median", "Min", "Max", "Skewness", "Kurtosis", "Gen0", "Gen1", "Gen2", "Rank", "RC", "IterationCount", "LaunchCount", "RunStrategy", "UnrollFactor", "WarmupCount")]
public class SpanVsStringBenchmarks : Utf8VsStringBenchmarkBase
{
    #region Search

    /// <summary><c>Utf8StringSpan.IndexOf(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfChar)]
    public int IndexOfChar_Utf8() => Utf8Span.IndexOf(CharSeparator);

    /// <summary><c>Utf8StringSpan.LastIndexOf(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfChar)]
    public int LastIndexOfChar_Utf8() => Utf8Span.LastIndexOf(CharSeparator);

    /// <summary><c>Utf8StringSpan.IndexOfAny(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfAnyChar)]
    public int IndexOfAnyChar_Utf8() => Utf8Span.IndexOfAny(AnyOf);

    /// <summary><c>Utf8StringSpan.LastIndexOfAny(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfAnyChar)]
    public int LastIndexOfAnyChar_Utf8() => Utf8Span.LastIndexOfAny(AnyOf);

    /// <summary><c>Utf8StringSpan.IndexOf(Utf8StringMemory, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringOrdinal)]
    public int IndexOfStringOrdinal_Utf8() => Utf8Span.IndexOf(NeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSpan.IndexOf(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringCI)]
    public int IndexOfStringCI_Utf8() => Utf8Span.IndexOf(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSpan.LastIndexOf(Utf8StringMemory, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfStringOrdinal)]
    public int LastIndexOfStringOrdinal_Utf8() => Utf8Span.LastIndexOf(NeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSpan.LastIndexOf(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.LastIndexOfStringCI)]
    public int LastIndexOfStringCI_Utf8() => Utf8Span.LastIndexOf(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSpan.IndexOf(Utf8StringMemory, Ordinal)</c> on a value that is absent.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfStringMiss)]
    public int IndexOfStringMiss_Utf8() => Utf8Span.IndexOf(RareNeedleMemory, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSpan.IndexOf(char)</c> on a character that is absent.</summary>
    [Benchmark, BenchmarkCategory(Categories.IndexOfRareChar)]
    public int IndexOfRareChar_Utf8() => Utf8Span.IndexOf(RareChar);

    /// <summary><c>Utf8StringSpan.Contains(char)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsChar)]
    public bool ContainsChar_Utf8() => Utf8Span.Contains(CharSeparator);

    /// <summary><c>Utf8StringSpan.Contains(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsStringOrdinal)]
    public bool ContainsStringOrdinal_Utf8() => Utf8Span.Contains(NeedleMemory);

    /// <summary><c>Utf8StringSpan.Contains(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.ContainsStringCI)]
    public bool ContainsStringCI_Utf8() => Utf8Span.Contains(NeedleMemory, StringComparison.OrdinalIgnoreCase);

    #endregion

    #region Affix

    /// <summary><c>Utf8StringSpan.StartsWith(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithOrdinal)]
    public bool StartsWithOrdinal_Utf8() => Utf8Span.StartsWith(PrefixMemory);

    /// <summary><c>Utf8StringSpan.EndsWith(Utf8StringMemory)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithOrdinal)]
    public bool EndsWithOrdinal_Utf8() => Utf8Span.EndsWith(SuffixMemory);

    /// <summary><c>Utf8StringSpan.StartsWith(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithCI)]
    public bool StartsWithCI_Utf8() => Utf8Span.StartsWith(PrefixMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSpan.EndsWith(Utf8StringMemory, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithCI)]
    public bool EndsWithCI_Utf8() => Utf8Span.EndsWith(SuffixMemory, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSpan.StartsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAny)]
    public bool StartsWithAny_Utf8() => Utf8Span.StartsWithAny(PrefixValues);

    /// <summary><c>Utf8StringSpan.EndsWithAny(ReadOnlySpan&lt;Utf8StringMemory&gt;)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithAny)]
    public bool EndsWithAny_Utf8() => Utf8Span.EndsWithAny(SuffixValues);

    /// <summary><c>Utf8StringSpan.StartsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAnyIndex)]
    public int StartsWithAnyIndex_Utf8() => Utf8Span.StartsWithAnyIndex(PrefixValues, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSpan.EndsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, Ordinal)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.EndsWithAnyIndex)]
    public int EndsWithAnyIndex_Utf8() => Utf8Span.EndsWithAnyIndex(SuffixValues, StringComparison.Ordinal);

    /// <summary><c>Utf8StringSpan.StartsWithAnyIndex(ReadOnlySpan&lt;Utf8StringMemory&gt;, OrdinalIgnoreCase)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.StartsWithAnyIndexCI)]
    public int StartsWithAnyIndexCI_Utf8() => Utf8Span.StartsWithAnyIndex(PrefixValues, StringComparison.OrdinalIgnoreCase);

    /// <summary><c>Utf8StringSpan.TrimPrefix(Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimPrefix)]
    public int TrimPrefix_Utf8() => Utf8Span.TrimPrefix(PrefixSpan).Length;

    /// <summary><c>Utf8StringSpan.TrimSuffix(Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimSuffix)]
    public int TrimSuffix_Utf8() => Utf8Span.TrimSuffix(SuffixSpan).Length;

    #endregion

    #region Trim

    /// <summary><c>Utf8StringSpan.Trim()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.Trim)]
    public int Trim_Utf8() => Utf8Span.Trim().Length;

    /// <summary><c>Utf8StringSpan.TrimStart()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimStart)]
    public int TrimStart_Utf8() => Utf8Span.TrimStart().Length;

    /// <summary><c>Utf8StringSpan.TrimEnd()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimEnd)]
    public int TrimEnd_Utf8() => Utf8Span.TrimEnd().Length;

    /// <summary><c>Utf8StringSpan.Trim(char[])</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimChars)]
    public int TrimChars_Utf8() => Utf8Span.Trim(TrimChars).Length;

    /// <summary><c>Utf8StringSpan.Trim(Utf8SearchValues)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.TrimSearchValues)]
    public int TrimSearchValues_Utf8() => Utf8Span.Trim(TrimUtf8Values).Length;

    #endregion

    #region Transform

    /// <summary><c>Utf8StringSpan.AsciiToUpper()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.AsciiToUpper)]
    public int AsciiToUpper_Utf8() => Utf8Span.AsciiToUpper().Length;

    /// <summary><c>Utf8StringSpan.AsciiToLower()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.AsciiToLower)]
    public int AsciiToLower_Utf8() => Utf8Span.AsciiToLower().Length;

    /// <summary><c>Utf8StringSpan.Replace(Utf8StringSpan, Utf8StringSpan)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.Replace)]
    public long Replace_Utf8() => Utf8Span.Replace(OldSpan, NewSpan).Length;

    /// <summary><c>Utf8StringSpan.PadLeft(int)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.PadLeft)]
    public int PadLeft_Utf8() => Utf8Span.PadLeft(PadWidthUtf8).Length;

    /// <summary><c>Utf8StringSpan.PadRight(int)</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.PadRight)]
    public int PadRight_Utf8() => Utf8Span.PadRight(PadWidthUtf8).Length;

    #endregion

    #region Split

    /// <summary><c>Utf8StringSpan.Split(char)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitChar)]
    public long SplitChar_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSpan entry in Utf8Span.Split(CharSeparator))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringSpan.Split(Utf8StringSpan)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitString)]
    public long SplitString_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSpan entry in Utf8Span.Split(StringSeparatorSpan))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringSpan.SplitAny(ReadOnlySpan&lt;byte&gt;)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitAny)]
    public long SplitAny_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSpan entry in Utf8Span.SplitAny(AnyOfBytes))
        {
            total += entry.Length;
        }

        return total;
    }

    /// <summary><c>Utf8StringSpan.SplitAny(Utf8SearchValues)</c>, enumerated lazily.</summary>
    [Benchmark, BenchmarkCategory(Categories.SplitAnySearchValues)]
    public long SplitAnySearchValues_Utf8()
    {
        long total = 0;
        foreach (Utf8StringSpan entry in Utf8Span.SplitAny(AnyUtf8Values))
        {
            total += entry.Length;
        }

        return total;
    }

    #endregion

    #region NullCheck

    /// <summary><c>Utf8StringSpan.IsNullOrEmpty()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IsNullOrEmpty)]
    public bool IsNullOrEmpty_Utf8() => Utf8Span.IsNullOrEmpty();

    /// <summary><c>Utf8StringSpan.IsNullOrWhiteSpace()</c>.</summary>
    [Benchmark, BenchmarkCategory(Categories.IsNullOrWhiteSpace)]
    public bool IsNullOrWhiteSpace_Utf8() => Utf8Span.IsNullOrWhiteSpace();

    #endregion
}
